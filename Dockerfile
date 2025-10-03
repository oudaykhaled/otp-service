# #First stage base image
# FROM mcr.microsoft.com/dotnet/sdk:5.0 AS build

# WORKDIR /source

# #copy cs project and restore dependencies
# COPY *.csproj .
# RUN dotnet restore

# #copy and publish application files
# COPY . .
# RUN dotnet publish -c release -o /app

# FROM mcr.microsoft.com/dotnet/aspnet:5.0
# WORKDIR /app
# COPY --from=build /app .

# ENTRYPOINT ["dotnet", "OTPApi.dll"]


#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base

ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT="Production"
ARG CONNECTION_STRING
ENV ConnectionStrings__DefaultConnection=${CONNECTION_STRING}
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src  

COPY ["./OTPApi/OTPApi.csproj", "OTPApi/"]

RUN dotnet restore "./OTPApi/OTPApi.csproj"
COPY . .
WORKDIR "/src/OTPApi"
RUN dotnet build "OTPApi.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "OTPApi.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "OTPApi.dll"]