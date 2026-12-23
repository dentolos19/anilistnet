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
