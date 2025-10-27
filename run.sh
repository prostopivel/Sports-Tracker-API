#!/bin/bash

echo "Starting containers..."
docker-compose up -d

echo "Setup complete! API available at:"
echo "   HTTP:  http://localhost:5000"
echo "   HTTPS: https://localhost:5001"
echo "   PGAdmin: http://localhost:8080"

echo "Press any key to continue..."
read -n 1 -s