FROM mcr.microsoft.com/dotnet/core/sdk:3.1 AS build-env

WORKDIR /api

COPY *.sln .
COPY src/guidelines/*.fsproj ./src/guidelines/
COPY src/guidelines_api/*.fsproj ./src/guidelines_api/

RUN dotnet restore

COPY src/guidelines/. ./src/guidelines/
COPY src/guidelines_api/. ./src/guidelines_api/

WORKDIR /api/src/guidelines_api
RUN dotnet publish -c Release -o out
# Build runtime image
FROM mcr.microsoft.com/dotnet/core/aspnet:3.1
WORKDIR /api
COPY --from=build-env /api/src/guidelines_api/out .
EXPOSE 8080
ENV ASPNETCORE_URLS=http://*:8080
ENV GOOGLE_APPLICATION_CREDENTIALS="./firebase/healthify-care-dev-firebase-adminsdk-o2adh-71d08b77e3.json"
ENTRYPOINT ["dotnet", "guidelines_api.dll"]