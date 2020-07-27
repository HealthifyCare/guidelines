FROM mcr.microsoft.com/dotnet/core/sdk:3.1 AS build-env

WORKDIR /src/guidelines_api
COPY guidelines_api.fsproj ./


RUN dotnet restore
# Copy everything else and build
COPY . ./
RUN dotnet publish -c Release -o out
# Build runtime image
FROM mcr.microsoft.com/dotnet/core/aspnet:3.1
WORKDIR /src/guidelines_api
COPY --from=build-env /src/guidelines_api/out .
EXPOSE 8080
ENV ASPNETCORE_URLS=http://*:8080
ENTRYPOINT ["dotnet", "guidelines_api.dll"]