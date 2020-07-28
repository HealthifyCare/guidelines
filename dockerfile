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
ENTRYPOINT ["dotnet", "guidelines_api.dll"]