#!/bin/bash

echo "=== Removing EF Core Migrations ==="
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

echo "WARNING: This will remove ALL migrations and drop the database!"
echo
read -p "Are you sure you want to continue? (y/N): " confirm

if [[ ! "$confirm" =~ ^[Yy]$ ]]; then
    echo "Operation cancelled."
    wait_for_exit 0
fi

echo
echo "Step 1: Dropping database..."
if ! dotnet ef database drop --force; then
    echo "Warning: Database drop failed or database doesn't exist. Continuing..."
fi

echo
echo "Step 2: Removing migrations folder..."
if [ -d "Data/Migrations" ]; then
    if rm -rf "Data/Migrations"; then
        echo "Removed Data/Migrations folder"
    else
        echo "Warning: Failed to remove Data/Migrations folder"
    fi
else
    echo "Migrations folder not found"
fi

echo
echo "Step 3: Cleaning bin and obj folders..."
if [ -d "bin" ]; then
    if rm -rf "bin"; then
        echo "Removed bin folder"
    else
        echo "Warning: Failed to remove bin folder"
    fi
else
    echo "bin folder not found"
fi

if [ -d "obj" ]; then
    if rm -rf "obj"; then
        echo "Removed obj folder"
    else
        echo "Warning: Failed to remove obj folder"
    fi
else
    echo "obj folder not found"
fi

echo
echo "Step 4: Restoring packages..."
if ! dotnet restore; then
    echo "Error: Failed to restore packages"
    wait_for_exit 1
fi

echo
echo "========================================"
echo "SUCCESS: All migrations and database removed!"
echo "You can now create new migrations."
echo "========================================"

wait_for_exit 0