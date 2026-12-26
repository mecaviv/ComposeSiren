---
title: Options de compilation
order: 2
---

Chaque option est une variable de cache CMake, définie à la configuration avec `-D<OPTION>=ON|OFF`. Le [README](https://github.com/mecaviv/ComposeSiren#build-instructions) détaille chaque fonction.

<p class="sd-staff-note"><span class="sd-staff" title="Dépend de composants privés fournis séparément ; réservé au personnel mecaviv.">réservé au personnel mecaviv</span> Dépend de composants privés fournis séparément ; réservé au personnel mecaviv. La compilation par défaut n'en a pas besoin.</p>

| Option | Défaut | Rôle |
|---|---|---|
| `PROCESS_RESOURCES` | ON | Utiliser les sorties du traitement des ressources plutôt que les ressources d'origine (nécessite le SDK .NET) |
| `MACOS_UNIVERSAL` | OFF | Compiler un binaire macOS universel (x86_64 et arm64) |
| `COMPOSESIREN_MCP` | ON | Serveur MCP intégré pour les paramètres, le MIDI et les périphériques audio/MIDI de l'application autonome (nécessite une toolchain Rust) |
| `COMPOSESIREN_RUST_DSP` | OFF | La synthèse Rust et ses variantes, choisies dans les réglages (voir [performances DSP](dsp-performance.md)) |
| `COMPOSESIREN_RECORD` | OFF | Enregistrer la sortie audio en FLAC ou WAV (dialogue, et outils MCP avec `COMPOSESIREN_MCP`) |
| `COMPOSESIREN_PARK_BRIDGE` | OFF | Compiler le pont UDP du parc et afficher les contrôles « Sirenes physiques » et « ST » sur SirenOrchestra |
| `COMPOSESIREN_MECAVIV_BRIDGE` <span class="sd-staff" title="Dépend de composants privés fournis séparément ; réservé au personnel mecaviv.">réservé au personnel mecaviv</span> | OFF | Un backend Rust optionnel pour le pont du parc, avec des dépendances fournies séparément (nécessite `COMPOSESIREN_PARK_BRIDGE`) |
| `COMPOSESIREN_CLIC` <span class="sd-staff" title="Dépend de composants privés fournis séparément ; réservé au personnel mecaviv.">réservé au personnel mecaviv</span> | OFF | Sortie clic : un bus stéréo Clic sur SirenOrchestra, canal MIDI 10, avec des dépendances fournies séparément |
| `COMPOSESIREN_DSP_CONTROL_MIDI_IN` | OFF | Port MIDI-in supplémentaire sur SirenOrchestra pour DSP Control (réverbération, panoramique, gain, master) |
| `COMPOSESIREN_SIREN_CONTROL_MIDI_IN` | OFF | Port MIDI-in supplémentaire sur SirenOrchestra pour Siren Control (notes, volume, vibrato) |
| `COMPOSESIREN_RESETALLCONTROLLERS` | OFF | Réinitialisation thread-safe des contrôleurs, MIDI CC 120/123, et outil MCP `reset_controllers` (expérimental) |
| `COMPOSESIREN_SONG_TITLE` | OFF | Barre de titre : afficher le morceau en cours (MCP `set_song_title` / `clear_song_title`) |
| `COMPOSESIREN_SIREN_WAVES` | OFF | Vagues animées dans les cellules de titre de SirenOrchestra (OpenGL, repli logiciel) |
| `BUILD_TESTING` | OFF | Option standard de CTest : compile les tests, quel que soit le reste de la configuration |

Par exemple, SirenOrchestra avec l'enregistreur :

```sh
cmake -B cmake-build-debug -DCMAKE_BUILD_TYPE=Debug -DCOMPOSESIREN_RECORD=ON
cmake --build cmake-build-debug --target SirenOrchestra_Standalone
```

Les tests de caractérisation d'une option se compilent avec cette option et `-DBUILD_TESTING=ON`, puis se lancent avec `ctest --test-dir <build>`, par exemple `-R dsp-control-midi-in`.
