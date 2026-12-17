# codeably todo proof of concept

A small Blazor Server todo app, built by [codeably](https://github.com/codeably-ai/codeably) from the issues in this repository.

The starting point is an empty Blazor Server app (`src/TodoApp`) with one smoke test (`tests/TodoApp.Tests`) and a CI build. Each feature of the todo list is an issue. codeably picks an issue up, writes the code and tests, and opens a pull request for review.

- How to run it: `dotnet run --project src/TodoApp`
- How to test it: `dotnet test TodoApp.sln`
- How to run codeably against this repository: from the command line, [docs/poc-setup.md](docs/poc-setup.md), or as a server in Docker, [docs/docker-setup.md](docs/docker-setup.md)
