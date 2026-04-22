# Build Stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /source

# Copy csproj and restore as distinct layers
# Note: We specify the path relative to the root
COPY IdeasCreativasMVC/*.csproj ./IdeasCreativasMVC/
RUN dotnet restore ./IdeasCreativasMVC/IdeasCreativasMVC.csproj

# Copy everything else and build
COPY . .
RUN dotnet publish IdeasCreativasMVC/IdeasCreativasMVC.csproj -c Release -o /app

# Run Stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .

# Expose the port
ENV ASPNETCORE_URLS=http://+:80
EXPOSE 80

ENTRYPOINT ["dotnet", "IdeasCreativasMVC.dll"]
