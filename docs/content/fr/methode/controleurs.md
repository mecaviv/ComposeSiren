---
title: Contrôleurs et répertoire
order: 5
---

<div class="sm-hero">
<p class="sm-kicker">Description de l'orchestre</p>
<p class="sm-hero__title">Présentation des contrôleurs</p>
<p>Chaque sirène dispose d'un canal MIDI de 1 à 7, pour recevoir indépendamment les notes, les contrôleurs et le pitch bend.</p>
</div>

Les notes MIDI, associées à une vélocité, contrôlent respectivement la vitesse du moteur et l'ouverture du volet. Chaque modèle reçoit aussi une valeur de pitch bend de 1 à 5 demi-tons.

| N° | Contrôleur | Effet et traitement | Système mécanique | Principe |
|---|---|---|---|---|
| 1 | Vibrato | Profondeur | Moteur principal | Réglage de l'amplitude de l'ondulation |
| 9 | Vibrato | Vitesse | Moteur principal | Réglage de la vitesse de l'ondulation |
| 11 | Vibrato | Accélération | Moteur principal | Vitesse entre le palier bas et le palier haut |
| 5 | Portamento | Liaison des notes | Moteur principal | Vitesse de note à note |
| 7 | Volume | Position du volet | Volet obturateur | Réglage de position du volet |
| 15 | Trémolo | Vitesse | Volet obturateur | Vitesse du cycle ouvert / fermé |
| 92 | Trémolo | Profondeur | Volet obturateur | Amplitude de l'ouverture des volets |
| 12 | Sourdine | Atténuation du volume | Sourdines S1–S4, tuyère S5–S7 | Ouverture / fermeture |
| 13 | Timbre | Qualité du son | Tuyère d'admission S5, S6, S7 | Ouverture / fermeture du coulisseau |
| 72 | Attack | Ouverture | Volet obturateur | Vitesse d'ouverture au déclenchement de la note |
| 73 | Release | Fermeture | Volet obturateur | Vitesse de fermeture au relâchement |
| — | Pitch bend | Hausse / baisse de tonalité | Moteur principal | Variation de la vitesse moteur |
| 16 | Pitch bend range | Plage en demi-tons | Moteur principal | Augmenter ou réduire la plage |
| 120 | All Sound Off | Arrêt | Moteur principal | Stoppe le moteur de la sirène |
| 121 | Reset All Controllers | Réinitialisation | Tout l'ensemble | Remet tous les contrôleurs à leur valeur par défaut |
| 123 | All Notes Off | Fermeture | Volet obturateur | Ferme le ou les volets de la sirène |

<div class="sm-note">
Attention à ne pas envoyer simultanément les contrôleurs 72 et 73 : n'envoyer qu'une information à la fois.
</div>

## Écouter des pièces du répertoire

Le compositeur et développeur Benoit Louette a travaillé avec Mécanique Vivante sur le projet des sirènes de 2005 à 2018.

<ul class="sm-listen">
<li><a href="https://soundcloud.com/mecanique-vivante/04-ondine?in=mecanique-vivante/sets/le-chant-des-sirenes">Ondine · 4'37</a></li>
<li><a href="https://soundcloud.com/mecanique-vivante/choral?in=mecanique-vivante/sets/le-chant-des-sirenes">Choral · 4'34</a></li>
<li><a href="https://soundcloud.com/mecanique-vivante/01-anxiogene?in=mecanique-vivante/sets/le-chant-des-sirenes">Anxiogène · 9'46</a></li>
<li><a href="https://soundcloud.com/mecanique-vivante/no-agreement?in=mecanique-vivante/sets/le-chant-des-sirenes">No Agreement · 4'09</a></li>
<li><a href="https://soundcloud.com/mecanique-vivante/06-hallucinogene?in=mecanique-vivante/sets/le-chant-des-sirenes">Hallucinogène · 4'34</a></li>
<li><a href="https://soundcloud.com/mecanique-vivante/05-russonade?in=mecanique-vivante/sets/le-chant-des-sirenes">Russonade · 4'23</a></li>
</ul>

Le compositeur et développeur Patrice Colet travaille avec Mécanique Vivante sur le projet des sirènes depuis 2021.
