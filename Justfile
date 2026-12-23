set dotenv-load
set dotenv-filename := dotenv_file
set dotenv-override

environment := ""
dotenv_file := if environment == "" { ".env" } else { ".env." + environment }

setup: install

install:
    dotnet restore

start: test

build:
    dotnet build

check:
    dotnet format && dotnet build

test:
    dotnet test

secure:
    #!/usr/bin/env bash
    set -uo pipefail
    status=0
    docker run --rm \
        --volume "$(git rev-parse --path-format=absolute --git-common-dir):/repo/.git:ro" \
        --volume "$PWD/.gitleaksignore:/repo/.gitleaksignore:ro" \
        --volume "$PWD/.gitleaks.toml:/repo/.gitleaks.toml:ro" \
        ghcr.io/gitleaks/gitleaks:v8.30.1 git /repo --log-opts "--full-history $(git rev-parse HEAD)" \
        --config /repo/.gitleaks.toml --gitleaks-ignore-path /repo --no-banner --redact --verbose || status=1
    dotnet list package --vulnerable --include-transitive | tee /dev/stderr \
        | grep -qE "\b(High|Critical)\b" && status=1
    uvx zizmor@1.33.1 --min-severity high .github || status=1
    uvx semgrep@1.189.0 scan --metrics off --error --quiet \
        --config p/csharp --config p/security-audit --config p/owasp-top-ten \
        --exclude .github || status=1
    exit "$status"
