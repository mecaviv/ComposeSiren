---
title: Présentation de l'orchestre
order: 3
---

<div class="sm-hero">
<p class="sm-kicker">Description de l'orchestre</p>
<p class="sm-hero__title">Présentation de l'orchestre</p>
<p>Sept sirènes, cinq registres, et 71 systèmes mécaniques asservis pilotés en temps réel.</p>
</div>

<figure class="sm-figure">
<object type="image/svg+xml" data="/ComposeSiren/methode/orchestre-labels.svg" width="1594" height="589" style="aspect-ratio:1594/589" aria-label="Les sept sirènes de l'orchestre, avec leurs noms, numéros et couleurs">
<img src="/ComposeSiren/methode/orchestre-labels.jpg" alt="Les sept sirènes de l'orchestre, avec leurs noms et numéros">
</object>
<figcaption>Alto S1 et S2, basse S3, ténor S4, sopranos S5 et S6, piccolo S7. Les étiquettes reprennent la couleur de chaque sirène.</figcaption>
</figure>

## Aborder la composition musicale

La découverte des sirènes consiste en premier lieu à comprendre leurs principes et leur fonctionnement : voir [le fonctionnement d'une sirène](fonctionnement.md) ou la [vidéo présentant l'orchestre](https://vimeo.com/135737512).

Les sirènes ont des tailles proportionnelles à leur registre, ce qui donne à chacune un comportement propre. Il convient donc d'étudier ces comportements et de prendre en compte l'inertie mécanique, différente pour chacune.

L'orchestre des 7 sirènes représente un ensemble de 71 systèmes mécaniques asservis — moteurs principaux, volets obturateurs et sourdines dynamiques — pilotés en temps réel. L'interface développée pour gérer cet ensemble est compatible avec le protocole MIDI. Elle propose des contrôleurs pour la tonalité, le portamento, le volume, l'attaque, le vibrato et le trémolo : voir le [tableau des contrôleurs](controleurs.md).

Pour composer sans la présence physique de l'orchestre, Mécanique Vivante a développé un VST. Cet outil de simulation permet d'utiliser l'ensemble des sirènes en mode virtuel.

<div class="sm-note">
Les installations sont disponibles sur la <a href="https://github.com/mecaviv/ComposeSiren/releases">page des releases ComposeSiren</a>, avec un téléchargement pour macOS et pour Windows.
</div>
