# Build del back end ShellFarming.Api (sirve la landing como estático)
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ShellFarming.sln ./
COPY src/ShellFarming.Core/ShellFarming.Core.csproj src/ShellFarming.Core/
COPY src/ShellFarming.Api/ShellFarming.Api.csproj src/ShellFarming.Api/
RUN dotnet restore src/ShellFarming.Api/ShellFarming.Api.csproj
COPY src/ src/
COPY landing/ landing/
RUN dotnet publish src/ShellFarming.Api/ShellFarming.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "ShellFarming.Api.dll"]
