---
title: Tessiture et temps de réponse
order: 4
---

<div class="sm-hero">
<p class="sm-kicker">Description de l'orchestre</p>
<p class="sm-hero__title">Tessiture et temps de réponse mécanique</p>
<p>Chaque sirène a un ambitus propre, et un temps de glissement qui dépend du modèle, de l'intervalle et du registre.</p>
</div>

## Tessiture de l'orchestre

La tessiture réelle est celle de l'instrument physique. La tessiture logicielle est celle de ComposeSiren.

<figure class="sm-figure">
<img src="/ComposeSiren/methode/tessiture.svg" alt="Tessiture réelle et tessiture logicielle des sept sirènes">
<figcaption>Tessiture réelle, en hachures, et tessiture logicielle de ComposeSiren, en aplats. Les noms de notes suivent la numérotation MIDI, où C4 est le do central.</figcaption>
</figure>

## Temps de réponse mécanique

Le temps de glissement augmente avec l'intervalle, et il n'est pas le même d'une sirène à l'autre. Les tableaux et les courbes ci-dessous donnent les temps mesurés, en millisecondes.

<figure class="sm-figure">
<img src="/ComposeSiren/methode/reponse.svg" alt="Tableaux et courbes des temps de réponse mécanique des sirènes">
<figcaption>Temps de réponse des altos, de la basse et du ténor, puis des sopranos et du piccolo.</figcaption>
</figure>

<div class="sm-note">
Ces temps de réponse sont la raison d'être des <a href="../ghostnotes/">ghost notes</a> : pour jouer un trait sans glissando, il faut anticiper la mise en vitesse du moteur.
</div>
