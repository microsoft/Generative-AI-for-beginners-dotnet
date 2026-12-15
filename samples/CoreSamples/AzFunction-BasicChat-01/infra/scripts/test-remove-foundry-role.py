import json
import os
from pathlib import Path
import subprocess
import sys
import tempfile
import unittest


SUBSCRIPTION = "11111111-2222-3333-4444-555555555555"
PRINCIPAL = "22222222-3333-4444-5555-666666666666"
IDENTITY = "id-chat-abcdefghijklm"
SCOPE = f"/subscriptions/{SUBSCRIPTION}/resourceGroups/rg-foundry/providers/Microsoft.CognitiveServices/accounts/course-foundry"
ROLE = f"/subscriptions/{SUBSCRIPTION}/providers/Microsoft.Authorization/roleDefinitions/5e0bd9bd-7b93-4f28-af87-19fc36ad61bd"
ASSIGNMENT = f"{SCOPE}/providers/Microsoft.Authorization/roleAssignments/33333333-4444-5555-6666-777777777777"


def stub_az(args):
    sys.stdout.reconfigure(newline="\n")
    scenario = os.environ["CLEANUP_TEST_SCENARIO"]
    with open(os.environ["CLEANUP_TEST_LOG"], "a", encoding="utf-8") as log:
        log.write(json.dumps(args) + "\n")
    match args[:3]:
        case ["group", "exists", _]:
            if scenario == "cli-failure":
                sys.exit(7)
            print("false" if scenario == "missing" else "true")
        case ["identity", "list", _]:
            print("other-identity")
            print(IDENTITY)
            if scenario == "ambiguous":
                print("id-chat-nopqrstuvwxyz")
        case ["identity", "show", _]:
            print(PRINCIPAL)
        case ["role", "assignment", "list"]:
            principal = SUBSCRIPTION if scenario == "wrong-principal" else PRINCIPAL
            role = ROLE.replace("5e0bd9bd", "11111111") if scenario == "wrong-role" else ROLE
            scope = SCOPE.replace("course-foundry", "other-foundry") if scenario == "wrong-scope" else SCOPE
            print("\t".join((ASSIGNMENT, principal, role, scope)))
        case ["role", "assignment", "delete"]:
            pass
        case _:
            sys.exit(8)


class CleanupTests(unittest.TestCase):
    def test_cleanup_uses_only_the_verified_role_assignment(self):
        bash = str(Path(os.environ["ProgramFiles"]) / "Git" / "bin" / "bash.exe") if os.name == "nt" else "bash"
        for shell in ("pwsh", "bash"):
            for scenario in ("valid", "fallback", "missing", "ambiguous", "invalid",
                             "wrong-principal", "wrong-role", "wrong-scope", "cli-failure"):
                with self.subTest(shell=shell, scenario=scenario), tempfile.TemporaryDirectory() as temp:
                    work = Path(temp)
                    stub = work / "az"
                    stub.write_bytes(b'#!/bin/sh\nexec python "$CLEANUP_TEST_SCRIPT" --stub "$@"\n')
                    stub.chmod(0o755)
                    if os.name == "nt":
                        (work / "az.cmd").write_text(
                            '@echo off\n"%CLEANUP_TEST_PYTHON%" "%CLEANUP_TEST_SCRIPT%" --stub %*\n',
                            encoding="ascii",
                        )
                    log = work / "calls.jsonl"
                    env = os.environ | {
                        "PATH": os.pathsep.join((temp, str(Path(sys.executable).parent), os.environ["PATH"])),
                        "CLEANUP_TEST_SCRIPT": str(Path(__file__).resolve()),
                        "CLEANUP_TEST_PYTHON": sys.executable,
                        "CLEANUP_TEST_SCENARIO": scenario,
                        "CLEANUP_TEST_LOG": str(log),
                        "AZURE_SUBSCRIPTION_ID": SUBSCRIPTION,
                        "AZURE_RESOURCE_GROUP": "-invalid" if scenario == "invalid" else "rg-app",
                        "FOUNDRY_RESOURCE_GROUP_NAME": "rg-foundry",
                        "FOUNDRY_ACCOUNT_NAME": "course-foundry",
                        "MANAGED_IDENTITY_NAME": "" if scenario in ("fallback", "ambiguous") else IDENTITY,
                        "MSYS2_ARG_CONV_EXCL": "*",
                    }
                    if shell == "pwsh":
                        command = ["pwsh", "-NoProfile", "-Command",
                                   "if ((Get-Command az).Source -ne $env:CLEANUP_TEST_STUB) { exit 9 }; "
                                   "& .\\remove-foundry-role.ps1"]
                    else:
                        command = [bash, "-c", '[[ "$(command -v az)" -ef "$CLEANUP_TEST_STUB" ]] || exit 9; '
                                               'exec bash remove-foundry-role.sh']
                    env["CLEANUP_TEST_STUB"] = str(work / "az.cmd") if shell == "pwsh" and os.name == "nt" else str(stub)
                    result = subprocess.run(command, cwd=Path(__file__).resolve().parent, env=env,
                                            capture_output=True, text=True, timeout=30)
                    should_succeed = scenario in ("valid", "fallback", "missing")
                    self.assertEqual(should_succeed, result.returncode == 0, result.stdout + result.stderr)
                    calls = [json.loads(line) for line in log.read_text().splitlines()] if log.exists() else []
                    deletes = [call for call in calls if call[:3] == ["role", "assignment", "delete"]]
                    expected = [["role", "assignment", "delete", "--subscription", SUBSCRIPTION, "--ids", ASSIGNMENT]]
                    self.assertEqual(expected if scenario in ("valid", "fallback") else [], deletes)
                    if scenario == "invalid":
                        self.assertEqual([], calls)
                    if scenario == "missing":
                        self.assertEqual(1, len(calls))


if __name__ == "__main__":
    if sys.argv[1:2] == ["--stub"]:
        stub_az(sys.argv[2:])
    else:
        unittest.main()
