#!/bin/bash


echo "Installing backend packages..."
cd Api
dotnet restore
dotnet add package Microsoft.EntityFrameworkCore
dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL
dotnet add package Swashbuckle.AspNetCore


cd ..


echo "Installing frontend packages..."
cd frontend
npm install
npm install axios antd react-router-dom