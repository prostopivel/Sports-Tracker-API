-- Create the database if it doesn't exist
SELECT 'CREATE DATABASE fitnesstracker'
WHERE NOT EXISTS (SELECT FROM pg_database WHERE datname = 'fitnesstracker')\gexec

-- Connect to the fitness tracker database
\c fitnesstracker;

-- Enable UUID extension
CREATE EXTENSION IF NOT EXISTS "uuid-ossp";
