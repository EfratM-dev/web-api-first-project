#!/usr/bin/env bash
# PreToolUse hook: asks the user before Claude changes, moves or deletes an existing test file.

readonly TEST_FOLDER="WebApi.Tests"
readonly FILE_CHANGING_COMMAND='(^|[^[:alnum:]_-])(rm|del|erase|mv|move|ren|rename|Remove-Item|Move-Item|Rename-Item|Set-Content|Add-Content|Clear-Content|Out-File|git[[:space:]]+(rm|mv|checkout|restore))([^[:alnum:]_-]|$)'
readonly REDIRECT_INTO_TESTS=">{1,2}[[:space:]]*[\"']?[^[:space:]\"']*${TEST_FOLDER}"

ask_user() {
  jq -n --arg reason "$1" '{
    hookSpecificOutput: {
      hookEventName: "PreToolUse",
      permissionDecision: "ask",
      permissionDecisionReason: $reason
    }
  }'
  exit 0
}

is_test_source_path() {
  local normalized_path="${1//\\//}"
  [[ "/$normalized_path/" == *"/$TEST_FOLDER/"* ]] || return 1
  local inside_tests="${normalized_path#*"$TEST_FOLDER"/}"
  [[ "/$inside_tests" != */bin/* && "/$inside_tests" != */obj/* ]]
}

check_file_edit() {
  local file_path
  file_path=$(jq -r '.tool_input.file_path // .tool_input.notebook_path // empty' <<< "$hook_input")
  [[ -n "$file_path" ]] || return
  if is_test_source_path "$file_path" && [[ -f "$file_path" ]]; then
    ask_user "Claude wants to change the existing test file $(basename "${file_path//\\//}")."
  fi
}

check_shell_command() {
  local command
  command=$(jq -r '.tool_input.command // empty' <<< "$hook_input")
  [[ "$command" == *"$TEST_FOLDER"* ]] || return
  if [[ "$command" =~ $FILE_CHANGING_COMMAND || "$command" =~ $REDIRECT_INTO_TESTS ]]; then
    ask_user "Claude wants to run a command that may delete, move or overwrite test files."
  fi
}

hook_input=$(cat)
cd "$(jq -r '.cwd // empty' <<< "$hook_input")" 2>/dev/null || true

case "$(jq -r '.tool_name' <<< "$hook_input")" in
  (Edit|Write|NotebookEdit) check_file_edit ;;
  (Bash|PowerShell) check_shell_command ;;
esac
exit 0
