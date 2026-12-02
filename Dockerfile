# Method: Use Docker to build and run the application 
# FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
# WORKDIR /src

# # 1. Copy all files .csproj to image file directory 
# COPY ["src/BaseCleanArchitecture.Domain/BaseCleanArchitecture.Domain.csproj", "src/BaseCleanArchitecture.Domain/"]

# COPY ["src/BaseCleanArchitecture.Application/BaseCleanArchitecture.Application.csproj", "src/BaseCleanArchitecture.Application/"]

# COPY ["src/BaseCleanArchitecture.Infrastructure/BaseCleanArchitecture.Infrastructure.csproj", "src/BaseCleanArchitecture.Infrastructure/"]

# COPY ["src/BaseCleanArchitecture.Api/BaseCleanArchitecture.Api.csproj", "src/BaseCleanArchitecture.Api/"]

# # (Tùy chọn) Nếu dùng Central Package Management, copy thêm file này trước khi restore:
# # COPY ["Directory.Packages.props", "./"]

# # Restore all Nuget dependencies into main project (install the reference dependencies also)
# RUN dotnet restore "src/BaseCleanArchitecture.Api/BaseCleanArchitecture.Api.csproj"

# # Copy entire source code into /src
# COPY . .

# # Build and Publish project (startup project)
# WORKDIR "/src/src/BaseCleanArchitecture.Api"
# RUN dotnet publish "BaseCleanArchitecture.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false


# # Runtime
# FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
# WORKDIR /app
# EXPOSE 8080

# # Copy the publish directory into /app directory
# COPY --from=build /app/publish .

# # Run the app
# ENTRYPOINT ["dotnet", "BaseCleanArchitecture.Api.dll"]


# Method 2: use Docker to copy build from Jenkins workspace to image file directory and run the application
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app/clean-arch
copy ./publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "BaseCleanArchitecture.Api.dll"]