# Running codeably against this repository

This runs codeably from its command line on a Windows machine. It needs no server, no Docker and no AI provider key: model calls go to the Claude Code CLI you already sign in to.

## What you need

- The .NET 10 SDK (codeably builds and tests the app on your machine).
- The Claude Code CLI on your PATH, signed in. For unattended runs, run `claude setup-token` once.
- A fine-grained GitHub personal access token for this repository only, with read and write on Contents, Pull requests and Issues.
- The codeably CLI: `codeably-win-x64.exe` from the latest release at https://github.com/codeably-ai/codeably/releases, renamed to `codeably.exe` and put on your PATH.

## The configuration

Save this as `%USERPROFILE%\.codeably\codeably.yml`. It holds no secrets; the token comes from an environment variable.

```yaml
# yaml-language-server: $schema=https://raw.githubusercontent.com/codeably-ai/codeably/main/config/agentsmith.schema.json

agents:
  claude-worker:
    type: external_worker      # every model call goes to the Claude Code CLI
    model: sonnet
    network_timeout_seconds: 1800

repos:
  todo-app:
    type: github
    url: https://github.com/ridwanv/odeably-todo-poc
    auth: github_token

trackers:
  todo-issues:
    type: github
    url: https://github.com/ridwanv/odeably-todo-poc
    auth: github_token
    open_states: [open]
    done_status: closed
    pipeline_from_label:
      codeably:init: init-project
      codeably:bug: code
      codeably:feature: code

projects:
  todo:
    agent: claude-worker
    tracker: todo-issues
    repos: [todo-app]

secrets:
  github_token: ${GITHUB_TOKEN}
```

## Run it

In PowerShell:

```powershell
$env:GITHUB_TOKEN = "<your token>"

codeably doctor                          # checks the config, Claude Code, GitHub and the sandbox
codeably init --project todo             # one time: adds .codeably/ to the repo through a pull request
codeably code --ticket 2 --project todo  # builds issue #2 and opens a pull request
```

Merge the init pull request before the first `code` run. Then work through the feature issues in order, one at a time, reviewing and merging each pull request before starting the next.

## Next step: automatic pickup

The command line runs one issue when you tell it to. For codeably to pick up labelled issues on its own, and to use its "Work it out" conversation to turn a feature into user stories, run the codeably server with Docker Compose (`deploy/docker-compose.example.yml` in the codeably repository) and turn on polling for the tracker.
