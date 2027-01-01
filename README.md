# NxWitness <!-- omit from toc -->

Docker images for Network Optix Nx Witness and OEM-branded VMS products.

This is a project to build and publish Docker images for various [Network Optix][networkoptix-link] VMS products, in an Ubuntu and a [LinuxServer][lsio-link] base image variant of each product.

## Build and Distribution <!-- omit from toc -->

- **Source Code**: [GitHub][github-link] for source, issues, and CI/CD pipelines.
- **Versioned Releases**: [GitHub Releases][releases-link] for version-tagged source archives.
- **Docker Images**: [Docker Hub][hub-link] for the published container images.

### Build Status <!-- omit from toc -->

[![Release Status][releasebuildstatus-shield]][actions-link]\
[![Last Commit][lastcommit-shield]][github-link]\
[![Coverage][coverage-shield]][coverage-link]

### Releases <!-- omit from toc -->

The images are rebuilt and published weekly on Monday, on demand, or when an automated update of the upstream versions reaches `main`. A GitHub release follows when the version is new.

[![GitHub Release][github-release-shield]][releases-link]\
[![GitHub Pre-Release][github-pre-release-shield]][releases-link]

**Docker releases**:

[NxWitness][nxwitness-docker-hub-link]:\
[![NxWitness Stable][hubnxwitnessstable-shield]][nxwitness-docker-hub-link]\
[![NxWitness Latest][hubnxwitnesslatest-shield]][nxwitness-docker-hub-link]\
[![NxWitness RC][hubnxwitnessrc-shield]][nxwitness-docker-hub-link]\
[![NxWitness Beta][hubnxwitnessbeta-shield]][nxwitness-docker-hub-link]

[NxWitness-LSIO][nxwitness-lsio-docker-hub-link]:\
[![NxWitness-LSIO Stable][hubnxwitnesslsiostable-shield]][nxwitness-lsio-docker-hub-link]\
[![NxWitness-LSIO Latest][hubnxwitnesslsiolatest-shield]][nxwitness-lsio-docker-hub-link]\
[![NxWitness-LSIO RC][hubnxwitnesslsiorc-shield]][nxwitness-lsio-docker-hub-link]\
[![NxWitness-LSIO Beta][hubnxwitnesslsiobeta-shield]][nxwitness-lsio-docker-hub-link]

[NxMeta][nxmeta-docker-hub-link]:\
[![NxMeta Stable][hubnxmetastable-shield]][nxmeta-docker-hub-link]\
[![NxMeta Latest][hubnxmetalatest-shield]][nxmeta-docker-hub-link]\
[![NxMeta RC][hubnxmetarc-shield]][nxmeta-docker-hub-link]\
[![NxMeta Beta][hubnxmetabeta-shield]][nxmeta-docker-hub-link]

[NxMeta-LSIO][nxmeta-lsio-docker-hub-link]:\
[![NxMeta-LSIO Stable][hubnxmetalsiostable-shield]][nxmeta-lsio-docker-hub-link]\
[![NxMeta-LSIO Latest][hubnxmetalsiolatest-shield]][nxmeta-lsio-docker-hub-link]\
[![NxMeta-LSIO RC][hubnxmetalsiorc-shield]][nxmeta-lsio-docker-hub-link]\
[![NxMeta-LSIO Beta][hubnxmetalsiobeta-shield]][nxmeta-lsio-docker-hub-link]

[NxGo][nxgo-docker-hub-link]:\
[![NxGo Stable][hubnxgostable-shield]][nxgo-docker-hub-link]\
[![NxGo Latest][hubnxgolatest-shield]][nxgo-docker-hub-link]\
[![NxGo RC][hubnxgorc-shield]][nxgo-docker-hub-link]\
[![NxGo Beta][hubnxgobeta-shield]][nxgo-docker-hub-link]

[NxGo-LSIO][nxgo-lsio-docker-hub-link]:\
[![NxGo-LSIO Stable][hubnxgolsiostable-shield]][nxgo-lsio-docker-hub-link]\
[![NxGo-LSIO Latest][hubnxgolsiolatest-shield]][nxgo-lsio-docker-hub-link]\
[![NxGo-LSIO RC][hubnxgolsiorc-shield]][nxgo-lsio-docker-hub-link]\
[![NxGo-LSIO Beta][hubnxgolsiobeta-shield]][nxgo-lsio-docker-hub-link]

[DWSpectrum][dwspectrum-docker-hub-link]:\
[![DWSpectrum Stable][hubdwspectrumstable-shield]][dwspectrum-docker-hub-link]\
[![DWSpectrum Latest][hubdwspectrumlatest-shield]][dwspectrum-docker-hub-link]\
[![DWSpectrum RC][hubdwspectrumrc-shield]][dwspectrum-docker-hub-link]\
[![DWSpectrum Beta][hubdwspectrumbeta-shield]][dwspectrum-docker-hub-link]

[DWSpectrum-LSIO][dwspectrum-lsio-docker-hub-link]:\
[![DWSpectrum-LSIO Stable][hubdwspectrumlsiostable-shield]][dwspectrum-lsio-docker-hub-link]\
[![DWSpectrum-LSIO Latest][hubdwspectrumlsiolatest-shield]][dwspectrum-lsio-docker-hub-link]\
[![DWSpectrum-LSIO RC][hubdwspectrumlsiorc-shield]][dwspectrum-lsio-docker-hub-link]\
[![DWSpectrum-LSIO Beta][hubdwspectrumlsiobeta-shield]][dwspectrum-lsio-docker-hub-link]

[WisenetWAVE][wisenetwave-docker-hub-link]:\
[![WisenetWAVE Stable][hubwisenetwavestable-shield]][wisenetwave-docker-hub-link]\
[![WisenetWAVE Latest][hubwisenetwavelatest-shield]][wisenetwave-docker-hub-link]\
[![WisenetWAVE RC][hubwisenetwaverc-shield]][wisenetwave-docker-hub-link]\
[![WisenetWAVE Beta][hubwisenetwavebeta-shield]][wisenetwave-docker-hub-link]

[WisenetWAVE-LSIO][wisenetwave-lsio-docker-hub-link]:\
[![WisenetWAVE-LSIO Stable][hubwisenetwavelsiostable-shield]][wisenetwave-lsio-docker-hub-link]\
[![WisenetWAVE-LSIO Latest][hubwisenetwavelsiolatest-shield]][wisenetwave-lsio-docker-hub-link]\
[![WisenetWAVE-LSIO RC][hubwisenetwavelsiorc-shield]][wisenetwave-lsio-docker-hub-link]\
[![WisenetWAVE-LSIO Beta][hubwisenetwavelsiobeta-shield]][wisenetwave-lsio-docker-hub-link]

### Release Notes <!-- omit from toc -->

**Version: 2.16**:

**Summary**:

- The LSIO images now read `.ini` files from `/config/ini`. Check any file already there before updating, since it was ignored before and now takes effect.
- The mediaserver can open 32000 files, up from Docker's usual default of 1024.
- Added the libraries that the USB camera plugin and the bundled AI plugin were missing.
- External plugins can be mounted into the images, see [External Plugins](#external-plugins).
- The Compose files and examples now allow 120 seconds for a clean stop. Recreate existing containers with this setting.

See [Release History][history] for complete release notes and older versions.

## Getting Started <!-- omit from toc -->

**Getting started with a simple test compose file**:

```yaml
# compose.yaml

name: nxwitness-lsio-test

# Test using Docker volumes, which are kept until removed
volumes:
  config:
    name: nxwitness-lsio-test-config
  media:
    name: nxwitness-lsio-test-media
  backup:
    name: nxwitness-lsio-test-backup
  analytics:
    name: nxwitness-lsio-test-analytics

services:
  nxwitness-lsio:
    # Use the image matching your product
    image: docker.io/ptr727/nxwitness-lsio:stable
    container_name: nxwitness-lsio-test-container
    restart: unless-stopped
    stop_grace_period: 120s # Docker's default is 10 seconds
    network_mode: bridge
    ports:
      # Expose the service on port 7203
      - 7203:7001
    environment:
      - TZ=America/Los_Angeles
    volumes:
      # Map to your real storage in production
      - config:/config
      - media:/media
      - backup:/backup
      - analytics:/analytics
    tmpfs:
      # Keep mediaserver's Unix socket and tmp files in RAM
      - /tmp:size=1g,mode=1777
```

```shell
# Launch the service
docker compose up --detach

# Open your web browser on the local machine port 7203
echo "Nx Witness LSIO:" "https://$HOSTNAME:7203/"

# Shut the service down, add --volumes to also delete its volumes
docker compose down
```

**Example of a service in production**:

```yaml
name: nxmeta

networks:

  public-network: # External macvlan network
    name: ${PUBLIC_NETWORK_NAME}
    external: true
  local-network: # External bridge network
    name: ${LOCAL_NETWORK_NAME}
    external: true
  stack-network: # Stack network
    name: nxmeta-stack-network


services:

  nxmeta:
    image: docker.io/ptr727/nxmeta-lsio:latest
    container_name: nxmeta
    hostname: nxmeta
    domainname: ${DOMAIN_NAME}
    restart: unless-stopped
    stop_grace_period: 120s # Docker's default is 10 seconds
    user: root
    group_add:
      - ${DOCKER_GROUP_ID}
    security_opt: # Set with care
      - seccomp=unconfined
      - apparmor=unconfined
    devices: # Pass through Intel/AMD iGPU for hardware accelerated video
      - /dev/dri
    environment:
      - TZ=${TZ}
      - PUID=${USER_NONROOT_ID} # Run as non-root user
      - PGID=${USERS_GROUP_ID}
    volumes: # ZFS volumes
      - ${APPDATA_DIR}/nxmeta/config:/config
      - ${NVR_DIR}/media:/media # ssdpool/nvr-media
      - ${NVR_DIR}/backup:/backup # hddpool/nvr-backup
      - ${NVR_DIR}/analytics:/analytics # ssdpool/nvr-analytics
    tmpfs: # Keep mediaserver's Unix socket and tmp files in RAM
      - /tmp:size=1g,mode=1777
    networks:
      public-network:
        ipv4_address: ${NXMETA_IP} # Static IP
        mac_address: ${NXMETA_MAC} # Static MAC
      local-network:
      stack-network:
    labels:
      - traefik.enable=true # Traefik SSL proxy
      # Two-hostname pattern (DNS records configured externally, e.g.
      # in your LAN DNS or hosts file): an A/AAAA `nxmeta -> ${NXMETA_IP}`
      # points at the dedicated macvlan IP above for direct access,
      # and a CNAME `nxmeta-web -> <traefik-host>` fronts the service
      # with SSL termination. Traefik routes only the `-web` hostname;
      # the bare hostname bypasses Traefik entirely.
      - traefik.http.routers.nxmeta.rule=HostRegexp(`^nxmeta-web${DOMAIN_REGEX}$$`)
      - traefik.http.services.nxmeta.loadbalancer.server.scheme=https
      - traefik.http.services.nxmeta.loadbalancer.server.port=7001
```

## Table of Contents <!-- omit from toc -->

- [Products](#products)
- [Overview](#overview)
  - [Introduction](#introduction)
  - [Base Images](#base-images)
  - [LinuxServer](#linuxserver)
- [Installation](#installation)
- [Configuration](#configuration)
  - [LSIO Volumes](#lsio-volumes)
  - [Non-LSIO Volumes](#non-lsio-volumes)
  - [External Plugins](#external-plugins)
  - [Ports](#ports)
  - [Environment Variables](#environment-variables)
  - [Network Mode](#network-mode)
- [Examples](#examples)
  - [LSIO Docker Create](#lsio-docker-create)
  - [LSIO Docker Compose](#lsio-docker-compose)
  - [Non-LSIO Docker Compose](#non-lsio-docker-compose)
  - [Unraid Template](#unraid-template)
- [Product Information](#product-information)
  - [Release Information](#release-information)
  - [Advanced Configuration](#advanced-configuration)
- [Build Process](#build-process)
- [Known Issues](#known-issues)
- [Troubleshooting](#troubleshooting)
  - [Missing Storage](#missing-storage)
- [Questions or Issues](#questions-or-issues)
- [3rd Party Tools](#3rd-party-tools)
- [License](#license)

## Products

The project supports the following product variants:

- [Network Optix][networkoptix-link] [Nx Witness VMS][nxwitness-link] (not available for purchase in the US)
- [Network Optix][networkoptix-link] [Nx Meta VMS][nxmeta-link] (developer and early access version of Nx Witness)
- [Network Optix][networkoptix-link] [Nx Go VMS][nxgo-link] (version of Nx Witness targeted at transportation sector)
- [Digital Watchdog][digitalwatchdog-link] [DW Spectrum IPVMS][dwspectrum-link] (US licensed and OEM-branded version of Nx Witness)
- [Hanwha Vision][hanwhavision-link] [Wisenet WAVE VMS][wisenetwave-link] (US licensed and OEM-branded version of Nx Witness)

## Overview

### Introduction

I ran DW Spectrum in my home lab on an Ubuntu Virtual Machine, and wanted to run it in Docker. At the time Network Optix provided no support for Docker. I did find [The Home Repot NxWitness][thehomegithub-link] project, which inspired me to create this project.

I started with individual repositories for Nx Witness, Nx Meta, and DW Spectrum. That soon became cumbersome with lots of duplication, and I combined all product flavors into this one project.

Today Network Optix supports [Docker][nxdocker-link] as an experimental feature. They publish [build scripts][nxgithubdocker-link], and container images for each product in the [Nx image registry][nxregistry-link]. Those images carry version-specific, per-architecture tags. Only the Nx Meta image also has a `latest` tag.

### Base Images

The project creates two variants of each product using different base images:

- [Ubuntu][ubuntu-link] using [ubuntu:noble][ubuntudocker-link] base image.
- [LinuxServer][lsio-link] using [lsiobase/ubuntu:noble][ubuntulsiodocker-link] base image.

The build pipeline also publishes internal base images (`ptr727/nx-base:ubuntu-noble` and
`ptr727/nx-base-lsio:ubuntu-noble`) built from `ubuntu:noble` and `lsiobase/ubuntu:noble`
to reduce CI cache churn. These base images are not intended for end-user deployments.

Note that smaller base images like [Alpine][alpine-link] are not [supported][nxossupport-link] by the mediaserver.

### LinuxServer

The [LinuxServer (LSIO)][lsio-link] base images provide valuable container functionality:

- The LSIO images are based on [s6-overlay][s6overlay-link], are updated weekly, and LSIO [produces][lsiofleet-link] containers for many popular open source applications.
- LSIO allows us to [specify][lsiopuid-link] the user account to use when running the mediaserver, while still running the `root-tool` as `root` (required for license enforcement).
- Running as non-root is a [best practice][dockernonroot-link], and required if we need user specific permissions when accessing mapped volumes.
- The [nxvms-docker][nxgithubcompose-link] project takes a different approach. It runs only the mediaserver, under the `${COMPANY_NAME}` account, and no longer runs the `root-tool`. That account does not readily map to a user on the host system.

## Installation

Images are published on [Docker Hub][hub-link]:

- [NxWitness][nxwitness-docker-hub-link]: `docker pull docker.io/ptr727/nxwitness`
- [NxWitness-LSIO][nxwitness-lsio-docker-hub-link]: `docker pull docker.io/ptr727/nxwitness-lsio`
- [NxMeta][nxmeta-docker-hub-link]: `docker pull docker.io/ptr727/nxmeta`
- [NxMeta-LSIO][nxmeta-lsio-docker-hub-link]: `docker pull docker.io/ptr727/nxmeta-lsio`
- [NxGo][nxgo-docker-hub-link]: `docker pull docker.io/ptr727/nxgo`
- [NxGo-LSIO][nxgo-lsio-docker-hub-link]: `docker pull docker.io/ptr727/nxgo-lsio`
- [DWSpectrum][dwspectrum-docker-hub-link]: `docker pull docker.io/ptr727/dwspectrum`
- [DWSpectrum-LSIO][dwspectrum-lsio-docker-hub-link]: `docker pull docker.io/ptr727/dwspectrum-lsio`
- [WisenetWAVE][wisenetwave-docker-hub-link]: `docker pull docker.io/ptr727/wisenetwave`
- [WisenetWAVE-LSIO][wisenetwave-lsio-docker-hub-link]: `docker pull docker.io/ptr727/wisenetwave-lsio`

Images are tagged as follows:

- `latest`: The newest release build, including one Network Optix has not yet published for general delivery, e.g. `docker pull docker.io/ptr727/nxmeta:latest`.
- `stable`: The newest release build Network Optix has published for general delivery, e.g. `docker pull docker.io/ptr727/nxmeta:stable`.
- `rc`: Latest RC version, e.g. `docker pull docker.io/ptr727/nxmeta:rc`.
- `beta`: Latest Beta version, e.g. `docker pull docker.io/ptr727/nxmeta:beta`
- `develop`: Builds created from the develop branch, e.g. `docker pull docker.io/ptr727/nxmeta:develop`.
- `develop-stable`: The develop branch's stable build, e.g. `docker pull docker.io/ptr727/nxmeta:develop-stable`.
- `develop-[version]`: A develop build at a specific version, e.g. `docker pull docker.io/ptr727/nxmeta:develop-6.1.3.43301`.
- `[version]`: Release version number, e.g. `docker pull docker.io/ptr727/nxmeta:5.2.2.37996`.

Notes:

- Where a label has no build of its own, `latest` falls back to `stable`, then `rc`, then `beta`, and `stable` falls back to `latest`. So `latest` and `stable` are the same version when every release build is published for general delivery. With no release build at all, both can point to an RC or a Beta.
- `rc` and `beta` tags are only built when Nx publishes RC and Beta builds. They may be older than the current `latest` or `stable` builds.
- One publish run covers one branch. The weekly schedule rebuilds `main` and picks up the latest upstream Ubuntu updates.
- A push to `main` changing `Make/Matrix.json` publishes at once, so a new Nx version ships without waiting for the schedule. Only a push by the codegen App or Dependabot triggers this. A push by a person does not publish.
- The `develop` tags are published by starting the publisher manually from `develop`.
- Merging code or dependency updates does not republish images. The published images change only when their content changes.
- See [Build Process][build-process] for more details.

## Configuration

User accounts and directory names are based on the product variant exposed by the `${COMPANY_NAME}` variable:

- NxWitness: `networkoptix`
- DWSpectrum: `digitalwatchdog`
- NxGo: `networkoptix`
- NxMeta: `networkoptix-metavms`
- WisenetWAVE: `hanwha`

### LSIO Volumes

The LSIO images [re-link][init-nx-relocate] various internal paths to `/config`.

- `/config` : Configuration files:
  - `/opt/${COMPANY_NAME}/mediaserver/etc` links to `/config/etc` : Configuration.
  - `/config/ini` : Additional configuration, set as the `.ini` file location using `NX_INI_DIR`.
  - `/opt/${COMPANY_NAME}/mediaserver/var` links to `/config/var` : State and logs.
- `/media` : Recording files.
- `/backup` : Backup recording files.
- `/analytics` : Analytics data.

### Non-LSIO Volumes

The non-LSIO images must be mapped directly to the installed paths, refer to the [nxvms-docker][nxgithubvolumes-link] page for details.

- `/opt/${COMPANY_NAME}/mediaserver/etc` : Configuration.
- `/home/${COMPANY_NAME}/.config/nx_ini` : Additional configuration.
- `/opt/${COMPANY_NAME}/mediaserver/var` : State and logs.
- `/media` : Recording files.
- `/backup` : Backup recording files.
- `/analytics` : Analytics data.

### External Plugins

Add a custom or [Marketplace][nxmarketplace-link] plugin by mounting its directory below `/opt/${COMPANY_NAME}/mediaserver/bin/plugins`, one mount per plugin, for LSIO and non-LSIO images alike.

E.g. for `libmy_plugin.so` and NxWitness:

```yaml
    volumes:
      - /mnt/nxwitness/plugins/my_plugin:/opt/networkoptix/mediaserver/bin/plugins/my_plugin:ro
```

- The directory in the container must have the same name as the library, without the `lib` prefix and the `.so` extension.
- The directory must be directly below `plugins`. The mediaserver ignores a deeper or differently named directory, and logs no error.
- Always mount the plugin read-only using `:ro`. The mediaserver uses a writable mount as a storage location, and creates media directories and databases in it.
- Do not mount over the `plugins` directory itself. That hides the plugins installed by Nx.
- Plugins load when the mediaserver starts. Enable an analytics plugin per camera in the desktop client. The mediaserver sends it video only while that camera is recorded or viewed. Do one of those before deciding that the plugin does not work.

Verify that the plugin loaded by looking for its `Loaded Server plugin` line in the log. A `Failed loading Server plugin` line gives the reason it did not load. The log keeps lines from earlier starts, so check that the timestamp matches the latest start:

```shell
docker exec "<container>" bash -c 'grep "my_plugin" "/opt/${COMPANY_NAME}/mediaserver/var/log/main.log"'
```

The images include sample plugins that are not loaded by default, and that can be used to test a mount. Copy the sample analytics plugin to the host, then mount it as `sample_analytics_plugin`:

```shell
mkdir -p /mnt/nxwitness/plugins/sample_analytics_plugin
docker run --rm --entrypoint cat docker.io/ptr727/nxwitness-lsio:stable /opt/networkoptix/mediaserver/bin/plugins_optional/libsample_analytics_plugin.so > /mnt/nxwitness/plugins/sample_analytics_plugin/libsample_analytics_plugin.so
```

Remove the sample plugin after testing. It generates fake objects on any camera it is enabled for.

### Ports

- `7001` : Default server port.

### Environment Variables

- `PUID` : User Id, LSIO only, optional.
- `PGID` : Group Id, LSIO only, optional.
- `TZ` : Timezone, e.g. `America/Los_Angeles`.

See [LSIO docs][lsiopuid-link] for usage of `PUID` and `PGID` that allow the mediaserver to run under a user account and the root-tool to run as root.

### Network Mode

Any network mode can be used, but `host` mode is recommended with license keys. The keys are bound to hardware attributes that include the MAC address, which can [change][nxgithublicenses-link] in `bridge` mode.

## Examples

### LSIO Docker Create

```shell
docker create \
  --name=nxwitness-lsio-test-container \
  --hostname=nxwitness-lsio-test-host \
  --domainname=foo.bar.net \
  --restart=unless-stopped \
  --stop-timeout=120 \
  --network=host \
  --env TZ=America/Los_Angeles \
  --volume /mnt/nxwitness/config:/config:rw \
  --volume /mnt/nxwitness/media:/media:rw \
  docker.io/ptr727/nxwitness-lsio:stable

docker start nxwitness-lsio-test-container
```

### LSIO Docker Compose

```yaml
services:
  nxwitness:
    image: docker.io/ptr727/nxwitness-lsio:stable
    container_name: nxwitness-lsio-test-container
    restart: unless-stopped
    stop_grace_period: 120s # Docker's default is 10 seconds
    network_mode: host
    environment:
      # - PUID=65534 # id $user
      # - PGID=65534 # id $group
      - TZ=America/Los_Angeles
    volumes:
      - /mnt/nxwitness/config:/config
      - /mnt/nxwitness/media:/media
    tmpfs:
      # Keep mediaserver's Unix socket and tmp files in RAM
      - /tmp:size=1g,mode=1777
```

### Non-LSIO Docker Compose

```yaml
services:
  nxwitness:
    image: docker.io/ptr727/nxwitness:stable
    container_name: nxwitness-test-container
    restart: unless-stopped
    stop_grace_period: 120s # Docker's default is 10 seconds
    network_mode: host
    volumes:
      - /mnt/nxwitness/config/etc:/opt/networkoptix/mediaserver/etc
      - /mnt/nxwitness/config/nx_ini:/home/networkoptix/.config/nx_ini
      - /mnt/nxwitness/config/var:/opt/networkoptix/mediaserver/var
      - /mnt/nxwitness/media:/media
    tmpfs:
      # Keep mediaserver's Unix socket and tmp files in RAM
      - /tmp:size=1g,mode=1777
```

### Unraid Template

- Add the template [URL][unraid] `https://github.com/ptr727/NxWitness/tree/main/Unraid` to the "Template Repositories" section, at the bottom of the "Docker" configuration tab, and click "Save".
- Create a new container by clicking the "Add Container" button, select the desired product template from the dropdown.
- If using Unassigned Devices for media storage, use `RW/Slave` access mode.
- Use `nobody` and `users` identifiers, `PUID=99` and `PGID=100`.
- Set "Docker Stop Timeout" to 120 seconds in the Unraid Docker settings. The default of 10 seconds can stop the mediaserver before it shuts down cleanly.
- Register the Unraid filesystems in the `additionalLocalFsTypes` advanced settings, see the [Missing Storage][missing-storage] section for help.

## Product Information

### Release Information

- Nx Witness:
  - [Releases JSON API][nxwitnessreleases-link]
  - [Downloads][nxwitnessdownload-link]
  - [Beta Downloads][nxwitnessbetadownload-link]
  - [Release Notes][nxwitnessreleasenotes-link]
- Nx Meta:
  - [Releases JSON API][nxmetareleases-link]
  - [How to Get a Build][nxmetabuild-link]
  - [Request Developer Licenses][getalicense-link]
  - [Downloads][nxmetadownload-link]
  - [Beta Downloads][nxmetabetadownload-link]
- Nx Go:
  - [Releases JSON API][nxgoreleases-link]
  - [Downloads][nxgodownload-link]
  - [Beta Downloads][nxgobetadownload-link]
  - [Release Notes][nxgoreleasenotes-link]
- DW Spectrum:
  - [Releases JSON API][dwspectrumreleases-link]
  - [Downloads][dwspectrumdownload-link]
  - [Release Notes][dwspectrumreleasenotes-link]
- Wisenet WAVE:
  - [Releases JSON API][wisenetwavereleases-link]
  - [Downloads][wisenetwavedownload-link]
  - [Release Notes][wisenetwavereleasenotes-link]

### Advanced Configuration

- `mediaserver.conf` [Configuration][configoptions-link]: `https://[hostname]:[port]/#/server-documentation`
- `nx_vms_server.ini` [Configuration][iniconfig-link]: `https://[hostname]:[port]/api/iniConfig/`
- Advanced Server Configuration: `https://[hostname]:[port]/#/settings/advanced`
- Storage Reporting: `https://[hostname]:[port]/#/health/storages`

## Build Process

**Build overview**:

- [`CreateMatrix`][create-matrix] is used to update available product versions, and to create Docker files for all product permutations.
- [`Version.json`][version-json] is updated using the mediaserver [Releases JSON API][nxwitnessreleases-link] and [Packages API][packages-link].
- The logic follows the same pattern as used by the [Nx Open][releaseinfo-link] desktop client logic.
- The "released" status of a build follows the same method Nx uses in [`isBuildPublished()`][isbuildpublished-link]. From the [Releases JSON API][nxwitnessreleases-link], `release_date` must be greater than `0` and `release_delivery_days` must be `0` or greater.
- [`Matrix.json`][matrix-json] is created from the `Version.json` file and is used during pipeline builds using a [Matrix][matrix-link] strategy.
- Automated builds use [GitHub Actions][github-actions-docs-link]:
  - Pull requests run unit tests, and a fast representative amd64 smoke build of `NxMeta` and `NxMeta-LSIO` ([`test-pull-request.yml`][test-pull-request-workflow]). The smoke build is gated on a change to a file the images are built from, [`Matrix.json`][matrix-json] and [`Version.json`][version-json] included. The full matrix is not built on every PR.
  - Publishing runs on one branch at a time ([`publish-release.yml`][publish-release-workflow]). The weekly schedule publishes `main`. A manual dispatch from `main` or `develop` publishes that branch, which is how `develop` is published. A `develop` publish also cuts a GitHub prerelease. A dispatch from any other branch publishes nothing.
  - A push to `main` that changes [`Matrix.json`][matrix-json] also publishes `main`, but only when the codegen App or Dependabot made it. A push by a person does not publish.
  - Any other merge does not publish. A merge to `main` ships in the next publish of `main`: the weekly run, a qualifying [`Matrix.json`][matrix-json] push, or a dispatch. A merge to `develop` ships only when someone dispatches the publisher from `develop`.
- Version history is maintained and used by `CreateMatrix` such that generic tags, e.g. `latest`, will never result in a lesser version number, i.e. break-fix-forward only, see [Issue #62][issue-62-link] for details on Nx re-publishing "released" builds using an older version breaking already upgraded systems.

**Local testing**:

- Run `cd ./Make` and [`./test.sh`][test-sh], the following will be executed:
  - [`create.sh`][create-sh]: Creates the Dockerfiles and updates the latest version information using `CreateMatrix`.
  - [`build.sh`][build-sh]: Builds the Dockerfiles using `docker buildx build`.
  - [`up.sh`][up-sh]: Launch a Docker Compose stack [`Test.yml`][test-yml] to run all product variants.
- Ctrl-Click on the links to launch the web UI for each of the product variants.
- Run [`clean.sh`][clean-sh] to shutdown the compose stack and cleanup images.

## Known Issues

- Licensing:
  - Camera recording license keys are activated and bound to hardware attributes of the host server collected by the `root-tool` that is required to run as `root`.
  - Requiring the `root-tool` to run as root overly complicates running the `mediaserver` as a non-root user. The license checks also need a stable MAC address, see [Network Mode][network-mode].
  - Do not set the `no-new-privileges` security option on the non-LSIO images. It stops `sudo` from starting the `root-tool`, so the mediaserver cannot read those hardware attributes.
  - Docker containers are supposed to be portable, and moving containers between hosts will break license activation.
  - Nx's own [`nxvms-docker`][nxgithubcompose-link] reference image [disabled `root-tool` in late 2025][nxvms-docker-roottool-link] by setting `ignoreRootTool=true` in `mediaserver.conf` and dropping their separate `root-tool` container. This trades hardware-ID license enforcement for a simpler unprivileged container. NxWitness does **not** follow this change, because licensed deployments would lose activation. This will be revisited only if Nx publishes a clearer official position on Docker licensing without `root-tool`.
  - This applies to the license keys the Pro edition uses. The [Enterprise edition][nxenterprise-link] uses monthly subscriptions instead.
  - Nx to fix: Associate Pro licenses with a cloud account, not the local hardware.
- Storage Management:
  - The mediaserver attempts to automatically decide what storage to use.
  - Filesystem types are filtered out if not on the [supported list][nxgithubstorage-link]. The list omits ZFS, but the mediaserver accepts it.
  - Mounted volumes are ignored if they share a mount device, even if logically separate. ZFS datasets each have their own device, so they are not affected.
  - Unwanted `Nx MetaVMS Media` directories are created on any discoverable writable storage.
  - Nx to fix: Eliminate the elaborate filesystem filter logic and use only the admin specified storage locations.
- Configuration Files:
  - `.conf` configuration files are located in a static `mediaserver/etc` location while `.ini` configuration files default to a user-account dependent location, e.g. `/home/${COMPANY_NAME}/.config/nx_ini`. The LSIO images use `/config/ini` instead.
  - There is no value in having a server use per-user configuration directories, and it is inconsistent to mix configuration file locations.
  - Nx to fix: Store all configuration files in `mediaserver/etc`.
- Archiving:
  - Nx makes no distinction between recording and archiving storage, archive is basically just a recording mirror without any capacity or retention benefit.
  - Recording storage is typically high speed low latency high cost low capacity SSD/NVMe arrays, while archival playback storage is very high capacity low cost magnetic media arrays.
  - Nx to fix: Implement something akin to archiving in [Milestone XProtect VMS][milestone-link] where recording storage is separate from long term archival storage.
- Break-Fix-Version-Forward:
  - Nx product versions published via their releases API occasionally go backwards, e.g. `release`: v4.3 -> v5.0 -> v4.3.
  - Nx supports forward-only in-place upgrades, e.g. v4.3 to v5.0, but not v5.0 to v4.3.
  - Publishing generic tags, e.g. `latest`, using a version that regresses, e.g. v4.3 -> v5.0 -> v4.3 breaks deployments, see [Issue #62][issue-62-link] for details.
  - `CreateMatrix` tooling keeps track of published versions, and prevents version regression of generic `stable`, `latest`, `rc`, and `beta` tags.
  - Nx to fix: Release break-fix-version-forward only via release APIs.

## Troubleshooting

Common deployment problems and how to diagnose them.

### Missing Storage

The following section will help troubleshoot common problems with missing storage.\
If this does not help, please contact [Network Optix Support][nxsupport-link].\
Please do not open a GitHub issue unless you are positive the issue is with the `Dockerfile`.

Confirm that all the mounted volumes are listed in the available storage locations in the [web admin][nxwebadmin-link] portal.

Enable [debug logging][nxdebuglogging-link] in the mediaserver:\
Edit `mediaserver.conf`, set `logLevel=verbose`, restart the server.\
Look for clues in `/opt/${COMPANY_NAME}/mediaserver/var/log/main.log`.

E.g.

```log
VERBOSE nx::vms::server::fs: shfs /media fuse.shfs - duplicate
VERBOSE nx::vms::server::fs: /dev/sdb8 /media btrfs - duplicate
DEBUG QnStorageSpaceRestHandler(0x7f85043b0b00): Return 0 storages and 1 protocols
```

Get a list of the mapped volume mounts in the running container, and verify that each one is listed in the `Mounts` section. For the LSIO images that includes `/config` and `/media`:

```shell
docker ps --no-trunc
docker container inspect "<container>"
```

Launch a shell in the running container and get a list of filesystem mounts:

```shell
docker ps --no-trunc
docker exec --interactive --tty "<container>" /bin/bash
cat /proc/mounts
exit
```

Example output for ZFS (note that ZFS support [was added][nxreleasenotes-link] in v5.0):

```shell
ssdpool/appdata /config zfs rw,noatime,xattr,posixacl 0 0
nvrpool/nvr /media zfs rw,noatime,xattr,posixacl 0 0
ssdpool/docker /archive zfs rw,noatime,xattr,posixacl 0 0
```

Mount `/config` is on device `ssdpool/appdata` and filesystem is `zfs`.\
Mount `/media` is on device `nvrpool/nvr` and filesystem is `zfs`.\
Mount `/archive` is on device `ssdpool/docker` and filesystem is `zfs`.

In this case the devices are unique and the mediaserver accepts `zfs`, so all three mounts can be used, and nothing needs to be registered.

Example output for Unraid FUSE:

```shell
shfs /config fuse.shfs rw,nosuid,nodev,noatime,user_id=0,group_id=0,allow_other 0 0
shfs /media fuse.shfs rw,nosuid,nodev,noatime,user_id=0,group_id=0,allow_other 0 0
shfs /archive fuse.shfs rw,nosuid,nodev,noatime,user_id=0,group_id=0,allow_other 0 0
```

In this case there are two issues. The device is `shfs` for all three mounts, and a mount that repeats an accepted device can be filtered as a duplicate. The filesystem type is `fuse.shfs`, which is not supported and needs to be registered.

Log file output for Unraid FUSE:

```log
VERBOSE nx::vms::server::fs: shfs /config fuse.shfs - added
VERBOSE nx::vms::server::fs: shfs /media fuse.shfs - added
VERBOSE nx::vms::server::fs: shfs /archive fuse.shfs - duplicate
```

The `/archive` mount is classified as a duplicate and ignored. Map just `/media`, and do not map `/archive` at all.\
Alternatively, use the "Unassigned Devices" plugin. Dedicate e.g. an XFS formatted SSD drive to `/media` and/or `/config`.

Example output for Unraid BTRFS:

```shell
/dev/sdb8 /test btrfs rw,relatime,space_cache,subvolid=5,subvol=/test 0 0
/dev/sdb8 /config btrfs rw,relatime,space_cache,subvolid=5,subvol=/config 0 0
/dev/sdb8 /media btrfs rw,relatime,space_cache,subvolid=5,subvol=/media 0 0
/dev/sdb8 /archive btrfs rw,relatime,space_cache,subvolid=5,subvol=/archive 0 0
```

```log
VERBOSE nx::vms::server::fs: /dev/sdb8 /test btrfs - added
VERBOSE nx::vms::server::fs: /dev/sdb8 /config btrfs - duplicate
VERBOSE nx::vms::server::fs: /dev/sdb8 /media btrfs - duplicate
VERBOSE nx::vms::server::fs: /dev/sdb8 /archive btrfs - duplicate
```

In this example the `/test` volume was accepted, but all other volumes on `/dev/sdb8` were ignored as duplicates.

Add the required filesystem types in the [advanced configuration][advanced-configuration] menu.
Edit the `additionalLocalFsTypes` option and add the required filesystem types, e.g. `fuse.shfs,btrfs`, restart the server.

To my knowledge there is no solution to duplicate devices being filtered, please contact [Network Optix Support][nxsupport-link] and ask them to stop filtering filesystem types and devices.

## Questions or Issues

I am not affiliated with Network Optix, I cannot provide support for their products, please contact [Network Optix Support][nxsupport-link] for product support issues.\
If there are issues with the Docker build scripts used in this project, please create a [GitHub Issue][issues-link].\
Note that I only test and run `nxmeta-lsio:stable` in my home lab, other images get very little to no testing, please test accordingly.

For a question or an idea about the images, use [Discussions][discussions-link]. See [`CONTRIBUTING.md`][contributing] for what a report needs.

Read [Troubleshooting][troubleshooting] before filing an issue about missing or ignored storage, as the cause is almost always the mediaserver filesystem and device filtering described there.

## 3rd Party Tools

The third-party tools, libraries, and actions this project depends on.

- [actionlint][actionlint-link]: GitHub Actions workflow linter.
- [AwesomeAssertions][awesomeassertions-link]: Assertion library for .NET tests.
- [Codecov][codecov-link]: Coverage reporting service.
- [CodeRabbit][coderabbit-link]: AI code review service.
- [CSharpier][csharpier-link]: C# code formatter.
- [cspell][cspell-link]: Spell checker.
- [Docker][docker-link]: Container build and runtime platform.
- [dotnet-outdated][dotnet-outdated-link]: Outdated NuGet dependency reporter.
- [DW Spectrum][dwspectrum-link]: Video management system from Digital Watchdog, built on Nx Witness.
- [editorconfig-checker][editorconfig-checker-link]: Line-ending and whitespace linter.
- [GitHub Actions][github-actions-link]: CI and automation runner.
- [GitHub Copilot][github-copilot-link]: AI coding assistant and code reviewer.
- [GitHub Dependabot][dependabot-link]: Dependency update bot.
- [Husky.Net][husky-link]: Git hook manager for .NET.
- [jq][jq-link]: JSON processor.
- [LinuxServer][lsio-link]: Publisher of container base images and application images.
- [markdownlint-cli2][markdownlint-link]: Markdown linter.
- [Microsoft.Extensions.Http.Resilience][resilience-link]: Resilience pipeline for HttpClient.
- [Microsoft.Testing.Platform][microsoft-testing-platform-link]: Test runner and extension host for .NET.
- [Nerdbank.GitVersioning][nbgv-link]: Version computation from git height.
- [Nx Go][nxgo-link]: Video management system from Network Optix for the transportation sector.
- [Nx Meta][nxmeta-link]: Developer and early access video management system from Network Optix.
- [Nx Witness][nxwitness-link]: Video management system from Network Optix.
- [Polly][polly-link]: Resilience and transient-fault-handling library for .NET.
- [Qodo][qodo-link]: AI code review service.
- [s6-overlay][s6overlay-link]: Process supervisor and init system for containers.
- [Serilog][serilog-link]: Structured logging library for .NET.
- [ShellCheck][shellcheck-link]: Shell script linter.
- [shfmt][shfmt-link]: Shell script formatter.
- [System.CommandLine][system-commandline-link]: Command-line parsing library for .NET.
- [Ubuntu][ubuntu-link]: Linux distribution.
- [uv][uv-link]: Python package and project manager.
- [Wisenet WAVE][wisenetwave-link]: Video management system from Hanwha Vision, built on Nx Witness.
- [xUnit.Net][xunit-link]: Test framework for .NET.

## License

Licensed under the [MIT License][license]\
![GitHub License][license-shield]

<!-- Sections -->

[advanced-configuration]: #advanced-configuration
[build-process]: #build-process
[missing-storage]: #missing-storage
[network-mode]: #network-mode
[troubleshooting]: #troubleshooting

<!-- Shields -->

[coverage-shield]: https://img.shields.io/codecov/c/github/ptr727/NxWitness/main?logo=codecov&label=Coverage
[github-pre-release-shield]: https://img.shields.io/github/v/release/ptr727/NxWitness?include_prereleases&filter=*-g*&logo=github&label=GitHub%20Pre-Release
[github-release-shield]: https://img.shields.io/github/v/release/ptr727/NxWitness?logo=github&label=GitHub%20Release
[hubdwspectrumbeta-shield]: https://img.shields.io/docker/v/ptr727/dwspectrum/beta?label=beta&logo=docker
[hubdwspectrumlatest-shield]: https://img.shields.io/docker/v/ptr727/dwspectrum/latest?label=latest&logo=docker
[hubdwspectrumlsiobeta-shield]: https://img.shields.io/docker/v/ptr727/dwspectrum-lsio/beta?label=beta&logo=docker
[hubdwspectrumlsiolatest-shield]: https://img.shields.io/docker/v/ptr727/dwspectrum-lsio/latest?label=latest&logo=docker
[hubdwspectrumlsiorc-shield]: https://img.shields.io/docker/v/ptr727/dwspectrum-lsio/rc?label=rc&logo=docker
[hubdwspectrumlsiostable-shield]: https://img.shields.io/docker/v/ptr727/dwspectrum-lsio/stable?label=stable&logo=docker
[hubdwspectrumrc-shield]: https://img.shields.io/docker/v/ptr727/dwspectrum/rc?label=rc&logo=docker
[hubdwspectrumstable-shield]: https://img.shields.io/docker/v/ptr727/dwspectrum/stable?label=stable&logo=docker
[hubnxgobeta-shield]: https://img.shields.io/docker/v/ptr727/nxgo/beta?label=beta&logo=docker
[hubnxgolatest-shield]: https://img.shields.io/docker/v/ptr727/nxgo/latest?label=latest&logo=docker
[hubnxgolsiobeta-shield]: https://img.shields.io/docker/v/ptr727/nxgo-lsio/beta?label=beta&logo=docker
[hubnxgolsiolatest-shield]: https://img.shields.io/docker/v/ptr727/nxgo-lsio/latest?label=latest&logo=docker
[hubnxgolsiorc-shield]: https://img.shields.io/docker/v/ptr727/nxgo-lsio/rc?label=rc&logo=docker
[hubnxgolsiostable-shield]: https://img.shields.io/docker/v/ptr727/nxgo-lsio/stable?label=stable&logo=docker
[hubnxgorc-shield]: https://img.shields.io/docker/v/ptr727/nxgo/rc?label=rc&logo=docker
[hubnxgostable-shield]: https://img.shields.io/docker/v/ptr727/nxgo/stable?label=stable&logo=docker
[hubnxmetabeta-shield]: https://img.shields.io/docker/v/ptr727/nxmeta/beta?label=beta&logo=docker
[hubnxmetalatest-shield]: https://img.shields.io/docker/v/ptr727/nxmeta/latest?label=latest&logo=docker
[hubnxmetalsiobeta-shield]: https://img.shields.io/docker/v/ptr727/nxmeta-lsio/beta?label=beta&logo=docker
[hubnxmetalsiolatest-shield]: https://img.shields.io/docker/v/ptr727/nxmeta-lsio/latest?label=latest&logo=docker
[hubnxmetalsiorc-shield]: https://img.shields.io/docker/v/ptr727/nxmeta-lsio/rc?label=rc&logo=docker
[hubnxmetalsiostable-shield]: https://img.shields.io/docker/v/ptr727/nxmeta-lsio/stable?label=stable&logo=docker
[hubnxmetarc-shield]: https://img.shields.io/docker/v/ptr727/nxmeta/rc?label=rc&logo=docker
[hubnxmetastable-shield]: https://img.shields.io/docker/v/ptr727/nxmeta/stable?label=stable&logo=docker
[hubnxwitnessbeta-shield]: https://img.shields.io/docker/v/ptr727/nxwitness/beta?label=beta&logo=docker
[hubnxwitnesslatest-shield]: https://img.shields.io/docker/v/ptr727/nxwitness/latest?label=latest&logo=docker
[hubnxwitnesslsiobeta-shield]: https://img.shields.io/docker/v/ptr727/nxwitness-lsio/beta?label=beta&logo=docker
[hubnxwitnesslsiolatest-shield]: https://img.shields.io/docker/v/ptr727/nxwitness-lsio/latest?label=latest&logo=docker
[hubnxwitnesslsiorc-shield]: https://img.shields.io/docker/v/ptr727/nxwitness-lsio/rc?label=rc&logo=docker
[hubnxwitnesslsiostable-shield]: https://img.shields.io/docker/v/ptr727/nxwitness-lsio/stable?label=stable&logo=docker
[hubnxwitnessrc-shield]: https://img.shields.io/docker/v/ptr727/nxwitness/rc?label=rc&logo=docker
[hubnxwitnessstable-shield]: https://img.shields.io/docker/v/ptr727/nxwitness/stable?label=stable&logo=docker
[hubwisenetwavebeta-shield]: https://img.shields.io/docker/v/ptr727/wisenetwave/beta?label=beta&logo=docker
[hubwisenetwavelatest-shield]: https://img.shields.io/docker/v/ptr727/wisenetwave/latest?label=latest&logo=docker
[hubwisenetwavelsiobeta-shield]: https://img.shields.io/docker/v/ptr727/wisenetwave-lsio/beta?label=beta&logo=docker
[hubwisenetwavelsiolatest-shield]: https://img.shields.io/docker/v/ptr727/wisenetwave-lsio/latest?label=latest&logo=docker
[hubwisenetwavelsiorc-shield]: https://img.shields.io/docker/v/ptr727/wisenetwave-lsio/rc?label=rc&logo=docker
[hubwisenetwavelsiostable-shield]: https://img.shields.io/docker/v/ptr727/wisenetwave-lsio/stable?label=stable&logo=docker
[hubwisenetwaverc-shield]: https://img.shields.io/docker/v/ptr727/wisenetwave/rc?label=rc&logo=docker
[hubwisenetwavestable-shield]: https://img.shields.io/docker/v/ptr727/wisenetwave/stable?label=stable&logo=docker
[lastcommit-shield]: https://img.shields.io/github/last-commit/ptr727/NxWitness?logo=github&label=Last%20Commit
[license-shield]: https://img.shields.io/github/license/ptr727/NxWitness
[releasebuildstatus-shield]: https://img.shields.io/github/actions/workflow/status/ptr727/NxWitness/publish-release.yml?branch=main&logo=github&label=Build%20Status

<!-- Distribution -->

[actions-link]: https://github.com/ptr727/NxWitness/actions
[discussions-link]: https://github.com/ptr727/NxWitness/discussions
[dwspectrum-docker-hub-link]: https://hub.docker.com/r/ptr727/dwspectrum
[dwspectrum-lsio-docker-hub-link]: https://hub.docker.com/r/ptr727/dwspectrum-lsio
[github-link]: https://github.com/ptr727/NxWitness
[issue-62-link]: https://github.com/ptr727/NxWitness/issues/62
[issues-link]: https://github.com/ptr727/NxWitness/issues
[nxgo-docker-hub-link]: https://hub.docker.com/r/ptr727/nxgo
[nxgo-lsio-docker-hub-link]: https://hub.docker.com/r/ptr727/nxgo-lsio
[nxmeta-docker-hub-link]: https://hub.docker.com/r/ptr727/nxmeta
[nxmeta-lsio-docker-hub-link]: https://hub.docker.com/r/ptr727/nxmeta-lsio
[nxwitness-docker-hub-link]: https://hub.docker.com/r/ptr727/nxwitness
[nxwitness-lsio-docker-hub-link]: https://hub.docker.com/r/ptr727/nxwitness-lsio
[releases-link]: https://github.com/ptr727/NxWitness/releases
[wisenetwave-docker-hub-link]: https://hub.docker.com/r/ptr727/wisenetwave
[wisenetwave-lsio-docker-hub-link]: https://hub.docker.com/r/ptr727/wisenetwave-lsio

<!-- Repo -->

[build-sh]: ./Make/build.sh
[clean-sh]: ./Make/clean.sh
[contributing]: ./CONTRIBUTING.md
[create-matrix]: ./CreateMatrix/
[create-sh]: ./Make/create.sh
[history]: ./HISTORY.md
[init-nx-relocate]: ./Docker/s6-overlay/s6-rc.d/init-nx-relocate/run
[license]: ./LICENSE
[matrix-json]: ./Make/Matrix.json
[publish-release-workflow]: ./.github/workflows/publish-release.yml
[test-pull-request-workflow]: ./.github/workflows/test-pull-request.yml
[test-sh]: ./Make/test.sh
[test-yml]: ./Make/Test.yml
[unraid]: ./Unraid
[up-sh]: ./Make/up.sh
[version-json]: ./Make/Version.json

<!-- External -->

[actionlint-link]: https://github.com/rhysd/actionlint
[alpine-link]: https://alpinelinux.org/
[awesomeassertions-link]: https://awesomeassertions.org/
[codecov-link]: https://about.codecov.io/
[coderabbit-link]: https://www.coderabbit.ai/
[configoptions-link]: https://support.networkoptix.com/hc/en-us/articles/360036389693-How-to-access-Nx-Server-configuration-options
[coverage-link]: https://app.codecov.io/gh/ptr727/NxWitness/tree/main
[csharpier-link]: https://csharpier.com/
[cspell-link]: https://cspell.org
[dependabot-link]: https://github.com/dependabot
[digitalwatchdog-link]: https://digital-watchdog.com/
[docker-link]: https://www.docker.com/
[dockernonroot-link]: https://docs.docker.com/develop/develop-images/dockerfile_best-practices/#user
[dotnet-outdated-link]: https://github.com/dotnet-outdated/dotnet-outdated
[dwspectrum-link]: https://dwspectrum.com/
[dwspectrumdownload-link]: https://dwspectrum.digital-watchdog.com/download/linux
[dwspectrumreleasenotes-link]: https://digital-watchdog.com/DWSpectrum-Releasenote/DWSpectrum.html
[dwspectrumreleases-link]: https://updates.vmsproxy.com/digitalwatchdog/releases.json
[editorconfig-checker-link]: https://github.com/editorconfig-checker/editorconfig-checker
[getalicense-link]: https://support.networkoptix.com/hc/en-us/articles/8693698259607-Get-a-License-for-Developers
[github-actions-docs-link]: https://docs.github.com/en/actions
[github-actions-link]: https://github.com/actions
[github-copilot-link]: https://github.com/features/copilot
[hanwhavision-link]: https://www.hanwhavision.com/us/
[hub-link]: https://hub.docker.com/u/ptr727
[husky-link]: https://alirezanet.github.io/Husky.Net/
[iniconfig-link]: https://meta.nxvms.com/docs/developers/knowledgebase/241-configuring-via-ini-files--iniconfig
[isbuildpublished-link]: https://github.com/networkoptix/nx_open/blob/526967920636d3119c92a5220290ecc10957bf12/vms/libs/nx_vms_update/src/nx/vms/update/releases_info.cpp#L31
[jq-link]: https://jqlang.org/
[lsio-link]: https://www.linuxserver.io/
[lsiofleet-link]: https://fleet.linuxserver.io/
[lsiopuid-link]: https://docs.linuxserver.io/general/understanding-puid-and-pgid
[markdownlint-link]: https://github.com/DavidAnson/markdownlint-cli2
[matrix-link]: https://docs.github.com/en/actions/using-jobs/using-a-matrix-for-your-jobs
[microsoft-testing-platform-link]: https://learn.microsoft.com/dotnet/core/testing/microsoft-testing-platform-intro
[milestone-link]: https://doc.milestonesys.com/en-US/bundle/doc1040_2025r3/page/content/standard_features/sf_mc/sf_systemoverview/mc_storageandarchivingexplained.htm
[nbgv-link]: https://github.com/dotnet/Nerdbank.GitVersioning
[networkoptix-link]: https://www.networkoptix.com/
[nxdebuglogging-link]: https://support.networkoptix.com/hc/en-us/articles/236033688-How-to-change-software-logging-level-and-how-to-get-logs
[nxdocker-link]: https://support.networkoptix.com/hc/en-us/articles/360037973573-Docker
[nxenterprise-link]: https://www.networkoptix.com/gen-6-enterprise
[nxgithubcompose-link]: https://github.com/networkoptix/nxvms-docker/blob/master/docker-compose.yaml
[nxgithubdocker-link]: https://github.com/networkoptix/nxvms-docker
[nxgithublicenses-link]: https://github.com/networkoptix/nxvms-docker#licenses-considerations
[nxgithubstorage-link]: https://github.com/networkoptix/nxvms-docker#storage-fs-types-support
[nxgithubvolumes-link]: https://github.com/networkoptix/nxvms-docker#volumes-description
[nxgo-link]: https://updates.networkoptix.com/nxgo
[nxgobetadownload-link]: https://cloud.nxgo.io/download/betas/linux
[nxgodownload-link]: https://cloud.nxgo.io/download/releases/linux
[nxgoreleasenotes-link]: https://updates.networkoptix.com/nxgo/#releases_list
[nxgoreleases-link]: https://updates.networkoptix.com/nxgo/releases.json
[nxmarketplace-link]: https://www.networkoptix.com/nx-meta/nx-integrations-marketplace/
[nxmeta-link]: https://meta.nxvms.com/
[nxmetabetadownload-link]: https://meta.nxvms.com/downloads/betas
[nxmetabuild-link]: https://support.networkoptix.com/hc/en-us/articles/32765347706135-How-to-get-a-VMS-build
[nxmetadownload-link]: https://meta.nxvms.com/download/linux
[nxmetareleases-link]: https://updates.vmsproxy.com/metavms/releases.json
[nxossupport-link]: https://support.networkoptix.com/hc/en-us/articles/205313168-Nx-Witness-Operating-System-Support
[nxregistry-link]: https://harbor.nxvms.dev/harbor/projects/3/repositories
[nxreleasenotes-link]: https://support.networkoptix.com/hc/en-us/articles/360042751193-Current-and-Past-Releases-Downloads-Release-Notes
[nxsupport-link]: https://support.networkoptix.com/hc/en-us/community/topics
[nxvms-docker-roottool-link]: https://github.com/networkoptix/nxvms-docker/commit/4285f93
[nxwebadmin-link]: https://support.networkoptix.com/hc/en-us/articles/115012831028-Nx-Server-Web-Admin
[nxwitness-link]: https://www.networkoptix.com/nx-witness/
[nxwitnessbetadownload-link]: https://beta.networkoptix.com/beta-builds/default
[nxwitnessdownload-link]: https://nxvms.com/download/linux
[nxwitnessreleasenotes-link]: https://www.networkoptix.com/all-nx-witness-release-notes
[nxwitnessreleases-link]: https://updates.vmsproxy.com/default/releases.json
[packages-link]: https://updates.networkoptix.com/default/38363/packages.json
[polly-link]: https://www.pollydocs.org/
[qodo-link]: https://www.qodo.ai/
[releaseinfo-link]: https://github.com/networkoptix/nx_open/blob/master/vms/libs/nx_vms_update/src/nx/vms/update/releases_info.cpp
[resilience-link]: https://learn.microsoft.com/dotnet/core/resilience/http-resilience
[s6overlay-link]: https://github.com/just-containers/s6-overlay
[serilog-link]: https://serilog.net/
[shellcheck-link]: https://www.shellcheck.net/
[shfmt-link]: https://github.com/mvdan/sh
[system-commandline-link]: https://github.com/dotnet/command-line-api
[thehomegithub-link]: https://github.com/thehomerepot/nxwitness
[ubuntu-link]: https://ubuntu.com/
[ubuntudocker-link]: https://hub.docker.com/_/ubuntu
[ubuntulsiodocker-link]: https://hub.docker.com/r/lsiobase/ubuntu
[uv-link]: https://docs.astral.sh/uv/
[wisenetwave-link]: https://www.hanwhavision.com/us/products/product-details/Wisenet-WAVE
[wisenetwavedownload-link]: https://www.hanwhavision.com/us/products/product-details/Wisenet-WAVE#downloads
[wisenetwavereleasenotes-link]: https://www.hanwhavision.com/us/wisenet-wave-vms-release-notes
[wisenetwavereleases-link]: https://updates.vmsproxy.com/hanwha/releases.json
[xunit-link]: https://xunit.net/
