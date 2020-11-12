#Using multi-stage build for an efficient image assembly

# STAGE 1: Specifying base/parent .NET SDK docker image
FROM mcr.microsoft.com/dotnet/core/sdk:3.1 AS build-env

# Setting working directory for the instructions that follow
WORKDIR /api

# Copy solution file from host to the container
COPY *.sln .

# Copy F# project files from host to the container for both projects
COPY src/guidelines/*.fsproj ./src/guidelines/
COPY src/guidelines_api/*.fsproj ./src/guidelines_api/

# Run dotnet restore shell command into container to install all dependencies
# described in the *.fsproj files
RUN dotnet restore

# Copy everything else for each project from host to container
COPY src/guidelines/. ./src/guidelines/
COPY src/guidelines_api/. ./src/guidelines_api/

# Changing working directory for the instructions that follow
WORKDIR /api/src/guidelines_api

# Run a dotnet publish shell command into container
# using configuration: Release, and output director: out
RUN dotnet publish -c Release -o out

# STAGE 2: Specifying base/parent .NET Runtime docker image
FROM mcr.microsoft.com/dotnet/core/aspnet:3.1

# Changing working directory for the instructions that follow
WORKDIR /api

# Copying from STAGE 1 (build-env) the build output (compiled application) 
# to current directory in container
COPY --from=build-env /api/src/guidelines_api/out .

# Expose port
EXPOSE 8080

# Setting ASPNETCORE_URLS environment variable
ENV ASPNETCORE_URLS=http://*:8080

# Setting GOOGLE_APPLICATION_CREDENTIALS environment variable
# required for storing the path to credentials for Firebase Application Authentication
ENV GOOGLE_APPLICATION_CREDENTIALS=./firebase/healthify-care-dev-firebase-adminsdk-o2adh-71d08b77e3.json
# Needs to be transfered to Secret
ENV X_API_KEY = "some-secret-key-1234"

# Start application by providing "dotnet guidelines_api.dll" as an entrypoint command and argument.
ENTRYPOINT ["dotnet", "guidelines_api.dll"]