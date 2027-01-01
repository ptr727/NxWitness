# NxWitness

Docker images for Network Optix Nx Witness and OEM-branded VMS products.

## Release History

- Version 2.15:
  - Fixed the LSIO images ignoring `.ini` files in `/config/ini`. Any `.ini` file already in that directory takes effect after updating.
  - Raised the mediaserver's open-file limit from Docker's usual default of 1024 to the 32000 it asks for. A lower hard limit on the container still caps it.
  - Fixed the USB camera plugin failing to load because the `libasound2t64` package was missing.
  - Added the `libgomp1` package that the bundled AI plugin needs to use AI runtimes.
  - Added a 120 second stop timeout to the Compose files and examples. Recreate an existing container with it to give the mediaserver time to stop cleanly.
  - Build, CI, and repository tooling changes.
- Version 2.14:
  - Fixed an LSIO permissions race where the startup `chown` could run before the `PUID`/`PGID` remap, leaving `/config` and `/media` owned by the wrong user and breaking media writes.
- Version 2.13:
  - Fixed a regression bug that surfaced when Nx released an older version under the same tag, triggering the version-forward-release-only logic.
- Version 2.12:
  - Reworked the CI pipeline: pull requests run a fast representative amd64 smoke build (NxMeta and NxMeta-LSIO) instead of the full matrix, publishing moved to a weekly schedule (and manual trigger) that builds both the `main` and `develop` branches in one run, and merges no longer republish images. This speeds up PR feedback, reduces GH Actions usage, and stops no-op image updates for consumers.
- Version 2.11:
  - Add `currentOsVariantOverride=docker` to `mediaserver.conf` following the pattern used in the current Nx [Dockerfile][nxvmsdockerfile-link], and documented in this [support][nxpackage-link] article.
- Version 2.10:
  - Split the docker images into a base image and product images, improves build times and reduces GH actions cache utilization.
- Version 2.9:
  - Refactoring to match layout and style used in other projects.
  - Updated to .NET 10, adding support for Nullable, and AOT.
  - Restructured CLI handling logic.
  - Update GHA cache usage to prevent the GH actions cache from running out of space.
- Version 2.8:
  - Add default `analytics` volume, along with `media` and `backup` volumes, media server complains when sharing analytics storage.
- Version 2.7:
  - Modified version update checking actions to create a PR vs. committing changes directly.
- Version 2.6:
  - Updated to Ubuntu Noble 24.04 LTS base images in [support][nxossupport-link] of v6 products.
  - Update `CreateMatrix` tool to use .NET 9 and stricter `dotnet format` using `.editorconfig`.
- Version 2.5:
  - Added [NxGo][nxgo-link] builds, a version of Nx Witness targeted at the transportation sector, [PR][nxgopr-link] by @kinnairdclan, thank you.
- Version 2.4:
  - Added [Hanwha Vision][hanwhavision-link] [Wisenet WAVE VMS][hanwhawave-link] builds, another US OEM whitelabel version Nx Witness.
  - Using the `CreateMatrix` utility instead of M4 to create Docker and Compose files for all product variants.
- Version 2.3:
  - Added unit test project to verify the release and upgrade control logic.
  - Switched from `Newtonsoft.Json` to .NET native `Text.Json`.
  - Modified builds to account for v6 Beta installers requiring the `file` package but not listing it in DEB `Depends`, see [#142][filedepends-link].
- Version 2.2:
  - Simplified `Dockerfile` creation by using shell scripts instead of a `Makefile`.
- Version 2.1:
  - Added ARM64 images per user [request][arm64request-link].
    - Note that testing was limited to verifying that the containers run on a Raspberry Pi 5.
  - Updated build scripts to use `docker compose` (vs. `docker-compose`) and `docker buildx` (vs. `docker build`) per current Docker/Moby v25+ [release][dockerinstall-link].
  - Updated `CreateMatrix` tooling to use the newest version for the `latest` tag when multiple versions are available.
- Version 2.0:
  - Added a build release [version][version-link], this version is independent of Nx release versions, and only identifies the version of the build environment, and is used in the image label.
  - Nx released v5.1 across all product brands, v5.1 [supports][nxossupport-link] Ubuntu Jammy 22.04 LTS, and all base images have been updated to Jammy.
  - Due to the Jammy dependency versions older than v5.1 are no longer being built.
  - Build scripts removed support for old v4 variants.
  - Added a link from `/root/.config/nx_ini` to `/config/ini` for additional INI configuration files.

[arm64request-link]: https://github.com/ptr727/NxWitness/issues/131
[dockerinstall-link]: https://docs.docker.com/engine/install/
[filedepends-link]: https://github.com/ptr727/NxWitness/issues/142
[hanwhavision-link]: https://hanwhavisionamerica.com/
[hanwhawave-link]: https://wavevms.com/
[nxgo-link]: https://www.networkoptix.com/nx-go
[nxgopr-link]: https://github.com/ptr727/NxWitness/pull/172
[nxossupport-link]: https://support.networkoptix.com/hc/en-us/articles/205313168-Nx-Witness-Operating-System-Support
[nxpackage-link]: https://support.networkoptix.com/hc/en-us/articles/32917149024535-Creating-Update-Packages-for-Custom-Linux-and-or-ARM-Servers
[nxvmsdockerfile-link]: https://github.com/networkoptix/nxvms-docker/blob/master/Dockerfile
[version-link]: ./version.json
