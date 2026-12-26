---
title: "Performances DSP : les voix Rust face à la voix C++"
order: 3
---

Mesures du 2026-10-12 sur une seule machine (le trio rapide le même soir) : Mac mini 2018, Intel Core i5-8500B 3,0 GHz, macOS 15.7.9,
rustc 1.98.1, compilations Release. Le C++ correspond aux sources de voix du plugin, compilées par
`Source/siren-dsp-oracle` avec l'optimisation Release du plugin (`SIREN_ORACLE_OPT=3`) ; les
voix Rust sont `Source/siren-dsp` avec chaque variante nommée (`variants.rs`).

Reproduction depuis `Source/siren-dsp` :

```text
SIREN_ORACLE_OPT=3 cargo run --release --example perf                   # the tables below
cargo run --release --example perf -- rss <cpp|raw|compact> [dir]       # load time and memory
```

Une voix à la fois joue une note tenue avec vibrato, rendue par blocs de la taille de l'hôte après 0,5 s
de préchauffage. Chaque chiffre est la médiane de 7 passes de 2 s d'audio : nanosecondes par échantillon, et entre
crochets le facteur temps réel (combien de telles voix un cœur pourrait jouer).

## Résumé

- La compilation par défaut (`COMPOSESIREN_RUST_DSP` OFF) n'a pas de régression : ses sources de voix et de
  réglages se prétraitent vers le même code qu'avant le travail Rust (`763107c`), à part un
  contrôle de constante dans `Settings::isAvailable`, qui n'est pas sur le chemin audio.
- `rust-exact`, qui joue les mêmes échantillons que le C++ bit à bit, coûte maintenant environ 0,9× le
  C++ (S3 à 48 kHz : 198 contre 220 ns par échantillon ; 1211 contre 1454 à 200 partiels). Il coûtait
  auparavant environ 1,6× (352 ns par échantillon). Le gain vient de la lecture de la trame de chaque note une fois par échantillon
  au lieu d'une fois par partiel, l'arithmétique restant inchangée, donc les tests de parité passent encore.
  `rust-time` et `frames` coûtent autant que `rust-exact`.
- Les variantes trio coûtent environ 5× le C++ (S3 : 1041 ns par échantillon, 20 voix par cœur à 30
  partiels ; 1720 avant que les lectures de trame soient hissées). Elles jouent jusqu'à quatre banques de
  partiels, chacune avec son propre `sin` libm par partiel et par échantillon.
- Les variantes trio rapides (`trio-fast`, `trio-linear-fast`, `trio-nearest-fast` : `trio.fast`)
  coûtent environ 2,2× le C++, soit 2,2 à 2,9× plus vite que le trio qu'elles accélèrent (S3 : 474 contre
  1041 ns par échantillon à 30 partiels, 2544 contre 7360 à 200 ; 44 voix par cœur). Leurs
  sinus viennent de `fastsin.rs`, un polynôme sans branchement que le compilateur vectorise (SSE2/AVX sur
  x86_64, NEON sur aarch64 ; Rust ordinaire, sans intrinsèques, donc le même code sert de repli
  scalaire), et une phase verrouillée n'est formée que sur les échantillons calculés. Pas bit à bit :
  `tests/fast.rs` vérifie le sinus à 1e-9 près de celui de libm (mesuré 6,6e-10) et chaque
  sirène à 1e-6 près du pic du trio qu'elle accélère (mesuré 1,1e-7, l'arrondi de la sortie f32).
  Les noyaux de phaseur du labo (`kernels.rs`, phaseurs f32 ré-ancrés par trame) se
  ré-ancreraient par trame et ne peuvent pas suivre le glissement de la voix, qui change la hauteur à chaque
  échantillon ; les variantes f32 ci-dessous en reprennent plutôt l'idée.
- Les variantes trio à phaseur f32 (`trio-f32`, `trio-linear-f32`, `trio-nearest-f32` :
  `trio.fast` et `trio.f32`) coûtent environ 1,6× le C++ à 30 partiels et 1,3× à 200 (S3 : 328
  contre 446 pour le trio rapide et 1056 pour le trio ; 1780 contre 2257 et 7453 à 200), 64
  voix par cœur à 30 partiels. Avec le verrouillage de phase, le partiel de chaque banque sonne l'harmonique h sur
  h·Φ, donc un cos/sin polynomial f32 de Φ par échantillon calculé (l'`anchor` des noyaux) et
  des produits complexes, huit harmoniques à la fois, donnent chaque sin(h·Φ) ; avec les données fixes, l'emplacement
  i est l'harmonique i + 1 et les sinus se lisent comme une seule tranche. Rust ordinaire, vectorisé par le
  compilateur ; rien n'est alloué sur le thread audio (la table fait 512 flottants dans la voix).
  Écart par rapport au trio (`tests/fast.rs`, 7 sirènes à 44,1 et 48 kHz, 4 s chacune) : au plus
  6,1e-6 du pic, un SNR d'au moins 116,3 dB ; les bornes du test sont 3e-5 et 100 dB. Les
  sinus harmoniques seuls restent à 2,2e-4 près de ceux de libm jusqu'à h = 511 (borne 5e-4) ; les
  harmoniques graves, qui portent l'énergie, sont bien plus proches.
- La taille de bloc, de 64 à 512 échantillons, ne change rien ; le temps par échantillon ne dépend pas de la
  fréquence d'échantillonnage, donc le facteur temps réel est divisé par deux à 96 kHz.
- Chargement : le chargeur C++ prend 7,0 s et 854 Mio pour les données de toutes les sirènes. Le chargeur Rust brut
  prend 0,5 s et 300 Mio, et les fichiers compacts `.sirendata` prennent 0,18 s et 94 Mio.

## Temps de chargement et mémoire

Charger une fois les données de toutes les sirènes et mesurer la croissance de la mémoire résidente (médiane de 3 passes).

| chargeur | données | temps | mémoire |
|---|---|---:|---:|
| C++ (`cpp`) | `Resources/` brut | 7,0 s | 854 Mio |
| Rust `siren-data` | `Resources/` brut | 0,50 s | 301 Mio |
| Rust `siren-data` | `.sirendata` compact (57 Mo sur disque) | 0,18 s | 94 Mio |

## Temps par échantillon

### Chaque sirène (48 kHz, 30 partiels, blocs de 256 échantillons)

ns par échantillon (facteur temps réel : voix qu'un cœur pourrait jouer), médiane de 7 passes de 2 s.

| cas | cpp | rust-exact | rust-time | frames | trio | trio-linear | trio-nearest | trio-fast | trio-linear-fast | trio-nearest-fast | trio-f32 | trio-linear-f32 | trio-nearest-f32 |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| S1 | 137 (152x) | 124 (168x) | 123 (170x) | 128 (163x) | 990 (21x) | 990 (21x) | 992 (21x) | 431 (48x) | 430 (48x) | 431 (48x) | 341 (61x) | 343 (61x) | 342 (61x) |
| S2 | 137 (152x) | 124 (168x) | 124 (169x) | 127 (164x) | 991 (21x) | 987 (21x) | 991 (21x) | 430 (48x) | 429 (49x) | 431 (48x) | 342 (61x) | 343 (61x) | 343 (61x) |
| S3 | 209 (100x) | 197 (106x) | 198 (105x) | 203 (103x) | 1056 (20x) | 1052 (20x) | 1056 (20x) | 446 (47x) | 446 (47x) | 447 (47x) | 328 (64x) | 322 (65x) | 328 (64x) |
| S4 | 228 (91x) | 218 (95x) | 218 (96x) | 223 (94x) | 1087 (19x) | 1083 (19x) | 1086 (19x) | 446 (47x) | 446 (47x) | 448 (46x) | 358 (58x) | 358 (58x) | 358 (58x) |
| S5 | 286 (73x) | 281 (74x) | 280 (74x) | 286 (73x) | 1176 (18x) | 1171 (18x) | 1177 (18x) | 455 (46x) | 453 (46x) | 452 (46x) | 360 (58x) | 358 (58x) | 358 (58x) |
| S6 | 287 (73x) | 277 (75x) | 280 (74x) | 286 (73x) | 1178 (18x) | 1169 (18x) | 1176 (18x) | 455 (46x) | 454 (46x) | 454 (46x) | 360 (58x) | 359 (58x) | 357 (58x) |
| S7 | 253 (82x) | 244 (86x) | 246 (85x) | 252 (83x) | 1288 (16x) | 1278 (16x) | 1288 (16x) | 449 (46x) | 449 (46x) | 448 (46x) | 404 (52x) | 404 (52x) | 403 (52x) |

### Fréquences d'échantillonnage (S3, 30 partiels, blocs de 256 échantillons)

ns par échantillon (facteur temps réel : voix qu'un cœur pourrait jouer), médiane de 7 passes de 2 s.

| cas | cpp | rust-exact | rust-time | frames | trio | trio-linear | trio-nearest | trio-fast | trio-linear-fast | trio-nearest-fast | trio-f32 | trio-linear-f32 | trio-nearest-f32 |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| 44,1 kHz | 210 (108x) | 199 (114x) | 198 (115x) | 203 (111x) | 1052 (22x) | 1051 (22x) | 1052 (22x) | 444 (51x) | 442 (51x) | 444 (51x) | 324 (70x) | 318 (71x) | 322 (70x) |
| 48 kHz | 209 (100x) | 199 (105x) | 199 (105x) | 204 (102x) | 1056 (20x) | 1051 (20x) | 1055 (20x) | 446 (47x) | 445 (47x) | 446 (47x) | 329 (63x) | 324 (64x) | 329 (63x) |
| 96 kHz | 205 (51x) | 193 (54x) | 190 (55x) | 194 (54x) | 1044 (10x) | 1041 (10x) | 1046 (10x) | 445 (23x) | 443 (24x) | 445 (23x) | 327 (32x) | 322 (32x) | 328 (32x) |

### Qualité (S3, 48 kHz, blocs de 256 échantillons)

ns par échantillon (facteur temps réel : voix qu'un cœur pourrait jouer), médiane de 7 passes de 2 s.

| cas | cpp | rust-exact | rust-time | frames | trio | trio-linear | trio-nearest | trio-fast | trio-linear-fast | trio-nearest-fast | trio-f32 | trio-linear-f32 | trio-nearest-f32 |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| 30 partiels | 210 (99x) | 198 (105x) | 198 (105x) | 203 (102x) | 1056 (20x) | 1051 (20x) | 1055 (20x) | 446 (47x) | 445 (47x) | 447 (47x) | 329 (63x) | 324 (64x) | 329 (63x) |
| 120 partiels | 877 (24x) | 803 (26x) | 799 (26x) | 812 (26x) | 4163 (5x) | 4149 (5x) | 4165 (5x) | 1402 (15x) | 1402 (15x) | 1404 (15x) | 1133 (18x) | 1133 (18x) | 1134 (18x) |
| 200 partiels | 1367 (15x) | 1224 (17x) | 1237 (17x) | 1294 (16x) | 7453 (3x) | 7415 (3x) | 7445 (3x) | 2257 (9x) | 2258 (9x) | 2260 (9x) | 1780 (12x) | 1778 (12x) | 1777 (12x) |

### Taille de bloc (S3, 48 kHz, 30 partiels)

ns par échantillon (facteur temps réel : voix qu'un cœur pourrait jouer), médiane de 7 passes de 2 s.

| cas | cpp | rust-exact | rust-time | frames | trio | trio-linear | trio-nearest | trio-fast | trio-linear-fast | trio-nearest-fast | trio-f32 | trio-linear-f32 | trio-nearest-f32 |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| 64 échantillons | 209 (100x) | 196 (106x) | 198 (105x) | 204 (102x) | 1055 (20x) | 1052 (20x) | 1055 (20x) | 445 (47x) | 446 (47x) | 447 (47x) | 329 (63x) | 325 (64x) | 330 (63x) |
| 128 échantillons | 209 (100x) | 197 (106x) | 199 (105x) | 204 (102x) | 1056 (20x) | 1051 (20x) | 1056 (20x) | 445 (47x) | 444 (47x) | 446 (47x) | 328 (64x) | 325 (64x) | 331 (63x) |
| 256 échantillons | 209 (100x) | 197 (106x) | 197 (106x) | 203 (102x) | 1056 (20x) | 1052 (20x) | 1056 (20x) | 447 (47x) | 446 (47x) | 447 (47x) | 330 (63x) | 324 (64x) | 329 (63x) |
| 512 échantillons | 208 (100x) | 198 (105x) | 197 (106x) | 204 (102x) | 1056 (20x) | 1051 (20x) | 1057 (20x) | 445 (47x) | 445 (47x) | 445 (47x) | 327 (64x) | 323 (64x) | 329 (63x) |

## MacBook Air M4 (aarch64)

Les mêmes tableaux sur un MacBook Air, Apple M4, macOS 15.3, rustc 1.94.1, Release, depuis un clone
frais à 3b4b308. Les tests de la crate (`tests/fast.rs` compris, avec les mêmes écarts mesurés),
les compilations C++ Release avec `COMPOSESIREN_RUST_DSP` OFF et ON et leurs ctests
(`rust-dsp-parity` compris) passent aussi là. Tout est 2,3 à 3,4× plus rapide que sur le
Mac mini ; le trio rapide coûte 1,6× le C++ là-bas, et le trio f32 environ le coût du C++ à
30 partiels (95 contre 89 ns par échantillon) et moins que lui à 200 (621 contre 654).

#### Chaque sirène (48 kHz, 30 partiels, blocs de 256 échantillons)

ns par échantillon (facteur temps réel : voix qu'un cœur pourrait jouer), médiane de 7 passes de 2 s.

| cas | cpp | rust-exact | rust-time | frames | trio | trio-linear | trio-nearest | trio-fast | trio-linear-fast | trio-nearest-fast | trio-f32 | trio-linear-f32 | trio-nearest-f32 |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| S1 | 56 (374x) | 48 (437x) | 47 (439x) | 47 (439x) | 263 (79x) | 261 (80x) | 263 (79x) | 138 (151x) | 138 (151x) | 138 (151x) | 96 (217x) | 96 (216x) | 93 (225x) |
| S2 | 56 (373x) | 48 (438x) | 48 (436x) | 47 (441x) | 263 (79x) | 263 (79x) | 263 (79x) | 138 (151x) | 138 (151x) | 138 (151x) | 92 (227x) | 91 (228x) | 92 (228x) |
| S3 | 89 (235x) | 78 (267x) | 78 (266x) | 76 (274x) | 305 (68x) | 300 (69x) | 306 (68x) | 139 (150x) | 139 (149x) | 139 (150x) | 95 (220x) | 94 (221x) | 94 (221x) |
| S4 | 101 (207x) | 89 (234x) | 91 (230x) | 84 (247x) | 338 (62x) | 332 (63x) | 336 (62x) | 139 (150x) | 139 (150x) | 141 (148x) | 98 (212x) | 99 (211x) | 98 (212x) |
| S5 | 126 (165x) | 112 (186x) | 113 (184x) | 104 (200x) | 373 (56x) | 371 (56x) | 369 (57x) | 141 (148x) | 141 (148x) | 142 (147x) | 101 (207x) | 101 (206x) | 101 (206x) |
| S6 | 126 (165x) | 112 (187x) | 112 (185x) | 103 (201x) | 388 (54x) | 386 (54x) | 388 (54x) | 140 (149x) | 141 (148x) | 140 (149x) | 101 (206x) | 110 (190x) | 110 (190x) |
| S7 | 122 (170x) | 106 (197x) | 106 (197x) | 105 (198x) | 466 (45x) | 462 (45x) | 467 (45x) | 140 (148x) | 140 (148x) | 140 (148x) | 116 (180x) | 115 (181x) | 115 (180x) |

#### Fréquences d'échantillonnage (S3, 30 partiels, blocs de 256 échantillons)

ns par échantillon (facteur temps réel : voix qu'un cœur pourrait jouer), médiane de 7 passes de 2 s.

| cas | cpp | rust-exact | rust-time | frames | trio | trio-linear | trio-nearest | trio-fast | trio-linear-fast | trio-nearest-fast | trio-f32 | trio-linear-f32 | trio-nearest-f32 |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| 44,1 kHz | 89 (253x) | 78 (290x) | 78 (291x) | 76 (297x) | 316 (72x) | 313 (72x) | 319 (71x) | 139 (163x) | 140 (163x) | 139 (163x) | 99 (228x) | 97 (234x) | 96 (236x) |
| 48 kHz | 89 (235x) | 78 (267x) | 78 (266x) | 76 (274x) | 318 (66x) | 310 (67x) | 308 (68x) | 140 (149x) | 139 (150x) | 139 (150x) | 95 (220x) | 94 (221x) | 95 (219x) |
| 96 kHz | 86 (121x) | 76 (137x) | 74 (140x) | 73 (142x) | 305 (34x) | 303 (34x) | 306 (34x) | 139 (75x) | 140 (75x) | 140 (75x) | 94 (111x) | 94 (111x) | 95 (110x) |

#### Qualité (S3, 48 kHz, blocs de 256 échantillons)

ns par échantillon (facteur temps réel : voix qu'un cœur pourrait jouer), médiane de 7 passes de 2 s.

| cas | cpp | rust-exact | rust-time | frames | trio | trio-linear | trio-nearest | trio-fast | trio-linear-fast | trio-nearest-fast | trio-f32 | trio-linear-f32 | trio-nearest-f32 |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| 30 partiels | 89 (234x) | 78 (267x) | 79 (265x) | 76 (273x) | 315 (66x) | 301 (69x) | 306 (68x) | 140 (149x) | 140 (149x) | 140 (148x) | 95 (219x) | 95 (220x) | 95 (219x) |
| 120 partiels | 420 (50x) | 359 (58x) | 359 (58x) | 357 (58x) | 1366 (15x) | 1350 (15x) | 1360 (15x) | 474 (44x) | 473 (44x) | 476 (44x) | 370 (56x) | 369 (56x) | 370 (56x) |
| 200 partiels | 654 (32x) | 549 (38x) | 553 (38x) | 590 (35x) | 2491 (8x) | 2471 (8x) | 2504 (8x) | 760 (27x) | 760 (27x) | 759 (27x) | 621 (34x) | 627 (33x) | 625 (33x) |

#### Taille de bloc (S3, 48 kHz, 30 partiels)

ns par échantillon (facteur temps réel : voix qu'un cœur pourrait jouer), médiane de 7 passes de 2 s.

| cas | cpp | rust-exact | rust-time | frames | trio | trio-linear | trio-nearest | trio-fast | trio-linear-fast | trio-nearest-fast | trio-f32 | trio-linear-f32 | trio-nearest-f32 |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| 64 échantillons | 89 (234x) | 79 (263x) | 79 (264x) | 77 (271x) | 306 (68x) | 302 (69x) | 306 (68x) | 139 (150x) | 139 (149x) | 139 (150x) | 95 (220x) | 94 (221x) | 95 (219x) |
| 128 échantillons | 90 (232x) | 79 (265x) | 79 (265x) | 77 (272x) | 309 (67x) | 302 (69x) | 306 (68x) | 139 (150x) | 139 (150x) | 139 (150x) | 96 (218x) | 95 (219x) | 95 (220x) |
| 256 échantillons | 89 (234x) | 79 (265x) | 79 (263x) | 76 (274x) | 313 (67x) | 311 (67x) | 316 (66x) | 140 (149x) | 140 (149x) | 140 (149x) | 95 (220x) | 95 (220x) | 95 (218x) |
| 512 échantillons | 89 (234x) | 78 (266x) | 79 (264x) | 76 (272x) | 309 (68x) | 300 (69x) | 310 (67x) | 140 (149x) | 140 (149x) | 139 (150x) | 95 (220x) | 94 (221x) | 94 (222x) |

## Avant le trio rapide (764d194)

### Chaque sirène (48 kHz, 30 partiels, blocs de 256 échantillons)

ns par échantillon (facteur temps réel : voix qu'un cœur pourrait jouer), médiane de 7 passes de 2 s.

| cas | cpp | rust-exact | rust-time | frames | trio | trio-linear | trio-nearest |
|---|---:|---:|---:|---:|---:|---:|---:|
| S1 | 142 (147x) | 128 (163x) | 127 (164x) | 130 (161x) | 1041 (20x) | 1035 (20x) | 1166 (18x) |
| S2 | 149 (139x) | 131 (159x) | 127 (164x) | 132 (158x) | 1098 (19x) | 1083 (19x) | 1080 (19x) |
| S3 | 221 (94x) | 198 (105x) | 200 (104x) | 208 (100x) | 1139 (18x) | 1125 (19x) | 1125 (19x) |
| S4 | 244 (85x) | 223 (93x) | 214 (98x) | 217 (96x) | 1131 (18x) | 1153 (18x) | 1248 (17x) |
| S5 | 306 (68x) | 272 (77x) | 273 (76x) | 279 (75x) | 1255 (17x) | 1256 (17x) | 1212 (17x) |
| S6 | 304 (69x) | 271 (77x) | 271 (77x) | 278 (75x) | 1203 (17x) | 1197 (17x) | 1203 (17x) |
| S7 | 270 (77x) | 241 (87x) | 240 (87x) | 245 (85x) | 1314 (16x) | 1306 (16x) | 1325 (16x) |

### Fréquences d'échantillonnage (S3, 30 partiels, blocs de 256 échantillons)

ns par échantillon (facteur temps réel : voix qu'un cœur pourrait jouer), médiane de 7 passes de 2 s.

| cas | cpp | rust-exact | rust-time | frames | trio | trio-linear | trio-nearest |
|---|---:|---:|---:|---:|---:|---:|---:|
| 44,1 kHz | 223 (102x) | 202 (112x) | 199 (114x) | 201 (113x) | 1105 (21x) | 1094 (21x) | 1092 (21x) |
| 48 kHz | 220 (94x) | 199 (105x) | 198 (105x) | 205 (102x) | 1124 (19x) | 1115 (19x) | 1093 (19x) |
| 96 kHz | 214 (49x) | 193 (54x) | 188 (55x) | 193 (54x) | 1090 (10x) | 1089 (10x) | 1092 (10x) |

### Qualité (S3, 48 kHz, blocs de 256 échantillons)

ns par échantillon (facteur temps réel : voix qu'un cœur pourrait jouer), médiane de 7 passes de 2 s.

| cas | cpp | rust-exact | rust-time | frames | trio | trio-linear | trio-nearest |
|---|---:|---:|---:|---:|---:|---:|---:|
| 30 partiels | 219 (95x) | 199 (105x) | 197 (106x) | 202 (103x) | 1117 (19x) | 1100 (19x) | 1106 (19x) |
| 120 partiels | 951 (22x) | 808 (26x) | 799 (26x) | 802 (26x) | 4396 (5x) | 4389 (5x) | 4388 (5x) |
| 200 partiels | 1454 (14x) | 1211 (17x) | 1222 (17x) | 1289 (16x) | 7775 (3x) | 7779 (3x) | 7729 (3x) |

### Taille de bloc (S3, 48 kHz, 30 partiels)

ns par échantillon (facteur temps réel : voix qu'un cœur pourrait jouer), médiane de 7 passes de 2 s.

| cas | cpp | rust-exact | rust-time | frames | trio | trio-linear | trio-nearest |
|---|---:|---:|---:|---:|---:|---:|---:|
| 64 échantillons | 219 (95x) | 197 (106x) | 196 (106x) | 200 (104x) | 1097 (19x) | 1100 (19x) | 1104 (19x) |
| 128 échantillons | 218 (96x) | 197 (106x) | 198 (105x) | 200 (104x) | 1090 (19x) | 1102 (19x) | 1108 (19x) |
| 256 échantillons | 220 (95x) | 198 (105x) | 197 (106x) | 201 (104x) | 1091 (19x) | 1089 (19x) | 1103 (19x) |
| 512 échantillons | 219 (95x) | 198 (105x) | 200 (104x) | 204 (102x) | 1103 (19x) | 1098 (19x) | 1103 (19x) |

## Avant le hissage des lectures de trame (1100c9e)

Les mêmes tableaux sur la même machine avant `25fc802`.
### Chaque sirène (48 kHz, 30 partiels, blocs de 256 échantillons)

ns par échantillon (facteur temps réel : voix qu'un cœur pourrait jouer), médiane de 7 passes de 2 s.

| cas | cpp | rust-exact | rust-time | frames | trio | trio-linear | trio-nearest |
|---|---:|---:|---:|---:|---:|---:|---:|
| S1 | 141 (148x) | 238 (88x) | 236 (88x) | 243 (86x) | 1557 (13x) | 1551 (13x) | 1560 (13x) |
| S2 | 141 (148x) | 238 (88x) | 236 (88x) | 243 (86x) | 1550 (13x) | 1556 (13x) | 1558 (13x) |
| S3 | 217 (96x) | 351 (59x) | 350 (60x) | 356 (59x) | 1720 (12x) | 1714 (12x) | 1718 (12x) |
| S4 | 239 (87x) | 375 (56x) | 375 (56x) | 380 (55x) | 1769 (12x) | 1768 (12x) | 1843 (11x) |
| S5 | 305 (68x) | 471 (44x) | 484 (43x) | 467 (45x) | 1979 (11x) | 1973 (11x) | 1994 (10x) |
| S6 | 303 (69x) | 455 (46x) | 454 (46x) | 459 (45x) | 1914 (11x) | 1906 (11x) | 1911 (11x) |
| S7 | 269 (77x) | 407 (51x) | 405 (51x) | 413 (50x) | 1972 (11x) | 1996 (10x) | 1978 (11x) |

### Fréquences d'échantillonnage (S3, 30 partiels, blocs de 256 échantillons)

ns par échantillon (facteur temps réel : voix qu'un cœur pourrait jouer), médiane de 7 passes de 2 s.

| cas | cpp | rust-exact | rust-time | frames | trio | trio-linear | trio-nearest |
|---|---:|---:|---:|---:|---:|---:|---:|
| 44,1 kHz | 219 (104x) | 353 (64x) | 356 (64x) | 356 (64x) | 1717 (13x) | 1714 (13x) | 1716 (13x) |
| 48 kHz | 217 (96x) | 352 (59x) | 350 (59x) | 357 (58x) | 1729 (12x) | 1714 (12x) | 1721 (12x) |
| 96 kHz | 212 (49x) | 351 (30x) | 343 (30x) | 350 (30x) | 1710 (6x) | 1703 (6x) | 1727 (6x) |

### Qualité (S3, 48 kHz, blocs de 256 échantillons)

ns par échantillon (facteur temps réel : voix qu'un cœur pourrait jouer), médiane de 7 passes de 2 s.

| cas | cpp | rust-exact | rust-time | frames | trio | trio-linear | trio-nearest |
|---|---:|---:|---:|---:|---:|---:|---:|
| 30 partiels | 220 (95x) | 353 (59x) | 353 (59x) | 359 (58x) | 1729 (12x) | 1713 (12x) | 1720 (12x) |
| 120 partiels | 930 (22x) | 1406 (15x) | 1404 (15x) | 1486 (14x) | 6891 (3x) | 6890 (3x) | 6869 (3x) |
| 200 partiels | 1447 (14x) | 2218 (9x) | 2215 (9x) | 2307 (9x) | 11873 (2x) | 12092 (2x) | 12139 (2x) |

### Taille de bloc (S3, 48 kHz, 30 partiels)

ns par échantillon (facteur temps réel : voix qu'un cœur pourrait jouer), médiane de 7 passes de 2 s.

| cas | cpp | rust-exact | rust-time | frames | trio | trio-linear | trio-nearest |
|---|---:|---:|---:|---:|---:|---:|---:|
| 64 échantillons | 219 (95x) | 356 (59x) | 356 (59x) | 359 (58x) | 1744 (12x) | 1741 (12x) | 1734 (12x) |
| 128 échantillons | 223 (93x) | 359 (58x) | 354 (59x) | 359 (58x) | 1739 (12x) | 1719 (12x) | 1764 (12x) |
| 256 échantillons | 219 (95x) | 355 (59x) | 354 (59x) | 362 (58x) | 1746 (12x) | 1747 (12x) | 1738 (12x) |
| 512 échantillons | 218 (96x) | 356 (59x) | 352 (59x) | 357 (58x) | 1744 (12x) | 1733 (12x) | 1735 (12x) |
