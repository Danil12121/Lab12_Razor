FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["Lab12_Razor.csproj", "./"]
RUN dotnet restore "Lab12_Razor.csproj"
COPY . .
RUN dotnet build "Lab12_Razor.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Lab12_Razor.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "TaxiPark.dll"]