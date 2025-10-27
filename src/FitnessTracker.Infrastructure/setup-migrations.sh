#!/bin/bash

echo "=== Setting up EF Core Migrations ==="
echo

# Function to wait for user input before exiting
wait_for_exit() {
    echo
    read -p "Press any key to continue..."
    exit $1
}

# Check if we're in the right directory
if [ ! -f "FitnessTracker.Infrastructure.csproj" ]; then
    echo "Error: Please run this script from the FitnessTracker.Infrastructure project directory"
    echo "Current directory: $(pwd)"
    wait_for_exit 1
fi

# Check if dotnet is available
if ! command -v dotnet &> /dev/null; then
    echo "Error: dotnet command not found. Please install .NET SDK"
    wait_for_exit 1
fi

echo "Found .NET SDK: $(dotnet --version)"
echo

echo "Step 1: Creating tool manifest..."
if ! dotnet new tool-manifest --force; then
    echo "Error: Failed to create tool manifest"
    wait_for_exit 1
fi
echo "✓ Tool manifest created"

echo
echo "Step 2: Installing dotnet-ef tool..."
if ! dotnet tool install dotnet-ef; then
    echo "Error: Failed to install dotnet-ef"
    wait_for_exit 1
fi
echo "✓ dotnet-ef tool installed"

echo
echo "Step 3: Creating migration 'Initial Create'..."
if ! dotnet ef migrations add "Initial Create" --output-dir Data/Migrations; then
    echo "Error: Failed to create migration"
    wait_for_exit 1
fi
echo "✓ Migration 'Initial Create' created"

echo
echo "Step 4: Updating database..."
if ! dotnet ef database update; then
    echo "Error: Failed to update database"
    wait_for_exit 1
fi
echo "✓ Database updated"

echo
echo "========================================"
echo "SUCCESS: Database migrations completed!"
echo "========================================"

wait_for_exit 0