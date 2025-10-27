#!/bin/bash

echo "Stopping containers..."
docker stop $(docker ps -q)

echo "Press any key to continue..."
read -n 1 -s