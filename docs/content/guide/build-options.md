---
title: Build options
order: 2
---

Every option is a CMake cache variable, set at configure time with `-D<OPTION>=ON|OFF`. The [README](https://github.com/mecaviv/ComposeSiren#build-instructions) has the details of each feature.

<p class="sd-staff-note"><span class="sd-staff" title="Depends on separately supplied private components; intended for mecaviv staff only.">mecaviv staff only</span> Depends on separately supplied private components; intended for mecaviv staff only. The default build does not require them.</p>

| Option | Default | What it does |
|---|---|---|
| `PROCESS_RESOURCES` | ON | Use the resource processing outputs instead of the original resources (needs the .NET SDK) |
| `MACOS_UNIVERSAL` | OFF | Build a universal (x86_64 and arm64) macOS binary |
| `COMPOSESIREN_MCP` | ON | In-process MCP server for parameters, MIDI, and standalone audio/MIDI devices (needs a Rust toolchain) |
| `COMPOSESIREN_RUST_DSP` | OFF | The Rust synthesis and its variants, chosen in the settings (see [DSP performance](dsp-performance.md)) |
| `COMPOSESIREN_RECORD` | OFF | Record the audio output to FLAC or WAV (dialog, and MCP tools with `COMPOSESIREN_MCP`) |
| `COMPOSESIREN_PARK_BRIDGE` | OFF | Compile the park UDP bridge and show the "Sirenes physiques" and "ST" controls on SirenOrchestra |
| `COMPOSESIREN_MECAVIV_BRIDGE` <span class="sd-staff" title="Depends on separately supplied private components; intended for mecaviv staff only.">mecaviv staff only</span> | OFF | An optional Rust backend for the park bridge, with separately supplied dependencies (needs `COMPOSESIREN_PARK_BRIDGE`) |
| `COMPOSESIREN_CLIC` <span class="sd-staff" title="Depends on separately supplied private components; intended for mecaviv staff only.">mecaviv staff only</span> | OFF | Click output: a Clic stereo bus on SirenOrchestra, MIDI channel 10, with separately supplied dependencies |
| `COMPOSESIREN_DSP_CONTROL_MIDI_IN` | OFF | Extra MIDI-in port on SirenOrchestra for DSP Control (reverb, pan, gain, master) |
| `COMPOSESIREN_SIREN_CONTROL_MIDI_IN` | OFF | Extra MIDI-in port on SirenOrchestra for Siren Control (notes, volume, vibrato) |
| `COMPOSESIREN_RESETALLCONTROLLERS` | OFF | Thread-safe controller reset, MIDI CC 120/123, and the MCP `reset_controllers` tool (experimental) |
| `COMPOSESIREN_SONG_TITLE` | OFF | Song title bar: show the playing song (MCP `set_song_title` / `clear_song_title`) |
| `COMPOSESIREN_SIREN_WAVES` | OFF | Animated waves in SirenOrchestra's title cells (OpenGL, software fallback) |
| `BUILD_TESTING` | OFF | CTest's standard switch: builds the tests, whatever else is on |

For example, SirenOrchestra with the recorder:

```sh
cmake -B cmake-build-debug -DCMAKE_BUILD_TYPE=Debug -DCOMPOSESIREN_RECORD=ON
cmake --build cmake-build-debug --target SirenOrchestra_Standalone
```

Characterization tests for an option are built with it and `-DBUILD_TESTING=ON`, then run with `ctest --test-dir <build>`, for example `-R dsp-control-midi-in`.
