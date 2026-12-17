# Running codeably in Docker against this repository

This runs the codeably server, its dashboard and Redis with Docker Compose on your Windows machine. Unlike the command-line setup in [poc-setup.md](poc-setup.md), the server watches this repo's issues by itself: label an issue and it starts within a minute.

## What you need

- Docker Desktop, running Linux containers.
- Git.
- A fine-grained GitHub token for this repository only, with read and write on Contents, Pull requests and Issues.
- A Claude credential. Either an Anthropic API key, or a token from your Claude subscription made by running `claude setup-token` (it starts `sk-ant-oat01-`). The subscription token is rate-limited by codeably to 5 requests a minute, so runs are slower. Check that your plan's terms allow unattended use before relying on it.

The Claude Code CLI route from the command-line guide doesn't work here, because the server container has no Claude Code inside it.

## 1. Get codeably's compose file

In PowerShell:

```powershell
git clone https://github.com/codeably-ai/codeably
cd codeably
copy deploy\docker-compose.example.yml deploy\docker-compose.yml
(Get-Content deploy\docker-compose.yml) -replace '/path/to/your/agentsmith/config','./config' | Set-Content deploy\docker-compose.yml
mkdir deploy\config
```

The last two lines point the containers at `deploy\config`, where the two config files below go.

## 2. Make the `.env` file

Save this as `.env` in the `codeably` folder (not in `deploy`). It holds your secrets, so keep it out of any repo.

```dotenv
CODEABLY_VERSION=0.274.0
REDIS_PASSWORD=<any long random string>
GITHUB_TOKEN=<your GitHub token>
ANTHROPIC_API_KEY=<your API key or the sk-ant-oat01 token>
SSH_KEY_PATH=C:/Users/<you>/.ssh
```

`SSH_KEY_PATH` only has to be a folder that exists; the HTTPS token does the git work. A random string for Redis in PowerShell: `-join ((1..32) | % { '{0:x}' -f (Get-Random -Max 16) })`.

## 3. Add the two config files

`deploy\config\codeably.yml` is all the server reads from disk:

```yaml
persistence:
  provider: sqlite
  connection_string: "Data Source=/var/lib/agentsmith/agentsmith.db"

secrets:
  github_token: ${GITHUB_TOKEN}
```

`deploy\config\codeably-full.yml` is imported once into the server's database:

```yaml
# yaml-language-server: $schema=https://raw.githubusercontent.com/codeably-ai/codeably/main/config/agentsmith.schema.json

agents:
  claude:
    type: claude
    models:
      scout:         { model: claude-haiku-4-5-20251001 }
      primary:       { model: claude-sonnet-4-6 }
      planning:      { model: claude-sonnet-4-6 }
      summarization: { model: claude-haiku-4-5-20251001 }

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
    polling: { enabled: true, interval_seconds: 60 }   # no webhook needed on a laptop
    pipeline_from_label:
      codeably:init: init-project
      codeably:bug: code
      codeably:feature: code

projects:
  todo:
    agent: claude
    tracker: todo-issues
    repos: [todo-app]

secrets:
  github_token: ${GITHUB_TOKEN}
```

## 4. Start it and load the config

From the `codeably` folder:

```powershell
docker compose --env-file .env -f deploy/docker-compose.yml --profile dashboard up -d
docker compose --env-file .env -f deploy/docker-compose.yml run --rm agentsmith config import /app/config/codeably-full.yml
```

The first start pulls the images, which takes a few minutes. `--env-file .env` matters: compose needs `REDIS_PASSWORD` from that file to start the server.

Check it:

- http://localhost:8081/health shows each part of the server and what isn't up yet.
- http://localhost:3000 is the dashboard. Its **Configuration** view shows the imported agent, repo, tracker and project.

## 5. Run the todo app work

1. Add the `codeably:init` label to issue #1 (or press **Initialize** on the project in the dashboard). Merge the pull request it opens.
2. Add the `codeably:feature` label to issue #2. Within a minute the server picks it up; watch it on the dashboard's run page.
3. Review and merge its pull request, then label the next issue.

Labelling one issue at a time keeps you as the approval step between features.

## Stop or update

```powershell
docker compose --env-file .env -f deploy/docker-compose.yml --profile dashboard down
```

To update, change `CODEABLY_VERSION` in `.env`, then run `pull` and `up -d` with the same options.
