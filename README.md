# Virtual Volumes FUSE adapter plugin tests

## General information

This repository contains [VV FUSE adapter plugin](https://github.com/Inglobor/virtual-volumes-FUSE) tests that require Virtual Volume runtime or components from the base repository with different licensing than _VV FUSE adapter plugin_ itself. Tests require FUSE or compatible OS-level component available in the system. Linux (FUSE) and MacOS (MacFUSE) platforms are supported.

## Usage

- Download adapter plugin from its repository's _Releases_ 
- Unpack the plugin archive to a folder where application hosting Virtual Volumes runtime expects plugins (e.g. `/Server/Plugins/Adapters`)
- Run tests from MSVS or other feasible entry point