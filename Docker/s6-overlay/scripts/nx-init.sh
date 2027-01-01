#!/bin/bash

set -Eeuo pipefail

function OnSignal {
    echo "$0: interrupted by SIG$1" >&2
    trap - "$1"
    kill -s "$1" "$$" || :
    exit "$2"
}

trap "trap '' INT TERM; OnSignal INT 130" INT
trap "trap '' INT TERM; OnSignal TERM 143" TERM

# A failed init script stops the mediaserver from starting, even where it can use the mount as it is
# Only warn here, since some SMB, NFS, and Windows-backed mounts refuse ownership changes
function ChangeOwner {
    chown --verbose "${COMPANY_NAME}:${COMPANY_NAME}" "$@" ||
        echo "Warning: failed to change ownership with arguments: $*, continuing" >&2
}
