# Using multi-stage build for an efficient image assembly

# STAGE 1: Specifying base/parent .NET SDK docker image
FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build

# Setting CONTAINER working directory for the instructions that follow
WORKDIR /api

# Copy solution file from HOST to the CONTAINER
COPY *.sln .

# Copy F# project files from HOST to the CONTAINER for both projects
COPY src/guidelines/*.fsproj ./src/guidelines/
COPY src/guidelines_api/*.fsproj ./src/guidelines_api/

# Run dotnet restore shell command into the CONTAINER to install all dependencies described in the *.fsproj files
RUN dotnet restore ./src/guidelines/guidelines.fsproj
RUN dotnet restore ./src/guidelines_api/guidelines_api.fsproj

# # Copy DATA for GUIDELINES project from HOST to CONTAINER
COPY src/guidelines/data/prod/. ./src/guidelines/data/prod/
COPY src/guidelines/data/test/. ./src/guidelines/data/test/
 
# # Copy *fs files for both projects
COPY src/guidelines/*.fs ./src/guidelines/
COPY src/guidelines_api/*.fs ./src/guidelines_api/
 
# # Copy OTHER files for GUIDELINES_API 
COPY src/guidelines_api/app.yaml ./src/guidelines_api/app.yaml
COPY src/guidelines_api/web.config ./src/guidelines_api/web.config

# Changing working directory for the instructions that follow
WORKDIR /api/src/guidelines_api

# Run a dotnet publish shell command into container
# using configuration: Release, and output director: out
RUN dotnet publish -c Release -o out

# STAGE 2: Specifying base/parent .NET Runtime docker image
FROM mcr.microsoft.com/dotnet/aspnet:7.0

# Changing working directory for the instructions that follow
WORKDIR /api

# Copying from STAGE 1 (build-env) the build output (compiled application) to current directory in CONTAINER
COPY --from=build /api/src/guidelines_api/out .
COPY --from=build /api/src/guidelines/data/prod ./src/guidelines/data/prod/
COPY --from=build /api/src/guidelines/data/test ./src/guidelines/data/test/

# Replace with proper JSON for PROD or DEV
COPY src/guidelines_api/firebase/healthify-care-dev-firebase-adminsdk-o2adh-71d08b77e3.json ./healthify-care-dev-firebase-adminsdk-o2adh-71d08b77e3.json
COPY src/guidelines_api/firebase/healthify-care-dev-firebase-adminsdk-o2adh-71d08b77e3.json ./healthify-care-dev-firebase-adminsdk-o2adh-71d08b77e3.json

# Expose port
EXPOSE 8081

# Setting ASPNETCORE_URLS environment variable
ENV ASPNETCORE_URLS=http://*:8081

# Setting GOOGLE_APPLICATION_CREDENTIALS environment variable
# required for storing the path to credentials for Firebase Application Authentication
# Replace with proper JSON for PROD or DEV
ENV GOOGLE_APPLICATION_CREDENTIALS "./healthify-care-dev-firebase-adminsdk-o2adh-71d08b77e3.json"

# Needs to be transferred to secret
ENV X_API_KEY "3r9fih394nrf7gx34fyevwuhgfvwaieuyfg"

# Start application by providing "dotnet guidelines_api.dll" as an entrypoint command and argument.
ENTRYPOINT ["dotnet", "guidelines_api.dll"]