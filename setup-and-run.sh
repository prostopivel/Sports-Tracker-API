#!/bin/bash

echo "Cleaning up previous containers and images..."
docker-compose down

echo "Removing old images..."
docker rmi fitness-tracker-api-api 2>/dev/null || true

echo "Setting up FitnessTracker API..."

mkdir -p https database/init logs

echo "Checking project structure..."
if [ ! -f "src/FitnessTracker.API/FitnessTracker.API.csproj" ]; then
    echo "ERROR: FitnessTracker.API.csproj not found!"
    echo "Current directory structure:"
    find . -name "*.csproj" | head -20
    exit 1
fi

echo "Creating empty wwwroot directory for images..."
mkdir -p src/FitnessTracker.API/wwwroot

echo "Adding .gitkeep to track empty wwwroot in Git..."
touch src/FitnessTracker.API/wwwroot/.gitkeep

echo "Generating HTTPS certificate..."
dotnet dev-certs https --export-path ./https/aspnetapp.pfx --password "PavelIsCoolProgrammer2025" --trust

if [ $? -eq 0 ]; then
    echo "HTTPS certificate created"
else
    echo "Failed to create certificate"
    exit 1
fi

echo "Creating database initialization script..."
cat > database/init/01-init.sql << 'EOF'
-- Create the database if it doesn't exist
SELECT 'CREATE DATABASE fitnesstracker'
WHERE NOT EXISTS (SELECT FROM pg_database WHERE datname = 'fitnesstracker')\gexec

-- Connect to the fitness tracker database
\c fitnesstracker;

-- Enable UUID extension
CREATE EXTENSION IF NOT EXISTS "uuid-ossp";
EOF

echo "Building and starting containers..."
docker-compose up --build

echo "Setup complete! API available at:"
echo "   HTTP:  http://localhost:5000"
echo "   HTTPS: https://localhost:5001"
echo "   PGAdmin: http://localhost:8080"

echo "Press any key to continue..."
read -n 1 -s