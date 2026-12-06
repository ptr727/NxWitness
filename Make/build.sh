#!/bin/bash

set -Eeuo pipefail

## Dependencies:
# sudo apt update && sudo apt upgrade --yes
# sudo apt install dotnet-sdk-10.0 docker-compose docker-buildx --yes

## Test installing in container:
# docker run -it --rm ubuntu:noble /bin/bash
# docker run -it --rm lsiobase/ubuntu:noble /bin/bash
# export DEBIAN_FRONTEND=noninteractive
# apt-get update && apt-get upgrade --yes
# apt-get install --no-install-recommends --yes ca-certificates unzip wget mc nano strace gdb
# wget --output-document=./vms_server.zip https://updates.networkoptix.com/metavms/38488/metavms-server_update-6.0.0.38488-linux_x64-beta.zip
# unzip -d ./download_zip ./vms_server.zip
# cp ./download_zip/metavms-server-6.0.0.38488-linux_x64-beta.deb ./vms_server.deb
# Install:
# apt-get install --no-install-recommends --yes ./vms_server.deb
# Extract DEB package:
# dpkg-deb -R ./vms_server.deb ./vms_server
# Debug install errors:
# dpkg --debug=72200 --install ./vms_server.deb

## Docker cleanup:
# df
# docker image prune --all
# docker system prune --all --force --volumes

## Attach to running image:
# docker exec --interactive --tty [containername] /bin/bash

## Usage:
# ./create.sh : Update Version.json and Matrix.json and create Dockerfiles.
# PUSH_BASE_IMAGES=true ./build.sh : Build docker images from Dockerfiles and push base images.
# ./test.sh : Create and build and launch compose Test.yml compose stack.
# ./clean.sh : Shutdown compose stack and delete images.

function Usage {
    echo "Usage: build.sh [--help | -h]"
    echo "Builds the base images and every product image for linux/amd64 and linux/arm64, and loads the amd64 targets."
    echo "Set PUSH_BASE_IMAGES=true to push the base images, which needs a Docker Hub login."
    echo "Exits 64 when it refuses an argument."
}

function Refuse {
    refused="true"
    echo "build.sh: unknown argument: $1" >&2
    echo "Run build.sh --help for usage." >&2
    exit 64
}

function OnExit {
    local status=$?
    if [[ ${status} -eq 64 && ${refused} != "true" ]]; then
        exit 1
    fi
}

function OnSignal {
    local signal="$1"
    local status="$2"
    local waited=0
    if [[ ${#pids[@]} -ne 0 ]]; then
        kill "${pids[@]}" 2>/dev/null || :
        while kill -0 "${pids[@]}" 2>/dev/null && [[ ${waited} -lt 100 ]]; do
            sleep 0.1 || :
            waited=$((waited + 1))
        done
        if kill -0 "${pids[@]}" 2>/dev/null; then
            kill -s KILL "${pids[@]}" 2>/dev/null || :
        fi
        wait "${pids[@]}" || :
    fi
    echo "build.sh: interrupted by SIG${signal}" >&2
    trap - "${signal}"
    kill -s "${signal}" "$$" || :
    exit "${status}"
}

function RunChild {
    local i=${n}
    "$@" &
    pids[i]=$!
    n=$((n + 1))
    wait "${pids[i]}"
    unset 'pids[i]'
}

refused="false"
pids=()
n=0
trap OnExit EXIT
trap 'OnSignal INT 130' INT
trap 'OnSignal TERM 143' TERM

ShowUsage="false"
for Argument in "$@"; do
    case "${Argument}" in
    --help | -h) ShowUsage="true" ;;
    *) Refuse "${Argument}" ;;
    esac
done
if [[ "${ShowUsage}" == "true" ]]; then
    Usage
    exit 0
fi

DockerDirectory="$(cd "$(dirname "${BASH_SOURCE[0]}")/../Docker" && pwd)"

# Build Dockerfile
function BuildDockerfile {
    # Build x64 and ARM64 targets
    RunChild docker buildx build --platform linux/amd64,linux/arm64 --tag "test_${1,,}" --file "${DockerDirectory}/$1.Dockerfile" "${DockerDirectory}"
    # Build and load x64 target
    RunChild docker buildx build --platform linux/amd64 --load --tag "test_${1,,}" --file "${DockerDirectory}/$1.Dockerfile" "${DockerDirectory}"
}

# Build base Dockerfile
function BuildBaseDockerfile {
    local PushBaseImages
    local RegistryCacheFrom
    PushBaseImages="${PUSH_BASE_IMAGES:-false}"
    RegistryCacheFrom="--cache-from=type=registry,ref=$2"
    # Build x64 and ARM64 targets
    if [[ "${PushBaseImages}" == "true" ]]; then
        RunChild docker buildx build --platform linux/amd64,linux/arm64 --push --cache-to=type=inline "${RegistryCacheFrom}" --tag "$2" --file "${DockerDirectory}/$1.Dockerfile" "${DockerDirectory}"
    else
        RunChild docker buildx build --platform linux/amd64,linux/arm64 "${RegistryCacheFrom}" --tag "$2" --file "${DockerDirectory}/$1.Dockerfile" "${DockerDirectory}"
    fi
    # Build and load x64 target
    RunChild docker buildx build --platform linux/amd64 --load "${RegistryCacheFrom}" --tag "$2" --file "${DockerDirectory}/$1.Dockerfile" "${DockerDirectory}"
}

# Create and use multi platform build environment
if ! docker buildx inspect "nxwitness" >/dev/null 2>&1; then
    docker buildx create --name "nxwitness"
fi
export BUILDX_BUILDER="nxwitness"

# Login to docker Hub if pushing base images
if [[ "${PUSH_BASE_IMAGES:-false}" == "true" ]]; then
    echo "Pushing base images with inline cache metadata. Please login to Docker Hub if not already logged in."
    docker login
fi

# Build base Dockerfiles
BuildBaseDockerfile "NxBase" "docker.io/ptr727/nx-base:ubuntu-noble"
BuildBaseDockerfile "NxBase-LSIO" "docker.io/ptr727/nx-base-lsio:ubuntu-noble"

# Build Dockerfiles
BuildDockerfile "NxGo"
BuildDockerfile "NxGo-LSIO"
BuildDockerfile "NxMeta"
BuildDockerfile "NxMeta-LSIO"
BuildDockerfile "NxWitness"
BuildDockerfile "NxWitness-LSIO"
BuildDockerfile "DWSpectrum"
BuildDockerfile "DWSpectrum-LSIO"
BuildDockerfile "WisenetWAVE"
BuildDockerfile "WisenetWAVE-LSIO"
