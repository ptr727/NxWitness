#!/bin/bash

set -Eeuo pipefail

# The mediaserver asks for 32000 open files, but root-tool cannot raise the limit in a container
# Raise both processes' soft limit here, to the hard limit where that is lower
if [[ "$(ulimit -Sn)" -lt 32000 ]]; then
    ulimit -Sn 32000 || ulimit -Sn "$(ulimit -Hn)"
fi

# Launch the root-tool as root in the background using &
echo "Launching root-tool"
sudo "/opt/${COMPANY_NAME}/mediaserver/bin/root-tool" &

# Docker creates a missing bind mount source owned by root, and sudo allows only this exact chown
MEDIASERVER_ETC="/opt/${COMPANY_NAME}/mediaserver/etc"
if [[ ! -w "${MEDIASERVER_ETC}" || (-e "${MEDIASERVER_ETC}/mediaserver.conf" && ! -w "${MEDIASERVER_ETC}/mediaserver.conf") ]]; then
    echo "Changing ownership on ${MEDIASERVER_ETC}"
    sudo --non-interactive /usr/bin/chown --recursive "${COMPANY_NAME}:${COMPANY_NAME}" "${MEDIASERVER_ETC}" ||
        echo "Warning: failed to change ownership on ${MEDIASERVER_ETC}, continuing" >&2
fi

# Tell mediaserver it is running under Docker so it reports its OS variant correctly
# https://github.com/networkoptix/nxvms-docker/commit/54bbd16
# Inject at runtime rather than build time because the recommended non-LSIO setup
# bind-mounts /opt/${COMPANY_NAME}/mediaserver/etc from the host, which hides any
# build-time edit. Check for any `currentOsVariantOverride=` key (regardless of
# value) so we never duplicate the line on subsequent starts and never override
# a value the user explicitly set themselves. Entrypoint runs as the unprivileged
# ${COMPANY_NAME} user, so the bind-mounted etc directory must be writable by
# that user (same requirement as mediaserver itself writes its own conf).
MEDIASERVER_CONF="/opt/${COMPANY_NAME}/mediaserver/etc/mediaserver.conf"
if ! grep -q "^currentOsVariantOverride=" "${MEDIASERVER_CONF}" 2>/dev/null; then
    if echo "currentOsVariantOverride=docker" >>"${MEDIASERVER_CONF}"; then
        echo "Added currentOsVariantOverride=docker to ${MEDIASERVER_CONF}"
    else
        echo "Warning: failed to write ${MEDIASERVER_CONF} — check that the bind-mounted etc directory is writable by user ${COMPANY_NAME}" >&2
    fi
fi

# Launch the mediaserver using exec so it receives shutdown commands
echo "Launching mediaserver"
exec "/opt/${COMPANY_NAME}/mediaserver/bin/mediaserver" -e
