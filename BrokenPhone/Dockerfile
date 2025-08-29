# ---------- Build stage ----------
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /source

# Copy solution & projects (cache-friendly restore)
COPY *.sln .
COPY */*.csproj ./
RUN for f in *.csproj; do mkdir -p "${f%.*}"; done
COPY . .

# (Optional) trust corp CAs for restore
 RUN apt-get update && apt-get install -y --no-install-recommends curl unzip ca-certificates && rm -rf /var/lib/apt/lists/*
 COPY ./certs/corp-root.crt /usr/local/share/ca-certificates/corp-root.crt
 COPY ./certs/corp-sub.crt  /usr/local/share/ca-certificates/corp-sub.crt
 RUN update-ca-certificates

# Restore & publish
RUN dotnet restore BROKEN_PHONE.sln
RUN dotnet publish "BrokenTelephone.Api/BrokenTelephone.Api.csproj" -c Release -o /app/publish

# Fetch, run installer (v1.12.0), then collect artifacts to a stable path
RUN curl -sSfL https://github.com/open-telemetry/opentelemetry-dotnet-instrumentation/releases/download/v1.12.0/otel-dotnet-auto-install.sh -o /tmp/otel-dotnet-auto-install.sh \
 && chmod +x /tmp/otel-dotnet-auto-install.sh \
 && /tmp/otel-dotnet-auto-install.sh \
 && mkdir -p /otel-dotnet-auto \
 && cp -R /root/.otel-dotnet-auto/* /otel-dotnet-auto/ \
 && rm -rf /root/.otel-dotnet-auto /tmp/otel-dotnet-auto-install.sh

# ---------- Runtime stage ----------
FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app

# Copy app and the auto-instrumentation payload from build stage
COPY --from=build /app/publish ./
COPY --from=build /otel-dotnet-auto /otel-dotnet-auto

# Enable auto-instrumentation (Debian/glibc base → linux-x64 path)
ENV OTEL_DOTNET_AUTO_HOME=/otel-dotnet-auto \
    CORECLR_ENABLE_PROFILING=1 \
    CORECLR_PROFILER="{918728DD-259F-4A6A-AC2B-B85E1B658318}" \
    CORECLR_PROFILER_PATH=/otel-dotnet-auto/linux-x64/OpenTelemetry.AutoInstrumentation.Native.so

# (Exporter target usually comes from docker-compose)
# ENV OTEL_EXPORTER_OTLP_ENDPOINT=http://opentelemetry-collector:4317
# ENV OTEL_EXPORTER_OTLP_INSECURE=true
# ENV OTEL_SERVICE_NAME=broken-telephone-api

ENTRYPOINT ["dotnet", "BrokenTelephone.Api.dll"]
