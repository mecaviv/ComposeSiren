---
title: Premiers pas
order: 1
---

## Obtenir les plugins

Téléchargez l'installateur correspondant à votre système depuis la [page des releases](https://github.com/mecaviv/ComposeSiren/releases), puis lancez-le. Il installe les deux plugins, OneSiren et SirenOrchestra, dans les formats disponibles sur votre plateforme, ainsi que les fichiers de ressources partagés dont la simulation a besoin.

| Plateforme | Formats |
|---|---|
| macOS | binaire universel (x86_64/arm64) 64 bits : VST3, Audio Unit, application autonome |
| Windows | VST3 x64, application autonome |
| Linux | VST3, LV2, application autonome |

Les plugins sont actuellement testés sur [Reaper](https://www.reaper.fm/) et [Ableton Live](https://www.ableton.com/en/live/).

## Compiler depuis les sources

ComposeSiren se compile avec CMake, en plus du framework [JUCE](http://www.juce.com). Il vous faut :

- **CMake 3.22+** et un compilateur **C++20** ;
- le **SDK .NET** (8 ou plus récent, pour `dotnet fsi`) pour l'étape de traitement des ressources, `PROCESS_RESOURCES`, activée par défaut. Configurez avec `-DPROCESS_RESOURCES=OFF` pour compiler à partir des fichiers d'origine, sans cette étape ;
- **Ninja** est recommandé, mais les générateurs Xcode et Visual Studio fonctionnent aussi sur macOS et Windows ;
- **NSIS** pour l'installateur Windows.

Clonez avec le sous-module JUCE :

```sh
git clone --recursive https://github.com/mecaviv/ComposeSiren.git
# ou, dans un clone déjà existant
git submodule update --init
```

Le fichier modèle `Config.cmake` liste les variables consommées par le projet (chemin du SDK VST2, et identifiants pour la signature logicielle). Dérivez-en votre propre `MyConfig.cmake`, puis :

```sh
cmake -B <my_cmake_build_dir> -DCMAKE_BUILD_TYPE=<my_build_type> -C MyConfig.cmake
cmake --build <my_cmake_build_dir> --target <my_target>
```

Une application autonome de débogage, avec Ninja :

```sh
cmake -B cmake-build-debug -G Ninja -DCMAKE_BUILD_TYPE=Debug
cmake --build cmake-build-debug --target OneSiren_Standalone
```

Chaque plugin a une cible par format, par exemple `OneSiren_VST3`, `SirenOrchestra_VST3` ou `SirenOrchestra_Standalone`. Les [options de compilation](build-options.md) activent les fonctions optionnelles.

### Empaquetage

macOS, avec Xcode :

```sh
cmake -B cmake-build-release -DCMAKE_BUILD_TYPE=RELEASE -C MyConfig.cmake
cmake --build cmake-build-RELEASE --target dist
```

Windows, avec Visual Studio 2022 :

```sh
cmake -B cmake-build-release -G "Visual Studio 17 2022" -C MyConfig.cmake
cmake --build cmake-build-release --config Release --target dist
```

L'installateur (produit avec `productbuild` sur macOS et NSIS sur Windows) est créé dans `build/Packaging/ComposeSiren_Installer_artefacts`.

### Tests

`-DBUILD_TESTING=ON` (l'option standard de CTest) active les tests, quel que soit le reste de la configuration :

```sh
cmake -B cmake-build-debug -G Ninja -DCMAKE_BUILD_TYPE=Debug -DBUILD_TESTING=ON
cmake --build cmake-build-debug
ctest --test-dir cmake-build-debug
```

## Dépendances

Linux :

```sh
sudo apt-get install libx11-dev libxrandr-dev libxinerama-dev libxcursor-dev libfreetype-dev
```

Raspberry Pi :

```sh
sudo apt install cmake libxrandr-dev libxinerama-dev libxcursor-dev libfreetype6-dev libasound2-dev
```

Sur Raspberry Pi, le chemin des ressources est fixé à `/home/sirenateur/Documents/src/mecaviv/ComposeSiren/Resources/` : clonez donc le dépôt dans `/home/sirenateur/Documents/src/mecaviv/`.

## Astuces Git

- Clonez avec `--recursive` pour récupérer le sous-module JUCE, ou lancez `git submodule update --init` après le clone.
- Si un IDE modifie le sous-module `Dependencies/JUCE`, réinitialisez-le avec `git submodule deinit -f .` puis `git submodule update --init`.

## Ce site

Le site utilise [Nacara](https://mangelmaxime.github.io/Nacara/), dans `docs/`, et nécessite le SDK .NET 10. Depuis la racine du dépôt :

```sh
dotnet run --project docs -- watch
```
