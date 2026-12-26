---
title: Utilisation des ghost notes
order: 9
---

<div class="sm-hero">
<p class="sm-kicker">Méthode de composition</p>
<p class="sm-hero__title">Utilisation des ghost notes</p>
<p>Le temps de glissement d'une note à l'autre est proportionnel à l'intervalle. Pour contrer le glissando naturel de la sirène, on écrit des notes fantômes.</p>
</div>

Le temps de glissement est différent pour chaque type de sirène. Par exemple, de la note 0 à la note 64, la sirène ténor (S4) met 1500 ms. Pour le même intervalle, une soprano (S5 ou S6) met 150 ms.

Plus l'intervalle est situé vers les aigus, plus le glissement est long. Sur la soprano, passer de la note 48 à 60 prend environ 90 ms, alors que de 60 à 72 prend environ 130 ms.

## Départ moteur

Prenons la phrase musicale suivante, interprétée par la sirène S1.

<figure class="sm-figure">
<object type="image/svg+xml" data="/ComposeSiren/methode/score-depart.svg" width="520" height="176" style="aspect-ratio:520/176" aria-label="Phrase musicale d'exemple pour la sirène S1">
<img src="/ComposeSiren/methode/score-depart.svg" alt="Phrase musicale d'exemple pour la sirène S1">
</object>
<figcaption>Phrase d'exemple, avant l'ajout de la note fantôme.</figcaption>
</figure>

Pour atteindre la bonne vitesse, départ moteur à l'arrêt, la sirène a besoin de 2 mesures pour atteindre sa première note.

<div class="sm-note">
<strong>Principe.</strong> On place au début de la partition une note fantôme, en mauve, avec la vélocité au minimum. Cela anticipe le lancement du moteur, afin qu'il soit à la bonne vitesse à l'instant désiré.
</div>

<figure class="sm-figure">
<object type="image/svg+xml" data="/ComposeSiren/methode/score-ghost.svg" width="760" height="214" style="aspect-ratio:760/214" aria-label="Partition avec une note fantôme au début et des liaisons">
<img src="/ComposeSiren/methode/score-ghost.svg" alt="Partition avec une note fantôme au début et des liaisons">
</object>
<figcaption>La même phrase, avec la note fantôme et les liaisons d'ouverture des volets. Survolez la note mauve pour l'identifier.</figcaption>
</figure>

<p>Sur ce piano roll, la ligne jaune représente la vitesse moteur de la sirène. On y voit le temps nécessaire pour atteindre la première note jouée.</p>

<figure class="sm-figure">
<object type="image/svg+xml" data="/ComposeSiren/methode/ghost-depart-roll.svg" width="980" height="906" style="aspect-ratio:980/906" aria-label="Piano roll montrant la montée de vitesse moteur jusqu'à la première note">
<img src="/ComposeSiren/methode/ghost-depart-roll.svg" alt="Piano roll montrant la montée de vitesse moteur jusqu'à la première note">
</object>
<figcaption>La ligne jaune représente la vitesse moteur. La note fantôme lance le moteur avant l'ouverture des volets. Survolez le rectangle violet pour l'identifier.</figcaption>
</figure>

## Staccato

Sur le piano roll suivant, les rectangles violets représentent les ghost notes. Le tracé de la vitesse moteur montre une succession de notes jouées sur tout l'intervalle.

Pour atténuer le glissement, on peut jouer la sirène en staccato, volet obturateur fermé, et ajouter une note fantôme afin d'éliminer le glissement vers la note suivante.

<figure class="sm-figure">
<object type="image/svg+xml" data="/ComposeSiren/methode/score-staccato.svg" width="520" height="190" style="aspect-ratio:520/190" aria-label="Partition en staccato">
<img src="/ComposeSiren/methode/score-staccato.svg" alt="Partition en staccato">
</object>
<figcaption>La phrase jouée en staccato.</figcaption>
</figure>

<figure class="sm-figure">
<object type="image/svg+xml" data="/ComposeSiren/methode/ghost-staccato-roll.svg" width="980" height="342" style="aspect-ratio:980/342" aria-label="Piano roll staccato avec notes fantômes violettes et vitesse moteur">
<img src="/ComposeSiren/methode/ghost-staccato-roll.svg" alt="Piano roll staccato avec notes fantômes violettes et vitesse moteur">
</object>
<figcaption>Notes fantômes en violet, notes jouées en rouge, vitesse moteur en jaune. Survolez un rectangle violet pour l'identifier.</figcaption>
</figure>

## Jeu par alternance

Pour minimiser les temps de réponse, une solution consiste à utiliser deux sirènes pour interpréter le même trait musical, comme des arpèges. Ce jeu par alternance écrit des ghost notes, volet obturateur fermé, pour chaque sirène.

<figure class="sm-figure">
<object type="image/svg+xml" data="/ComposeSiren/methode/ghost-alternance-roll.svg" width="980" height="490" style="aspect-ratio:980/490" aria-label="Piano roll d'un jeu par alternance entre les sirènes S1 et S2">
<img src="/ComposeSiren/methode/ghost-alternance-roll.svg" alt="Piano roll d'un jeu par alternance entre les sirènes S1 et S2">
</object>
<figcaption>Jeu par alternance de deux sirènes altos, S1 et S2. Les rectangles violets sont des notes fantômes.</figcaption>
</figure>
