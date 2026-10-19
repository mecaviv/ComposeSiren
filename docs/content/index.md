---
title: ComposeSiren
description: Audio and MIDI virtual instrument plugins that synthesize the sound of Mécanique Vivante's musical sirens
layout: splash
---

<section class="sd-hero">
<h1>ComposeSiren<br><span class="sd-hero__gradient">a siren orchestra in your DAW</span></h1>
<p>A suite of 2 audio and MIDI virtual instrument plugins that synthesize sounds of musical sirens made by Mécanique Vivante. Their physical properties and sound are simulated in real-time from actual captured data.</p>
<div class="sd-hero__actions">
<a class="sd-btn sd-btn--primary" href="/ComposeSiren/guide/getting-started/">Get started →</a>
<a class="sd-btn sd-btn--secondary" href="https://github.com/mecaviv/ComposeSiren/releases">Download</a>
<a class="sd-btn sd-btn--secondary" href="https://github.com/mecaviv/ComposeSiren">GitHub</a>
</div>
<div class="sd-install"><code>git clone --recursive https://github.com/mecaviv/ComposeSiren.git</code></div>
</section>

## Two plugins

Each plugin provides a set of parameters automatable from DAW hosts and synchronized to its MIDI input and output.

<div class="sd-features">
<div class="sd-feature">
<div class="sd-feature__title">OneSiren</div>
<div class="sd-feature__text">A simple plugin with flexible MIDI routing parameters that can simulate any siren from the orchestra.</div>
<img class="sd-feature__shot" src="/ComposeSiren/Mecaviv-OneSiren-soprano-01.png" alt="OneSiren plugin">
</div>
<div class="sd-feature">
<div class="sd-feature__title">SirenOrchestra</div>
<div class="sd-feature__text">The whole orchestra with its original fixed MIDI routing, panning and volume for each siren, an embedded reverberation module and a master volume.</div>
<img class="sd-feature__shot" src="/ComposeSiren/Mecaviv-SirenOrchestra-tenor-01.png" alt="SirenOrchestra plugin">
</div>
</div>

## From the studio to the stage

The CC and Pitchwheel messages mirror the MIDI control parameters of the real sirens.

<div class="sd-features">
<div class="sd-feature">
<div class="sd-feature__title">7 MIDI sirens</div>
<div class="sd-feature__text">Two altos (S1, S2), a bass (S3), a tenor (S4), two sopranos (S5, S6) and a piccolo (S7).</div>
</div>
<div class="sd-feature">
<div class="sd-feature__title">Live performance</div>
<div class="sd-feature__text">The DAW projects can be reused to play the pieces on the orchestra, controlling the sirens from the DAW's MIDI output.</div>
</div>
<div class="sd-feature">
<div class="sd-feature__title">Every platform</div>
<div class="sd-feature__text">VST3, Audio Unit and Standalone on macOS (universal), VST3 and Standalone on Windows, VST3, LV2 and Standalone on Linux.</div>
</div>
<a class="sd-feature" href="/ComposeSiren/guide/build-options/">
<div class="sd-feature__title">MCP server</div>
<div class="sd-feature__text">Each plugin instance can run an in-process MCP server, so an assistant can set parameters, send MIDI and choose devices.</div>
</a>
<a class="sd-feature" href="/ComposeSiren/guide/dsp-performance/">
<div class="sd-feature__title">Rust DSP</div>
<div class="sd-feature__text">Optional Rust voices, one of them bit for bit the same as the C++ voice at about 0.9× its cost.</div>
</a>
<a class="sd-feature" href="/ComposeSiren/guide/build-options/">
<div class="sd-feature__title">Recorder</div>
<div class="sd-feature__text">SirenOrchestra can record its output, after the reverb, to FLAC or WAV.</div>
</a>
</div>
