$ErrorActionPreference = 'Stop'
$guidPattern = '[0-9a-f]{8}-(?:[0-9a-f]{4}-){3}[0-9a-f]{12}'
$resourceGroupPattern = '^[a-z0-9_][a-z0-9_.-]{0,89}(?<!\.)\z'
$identityPattern = '^id-chat-[a-z0-9]{13}\z'

if ([string]::IsNullOrWhiteSpace($env:AZURE_SUBSCRIPTION_ID) -or
    [string]::IsNullOrWhiteSpace($env:FOUNDRY_RESOURCE_GROUP_NAME) -or
    [string]::IsNullOrWhiteSpace($env:FOUNDRY_ACCOUNT_NAME)) {
    Write-Host 'Foundry cleanup settings are incomplete; no Foundry role assignment could have been provisioned.'
    exit 0
}

$resourceGroup = $env:AZURE_RESOURCE_GROUP
if ([string]::IsNullOrWhiteSpace($resourceGroup) -and
    -not [string]::IsNullOrWhiteSpace($env:AZURE_ENV_NAME)) {
    $resourceGroup = "rg-$($env:AZURE_ENV_NAME)"
}

if ([string]::IsNullOrWhiteSpace($resourceGroup)) {
    Write-Host 'No application resource group is available for Foundry role cleanup.'
    exit 0
}

if ($env:AZURE_SUBSCRIPTION_ID -notmatch "^$guidPattern\z" -or
    $resourceGroup -notmatch $resourceGroupPattern -or
    $env:FOUNDRY_RESOURCE_GROUP_NAME -notmatch $resourceGroupPattern -or
    $env:FOUNDRY_ACCOUNT_NAME -notmatch '^[a-z0-9][a-z0-9-]{0,62}[a-z0-9]\z') {
    throw 'Invalid subscription, resource group, or Foundry account for role cleanup.'
}

$managedIdentityName = $env:MANAGED_IDENTITY_NAME
if (-not [string]::IsNullOrWhiteSpace($managedIdentityName) -and $managedIdentityName -notmatch $identityPattern) {
    throw 'MANAGED_IDENTITY_NAME must be the identity provisioned by this sample.'
}

$resourceGroupExists = az group exists `
    --subscription $env:AZURE_SUBSCRIPTION_ID `
    --name $resourceGroup

if ($LASTEXITCODE -ne 0) {
    throw "Could not determine whether the application resource group exists."
}

if ($resourceGroupExists -ne 'true') {
    Write-Host 'The application resource group does not exist; no Foundry role assignment needs removal.'
    exit 0
}

if ([string]::IsNullOrWhiteSpace($managedIdentityName)) {
    $identityNames = @(az identity list `
        --subscription $env:AZURE_SUBSCRIPTION_ID `
        --resource-group $resourceGroup `
        --query '[].name' `
        --output tsv)

    if ($LASTEXITCODE -ne 0) {
        throw "Could not discover the managed identity for Foundry role cleanup."
    }

    $sampleIdentities = @($identityNames -match $identityPattern)
    if ($sampleIdentities.Count -gt 1) {
        throw 'Multiple sample identities were found. Set MANAGED_IDENTITY_NAME to the deployment output.'
    }

    $managedIdentityName = $sampleIdentities | Select-Object -First 1
}

if ([string]::IsNullOrWhiteSpace($managedIdentityName)) {
    Write-Host 'No managed identity exists; no Foundry role assignment needs removal.'
    exit 0
}

$principalId = az identity show `
    --subscription $env:AZURE_SUBSCRIPTION_ID `
    --resource-group $resourceGroup `
    --name $managedIdentityName `
    --query principalId `
    --output tsv

if ($LASTEXITCODE -ne 0) {
    throw "Could not query the managed identity before cleanup."
}

if ([string]::IsNullOrWhiteSpace($principalId)) {
    Write-Host 'The managed identity has no principal; no Foundry role assignment needs removal.'
    exit 0
}

if ($principalId -isnot [string] -or $principalId -notmatch "^$guidPattern\z") {
    throw 'Azure CLI did not return a valid managed identity principal ID.'
}

$foundryScope = "/subscriptions/$($env:AZURE_SUBSCRIPTION_ID)/resourceGroups/$($env:FOUNDRY_RESOURCE_GROUP_NAME)/providers/Microsoft.CognitiveServices/accounts/$($env:FOUNDRY_ACCOUNT_NAME)"
$roleId = '5e0bd9bd-7b93-4f28-af87-19fc36ad61bd'
$assignmentOutput = @(
    az role assignment list `
        --subscription $env:AZURE_SUBSCRIPTION_ID `
        --assignee-object-id $principalId `
        --scope $foundryScope `
        --role $roleId `
        --query '[].[id,principalId,roleDefinitionId,scope]' `
        --output tsv
)

if ($LASTEXITCODE -ne 0) {
    throw "Could not query the managed identity's Foundry role assignment."
}

if ($assignmentOutput.Count -eq 0) {
    Write-Host 'No managed identity Foundry role assignment needs removal.'
    exit 0
}

$assignmentIdPattern = "^$([regex]::Escape($foundryScope))/providers/Microsoft\.Authorization/roleAssignments/$guidPattern\z"
$assignmentIds = foreach ($line in $assignmentOutput) {
    $fields = $line -split "`t"
    if ($fields.Count -ne 4 -or
        $fields[0] -notmatch $assignmentIdPattern -or
        $fields[1] -ne $principalId -or
        $fields[2] -notmatch "/providers/Microsoft\.Authorization/roleDefinitions/$roleId\z" -or
        $fields[3] -ne $foundryScope) {
        throw 'Azure CLI returned a role assignment outside the expected identity, role, or Foundry scope.'
    }
    $fields[0]
}

$deleteArgs = @('role', 'assignment', 'delete', '--subscription', $env:AZURE_SUBSCRIPTION_ID, '--ids') + @($assignmentIds)
az @deleteArgs

if ($LASTEXITCODE -ne 0) {
    throw "Could not remove the managed identity's Foundry role assignment."
}

Write-Host 'Removed the managed identity Foundry role assignment.'
