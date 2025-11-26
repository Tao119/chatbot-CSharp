-- Initialize database for Medical ChatBot
CREATE EXTENSION IF NOT EXISTS "uuid-ossp";

-- Create database if not exists
SELECT 'CREATE DATABASE medicalchatbot'
WHERE NOT EXISTS (SELECT FROM pg_database WHERE datname = 'medicalchatbot');