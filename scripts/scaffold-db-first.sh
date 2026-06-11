#!/usr/bin/env bash
set -euo pipefail

dotnet ef dbcontext scaffold "Name=ConnectionStrings:SchoolDb" Microsoft.EntityFrameworkCore.SqlServer \
  --project src/SchoolApi.Infrastructure \
  --startup-project src/SchoolApi.Api \
  --context SchoolContext \
  --context-dir Data \
  --output-dir ../SchoolApi.Domain/Entities \
  --namespace SchoolApi.Domain.Entities \
  --context-namespace SchoolApi.Infrastructure.Data \
  --no-onconfiguring \
  --force
