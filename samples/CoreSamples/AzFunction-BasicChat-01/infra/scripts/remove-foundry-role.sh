#!/usr/bin/env bash
set -euo pipefail
shopt -s nocasematch

guid_pattern='[0-9a-f]{8}(-[0-9a-f]{4}){3}-[0-9a-f]{12}'
resource_group_pattern='^[a-z0-9_][a-z0-9_.-]{0,89}$'
identity_pattern='^id-chat-[a-z0-9]{13}$'

if [[ -z "${AZURE_SUBSCRIPTION_ID:-}" ||
      -z "${FOUNDRY_RESOURCE_GROUP_NAME:-}" ||
      -z "${FOUNDRY_ACCOUNT_NAME:-}" ]]; then
  echo 'Foundry cleanup settings are incomplete; no Foundry role assignment could have been provisioned.'
  exit 0
fi

resource_group="${AZURE_RESOURCE_GROUP:-}"
if [[ -z "$resource_group" && -n "${AZURE_ENV_NAME:-}" ]]; then
  resource_group="rg-$AZURE_ENV_NAME"
fi

if [[ -z "$resource_group" ]]; then
  echo 'No application resource group is available for Foundry role cleanup.'
  exit 0
fi

if [[ ! "$AZURE_SUBSCRIPTION_ID" =~ ^$guid_pattern$ ||
      ! "$resource_group" =~ $resource_group_pattern || "$resource_group" == *. ||
      ! "$FOUNDRY_RESOURCE_GROUP_NAME" =~ $resource_group_pattern || "$FOUNDRY_RESOURCE_GROUP_NAME" == *. ||
      ! "$FOUNDRY_ACCOUNT_NAME" =~ ^[a-z0-9][a-z0-9-]{0,62}[a-z0-9]$ ]]; then
  echo 'Invalid subscription, resource group, or Foundry account for role cleanup.' >&2
  exit 1
fi

managed_identity_name="${MANAGED_IDENTITY_NAME:-}"
if [[ -n "$managed_identity_name" && ! "$managed_identity_name" =~ $identity_pattern ]]; then
  echo 'MANAGED_IDENTITY_NAME must be the identity provisioned by this sample.' >&2
  exit 1
fi

resource_group_exists="$(
  az group exists \
    --subscription "$AZURE_SUBSCRIPTION_ID" \
    --name "$resource_group"
)"

if [[ "$resource_group_exists" != 'true' ]]; then
  echo 'The application resource group does not exist; no Foundry role assignment needs removal.'
  exit 0
fi

if [[ -z "$managed_identity_name" ]]; then
  identity_names="$(
    az identity list \
      --subscription "$AZURE_SUBSCRIPTION_ID" \
      --resource-group "$resource_group" \
      --query '[].name' \
      --output tsv
  )"
  while IFS= read -r identity_name; do
    if [[ "$identity_name" =~ $identity_pattern ]]; then
      if [[ -n "$managed_identity_name" ]]; then
        echo 'Multiple sample identities were found. Set MANAGED_IDENTITY_NAME to the deployment output.' >&2
        exit 1
      fi
      managed_identity_name="$identity_name"
    fi
  done <<< "$identity_names"
fi

if [[ -z "$managed_identity_name" ]]; then
  echo 'No managed identity exists; no Foundry role assignment needs removal.'
  exit 0
fi

principal_id="$(
  az identity show \
    --subscription "$AZURE_SUBSCRIPTION_ID" \
    --resource-group "$resource_group" \
    --name "$managed_identity_name" \
    --query principalId \
    --output tsv
)"

if [[ -z "$principal_id" ]]; then
  echo 'The managed identity has no principal; no Foundry role assignment needs removal.'
  exit 0
fi

if [[ ! "$principal_id" =~ ^$guid_pattern$ ]]; then
  echo 'Azure CLI did not return a valid managed identity principal ID.' >&2
  exit 1
fi

foundry_scope="/subscriptions/$AZURE_SUBSCRIPTION_ID/resourceGroups/$FOUNDRY_RESOURCE_GROUP_NAME/providers/Microsoft.CognitiveServices/accounts/$FOUNDRY_ACCOUNT_NAME"
role_id='5e0bd9bd-7b93-4f28-af87-19fc36ad61bd'

assignment_ids=()
assignment_output="$(
  az role assignment list \
    --subscription "$AZURE_SUBSCRIPTION_ID" \
    --assignee-object-id "$principal_id" \
    --scope "$foundry_scope" \
    --role "$role_id" \
    --query '[].[id,principalId,roleDefinitionId,scope]' \
    --output tsv
)"

if [[ -z "$assignment_output" ]]; then
  echo 'No managed identity Foundry role assignment needs removal.'
  exit 0
fi

assignment_prefix="$foundry_scope/providers/Microsoft.Authorization/roleAssignments/"
while IFS=$'\t' read -r assignment_id assignment_principal assignment_role assignment_scope; do
  if [[ ! "$assignment_id" =~ ^"$assignment_prefix"$guid_pattern$ ||
        "$assignment_principal" != "$principal_id" ||
        "$assignment_role" != */providers/Microsoft.Authorization/roleDefinitions/"$role_id" ||
        "$assignment_scope" != "$foundry_scope" ]]; then
    echo 'Azure CLI returned a role assignment outside the expected identity, role, or Foundry scope.' >&2
    exit 1
  fi
  assignment_ids+=("$assignment_id")
done <<< "$assignment_output"

az role assignment delete \
  --subscription "$AZURE_SUBSCRIPTION_ID" \
  --ids "${assignment_ids[@]}"

echo 'Removed the managed identity Foundry role assignment.'
