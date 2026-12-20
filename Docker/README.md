# NxWitness

Docker images for Network Optix Nx Witness and OEM-branded VMS products.

## Images

Each product is published in two variants. One is built on Ubuntu. The other is built on [LinuxServer][lsio-link] and has the `-lsio` suffix.

- Nx Witness: [ptr727/nxwitness][nxwitness-docker-hub-link] and [ptr727/nxwitness-lsio][nxwitness-lsio-docker-hub-link]
- Nx Meta, the developer and early access version of Nx Witness: [ptr727/nxmeta][nxmeta-docker-hub-link] and [ptr727/nxmeta-lsio][nxmeta-lsio-docker-hub-link]
- Nx Go, the version of Nx Witness for the transportation sector: [ptr727/nxgo][nxgo-docker-hub-link] and [ptr727/nxgo-lsio][nxgo-lsio-docker-hub-link]
- DW Spectrum, the US licensed Digital Watchdog version of Nx Witness: [ptr727/dwspectrum][dwspectrum-docker-hub-link] and [ptr727/dwspectrum-lsio][dwspectrum-lsio-docker-hub-link]
- Wisenet WAVE, the US licensed Hanwha Vision version of Nx Witness: [ptr727/wisenetwave][wisenetwave-docker-hub-link] and [ptr727/wisenetwave-lsio][wisenetwave-lsio-docker-hub-link]

The `ptr727/nx-base` and `ptr727/nx-base-lsio` repositories hold internal build images, tagged `ubuntu-noble`. They show this same page, and they are not meant for deployment. The tags and platforms below apply to the product images.

## Tags

- `latest`: The newest release build, including one Network Optix has not yet published for general delivery.
- `stable`: The newest release build Network Optix has published for general delivery.
- `rc`: The latest RC version, built only when Network Optix publishes one.
- `beta`: The latest Beta version, built only when Network Optix publishes one.
- `[version]`: A specific version, such as `6.1.2.42921`. RC and Beta versions get a version tag too.
- `develop`, `develop-stable`, `develop-rc`, `develop-beta`, and `develop-[version]`: The same tags, built from the `develop` branch.

Where a label has no build of its own, `latest` falls back to `stable`, then `rc`, then `beta`, and `stable` falls back to `latest`. So with no release build, both can point to an RC or a Beta.

## Platforms

- Tags without the `develop` prefix support `linux/amd64` and `linux/arm64`.
- Tags with the `develop` prefix support `linux/amd64` only.

## Project

See the [NxWitness][github-link] project on GitHub for usage, installation, configuration, and support. Versioned releases are on [GitHub Releases][releases-link].

## License

Licensed under the [MIT License][license-link]\
![GitHub License][license-shield]

<!-- Shields -->

[license-shield]: https://img.shields.io/github/license/ptr727/NxWitness

<!-- Distribution -->

[dwspectrum-docker-hub-link]: https://hub.docker.com/r/ptr727/dwspectrum
[dwspectrum-lsio-docker-hub-link]: https://hub.docker.com/r/ptr727/dwspectrum-lsio
[github-link]: https://github.com/ptr727/NxWitness/
[nxgo-docker-hub-link]: https://hub.docker.com/r/ptr727/nxgo
[nxgo-lsio-docker-hub-link]: https://hub.docker.com/r/ptr727/nxgo-lsio
[nxmeta-docker-hub-link]: https://hub.docker.com/r/ptr727/nxmeta
[nxmeta-lsio-docker-hub-link]: https://hub.docker.com/r/ptr727/nxmeta-lsio
[nxwitness-docker-hub-link]: https://hub.docker.com/r/ptr727/nxwitness
[nxwitness-lsio-docker-hub-link]: https://hub.docker.com/r/ptr727/nxwitness-lsio
[releases-link]: https://github.com/ptr727/NxWitness/releases
[wisenetwave-docker-hub-link]: https://hub.docker.com/r/ptr727/wisenetwave
[wisenetwave-lsio-docker-hub-link]: https://hub.docker.com/r/ptr727/wisenetwave-lsio

<!-- External -->

[license-link]: https://github.com/ptr727/NxWitness/blob/main/LICENSE
[lsio-link]: https://www.linuxserver.io/
