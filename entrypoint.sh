#!/bin/bash
set -e

echo "Waiting for database to be ready..."
sleep 10

echo "Applying database migrations..."
# Run migrations on the published DLL
dotnet ef database update --assembly ECommerce.dll --startup-assembly ECommerce.dll || echo "Migration step skipped or failed."

echo "Starting backend application..."
exec dotnet ECommerce.dll