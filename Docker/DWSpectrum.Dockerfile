# Dockerfile created by CreateMatrix, do not modify by hand
# Product: DWSpectrum
# Description: DW Spectrum IPVMS
# Company: digitalwatchdog
# Release: digitalwatchdog
# LSIO: False

# https://support.networkoptix.com/hc/en-us/articles/205313168-Nx-Witness-Operating-System-Support
# Latest Ubuntu supported for v6 is Noble
# Base images are built in this repo, see Docker/NxBase*.Dockerfile
FROM docker.io/ptr727/nx-base:ubuntu-noble

# Labels
ARG LABEL_NAME="DWSpectrum"
ARG LABEL_DESCRIPTION="DW Spectrum IPVMS"
ARG LABEL_VERSION="6.1.4.43821"

# Download URL and version
# Current values are defined by the build pipeline
ARG DOWNLOAD_X64_URL="https://updates.networkoptix.com/digitalwatchdog/43821/dwspectrum-server_update-6.1.4.43821-linux_x64.zip"
ARG DOWNLOAD_ARM64_URL="https://updates.networkoptix.com/digitalwatchdog/43821/dwspectrum-server_update-6.1.4.43821-linux_arm64.zip"
ARG DOWNLOAD_VERSION="6.1.4.43821"

# Used for ${COMPANY_NAME} setting the server user and install directory
ARG RUNTIME_NAME="digitalwatchdog"

# Global builder variables
# https://docs.docker.com/engine/reference/builder/#automatic-platform-args-in-the-global-scope
ARG \
    # Platform of the build result. Eg linux/amd64, linux/arm/v7, windows/amd64
    TARGETPLATFORM \
    # Architecture component of TARGETPLATFORM
    TARGETARCH \
    # Platform of the node performing the build
    BUILDPLATFORM

# Prevent EULA and confirmation prompts in installers
ARG DEBIAN_FRONTEND=noninteractive

# Media server user and directory name
ENV COMPANY_NAME=${RUNTIME_NAME}

# Labels
LABEL name=${LABEL_NAME}-${DOWNLOAD_VERSION} \
    description=${LABEL_DESCRIPTION} \
    version=${LABEL_VERSION} \
    maintainer="Pieter Viljoen <ptr727@users.noreply.github.com>"

# Download the installer file
WORKDIR /temp
COPY download.sh /temp/download.sh
RUN /bin/bash /temp/download.sh "${DOWNLOAD_X64_URL}" "${DOWNLOAD_ARM64_URL}" "${TARGETPLATFORM:-}"

# Install the mediaserver
RUN apt-get update \
    && apt-get install --no-install-recommends --yes \
        ./vms_server.deb \
    # Cleanup
    && apt-get clean \
    && apt-get autoremove --purge --yes \
    && rm -rf /var/lib/apt/lists/* \
    && rm -rf /temp

WORKDIR /

# Add the mediaserver ${COMPANY_NAME} user to the sudoers group
# Only allow sudo no password access to the root-tool and to one exact chown
RUN echo "${COMPANY_NAME} ALL = NOPASSWD: /opt/${COMPANY_NAME}/mediaserver/bin/root-tool" > /etc/sudoers.d/${COMPANY_NAME}
# Keep the open-file limit set by entrypoint.sh, sudo resets it to 1024 otherwise
RUN echo "Defaults!/opt/${COMPANY_NAME}/mediaserver/bin/root-tool rlimit_nofile=user" >> /etc/sudoers.d/${COMPANY_NAME}
# Used by entrypoint.sh, which must run exactly this command
RUN echo "${COMPANY_NAME} ALL = NOPASSWD: /usr/bin/chown --recursive ${COMPANY_NAME}\:${COMPANY_NAME} /opt/${COMPANY_NAME}/mediaserver/etc" >> /etc/sudoers.d/${COMPANY_NAME}
# The mode sudo recommends, visudo --check rejects the default 0644
RUN chmod 0440 /etc/sudoers.d/${COMPANY_NAME}

# Copy the entrypoint.sh launch script
# entrypoint.sh will run the mediaserver and root-tool
COPY entrypoint.sh /opt/entrypoint.sh
RUN chmod +x /opt/entrypoint.sh

# Run the entrypoint as the mediaserver ${COMPANY_NAME} user
# Note that this user exists in the container and does not directly map to a user on the host
USER ${COMPANY_NAME}

# Runs entrypoint.sh on container start
ENTRYPOINT ["/opt/entrypoint.sh"]

# Expose port 7001
EXPOSE 7001

# Create mount points
# Link config directly to internal paths
# /mnt/config/etc:opt/digitalwatchdog/mediaserver/etc
# /mnt/config/nx_ini:/home/digitalwatchdog/.config/nx_ini
# /mnt/config/var:/opt/digitalwatchdog/mediaserver/var
# /media is for recordings
# /backup is for backups
# /analytics is for analytics
VOLUME /media /backup /analytics
