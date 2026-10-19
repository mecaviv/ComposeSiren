---
title: Getting started
order: 1
---

## Getting the plugins

Download the latest installer for your OS from the [releases page](https://github.com/mecaviv/ComposeSiren/releases) and run it. It installs both plugins, OneSiren and SirenOrchestra, in the formats available on your platform, and the shared resource files the simulation needs.

| Platform | Formats |
|---|---|
| macOS | universal (x86_64/arm64) 64 bit VST3, Audio Unit, Standalone Application |
| Windows | x64 VST3, Standalone Application |
| Linux | VST3, LV2, Standalone Application |

The plugins are currently tested on [Reaper](https://www.reaper.fm/) and [Ableton Live](https://www.ableton.com/en/live/).

## Building from source

ComposeSiren is built with CMake, on top of the [JUCE](http://www.juce.com) framework. You need:

- **CMake 3.22+** and a **C++20** compiler;
- the **.NET SDK** (8 or later, for `dotnet fsi`) for the resource processing step, `PROCESS_RESOURCES`, which is on by default. Configure with `-DPROCESS_RESOURCES=OFF` to build from the original files without it;
- **Ninja** is recommended, but the Xcode and Visual Studio generators work on macOS and Windows;
- **NSIS** for the Windows installer.

Clone with the JUCE submodule:

```sh
git clone --recursive https://github.com/mecaviv/ComposeSiren.git
# or, in an existing clone
git submodule update --init
```

The template config file `Config.cmake` lists the variables the project consumes (VST2 SDK path, and the credentials for software signing). Derive your own `MyConfig.cmake` from it, then:

```sh
cmake -B <my_cmake_build_dir> -DCMAKE_BUILD_TYPE=<my_build_type> -C MyConfig.cmake
cmake --build <my_cmake_build_dir> --target <my_target>
```

A debug standalone, with Ninja:

```sh
cmake -B cmake-build-debug -G Ninja -DCMAKE_BUILD_TYPE=Debug
cmake --build cmake-build-debug --target OneSiren_Standalone
```

Each plugin has a target per format, such as `OneSiren_VST3`, `SirenOrchestra_VST3` or `SirenOrchestra_Standalone`. The [build options](build-options.md) turn the optional features on.

### Packaging

macOS, with Xcode:

```sh
cmake -B cmake-build-release -DCMAKE_BUILD_TYPE=RELEASE -C MyConfig.cmake
cmake --build cmake-build-RELEASE --target dist
```

Windows, with Visual Studio 2022:

```sh
cmake -B cmake-build-release -G "Visual Studio 17 2022" -C MyConfig.cmake
cmake --build cmake-build-release --config Release --target dist
```

The installer (built with `productbuild` on macOS and NSIS on Windows) is created in `build/Packaging/ComposeSiren_Installer_artefacts`.

### Tests

`-DBUILD_TESTING=ON` (CTest's standard switch) enables the tests, whatever else is on:

```sh
cmake -B cmake-build-debug -G Ninja -DCMAKE_BUILD_TYPE=Debug -DBUILD_TESTING=ON
cmake --build cmake-build-debug
ctest --test-dir cmake-build-debug
```

## Dependencies

Linux:

```sh
sudo apt-get install libx11-dev libxrandr-dev libxinerama-dev libxcursor-dev libfreetype-dev
```

Raspberry Pi:

```sh
sudo apt install cmake libxrandr-dev libxinerama-dev libxcursor-dev libfreetype6-dev libasound2-dev
```

On the Raspberry Pi the resource path is hardcoded to `/home/sirenateur/Documents/src/mecaviv/ComposeSiren/Resources/`, so check the repository out in `/home/sirenateur/Documents/src/mecaviv/`.

## Git tips

- Clone with `--recursive` to fetch the JUCE submodule, or run `git submodule update --init` after cloning.
- If an IDE alters the `Dependencies/JUCE` submodule, reset it with `git submodule deinit -f .` then `git submodule update --init`.

## This site

The site is [Nacara](https://mangelmaxime.github.io/Nacara/), in `docs/`, and needs the .NET 10 SDK. From the repository root:

```sh
dotnet run --project docs -- watch
```
