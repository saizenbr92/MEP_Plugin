#!/bin/bash
# Pre-commit checks
cd /app/MEP_Plugin/src/MEP_Plugin
dotnet build
cd /app/MEP_Plugin/tests/Calculations.Tests
dotnet test
