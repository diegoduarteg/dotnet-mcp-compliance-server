FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY src/ComplianceMcpServer/ComplianceMcpServer.csproj src/ComplianceMcpServer/
RUN dotnet restore src/ComplianceMcpServer/ComplianceMcpServer.csproj
COPY src/ComplianceMcpServer/ src/ComplianceMcpServer/
RUN dotnet publish src/ComplianceMcpServer/ComplianceMcpServer.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ComplianceMcpServer.dll"]
