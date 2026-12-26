module Docs.GhostFigures

open System.Text
open Docs.Charts

type Labels =
  { ghostNote      : string
    playedNote     : string
    motorSpeed     : string
    shutterOpen    : string
    departScore    : string
    ghostScore     : string
    staccatoScore  : string
    departRoll     : string
    staccatoRoll   : string
    alternanceRoll : string
    sirenA         : string
    sirenB         : string }

let french =
  { ghostNote      = "Note fantôme"
    playedNote     = "Note jouée"
    motorSpeed     = "Vitesse moteur"
    shutterOpen    = "Ouverture des volets obturateurs"
    departScore    = "Phrase d'exemple pour la sirène S1"
    ghostScore     = "Phrase avec note fantôme et liaisons d'ouverture des volets"
    staccatoScore  = "Phrase jouée en staccato"
    departRoll     = "Départ moteur : la note fantôme lance la sirène avant l'ouverture des volets"
    staccatoRoll   = "Staccato : notes fantômes en violet, notes jouées en rouge"
    alternanceRoll = "Jeu par alternance des sirènes S1 et S2"
    sirenA         = "S1"
    sirenB         = "S2" }

let english =
  { ghostNote      = "Ghost note"
    playedNote     = "Played note"
    motorSpeed     = "Motor speed"
    shutterOpen    = "Shutters open"
    departScore    = "Example phrase for siren S1"
    ghostScore     = "Phrase with a ghost note and shutter-opening slurs"
    staccatoScore  = "Phrase played staccato"
    departRoll     = "Motor start: the ghost note launches the siren before the shutters open"
    staccatoRoll   = "Staccato: ghost notes in purple, played notes in red"
    alternanceRoll = "Alternating play between sirens S1 and S2"
    sirenA         = "S1"
    sirenB         = "S2" }

type Duration =
  | Eighth
  | Quarter
  | Half

type ScoreNote =
  { midi     : int
    duration : Duration
    ghost    : bool
    staccato : bool
    beam     : int option }

let staffSpace = 11.0
let staffTop = 58.0
let clefSize = staffSpace * 4.0

let diatonic midi =
  let pc = midi % 12
  let step =
    match pc with
    | 0 | 1 -> 0
    | 2 | 3 -> 1
    | 4 -> 2
    | 5 | 6 -> 3
    | 7 | 8 -> 4
    | 9 | 10 -> 5
    | _ -> 6
  midi / 12 * 7 + step

let staffY midi =
  staffTop + float (diatonic 77 - diatonic midi) * (staffSpace / 2.0)

let bravuraStyle =
  """  <style>
    @font-face {
      font-family: Bravura;
      src: url("../fonts/Bravura.otf") format("opentype");
    }
    .bravura { font-family: Bravura, serif; }
    .ghost { cursor: help; }
    .ghost .tip { opacity: 0; pointer-events: none; }
    .ghost:hover .tip, .ghost:focus .tip { opacity: 1; }
    .ghost:hover .hit, .ghost:focus .hit { fill: #f3e8ff; }
  </style>"""

let music (x: float) (y: float) (glyph: string) =
  $"""  <text class="bravura" x="{inv x}" y="{inv y}" font-size="{inv clefSize}" fill="#1d1d1d">{glyph}</text>"""

let tip (x: float) (y: float) (label: string) =
  let width = 18.0 + float label.Length * 7.1
  let left = x - width / 2.0
  let top = y - 34.0
  $"""    <g class="tip">
      <rect x="{inv left}" y="{inv top}" width="{inv width}" height="22" rx="5" fill="#3b2a55"/>
      <text x="{inv x}" y="{inv (top + 15.0)}" text-anchor="middle" font-family="ui-sans-serif, sans-serif" font-size="12" fill="#fff">{escape label}</text>
    </g>"""

let ledgerIfNeeded midi x =
  if midi <= 60 then
    let y = staffY 60
    $"""  <line x1="{inv (x - 8.0)}" y1="{inv y}" x2="{inv (x + 16.0)}" y2="{inv y}" stroke="#1d1d1d" stroke-width="1.2"/>"""
  else
    ""

let noteHead note =
  match note.duration, note.ghost with
  | _, true -> "&#xE0A9;"
  | Half, _ -> "&#xE0A3;"
  | _ -> "&#xE0A4;"

let stemUp midi = midi < 71

let drawNote labels (note: ScoreNote) x =
  let y = staffY note.midi
  let sb = StringBuilder()
  let add (line: string) =
    if line <> "" then sb.AppendLine line |> ignore
  add (ledgerIfNeeded note.midi x)
  let stemX = if stemUp note.midi then x + 11.2 else x + 0.6
  let stemY2 = if stemUp note.midi then y - 34.0 else y + 34.0
  if note.duration <> Half || true then
    add $"""  <line x1="{inv stemX}" y1="{inv y}" x2="{inv stemX}" y2="{inv stemY2}" stroke="#1d1d1d" stroke-width="1.35"/>"""
  if note.ghost then
    add $"""  <g class="ghost" tabindex="0">
    <title>{escape labels.ghostNote}</title>
    <rect class="hit" x="{inv (x - 8.0)}" y="{inv (y - 16.0)}" width="28" height="32" rx="4" fill="transparent"/>
    <text class="bravura" x="{inv x}" y="{inv y}" font-size="{inv clefSize}" fill="#7c3aed">{noteHead note}</text>
{tip (x + 6.0) (y - 8.0) labels.ghostNote}
  </g>"""
  else
    add (music x y (noteHead note))
  if note.staccato then
    let dotY = if stemUp note.midi then y + 14.0 else y - 14.0
    add $"""  <circle cx="{inv (x + 6.0)}" cy="{inv dotY}" r="1.7" fill="#1d1d1d"/>"""
  sb.ToString(), stemX, stemY2

let beam (notes: ScoreNote list) (stemTops: (float * float) array) (stems: float array) =
  let beamed =
    notes
    |> List.mapi (fun i note -> i, note)
    |> List.filter (fun (_, note) -> note.beam = Some 1)
  match beamed with
  | (i0, _) :: _ as group ->
    let i1 = group |> List.last |> fun (index, _) -> index
    let x0 = stems[i0]
    let x1 = stems[i1]
    let y = (snd stemTops[i0] + snd stemTops[i1]) / 2.0
    $"""  <polygon points="{inv x0},{inv y} {inv x1},{inv y} {inv x1},{inv (y + 4.2)} {inv x0},{inv (y + 4.2)}" fill="#1d1d1d"/>"""
  | [] -> ""

let staffLines left right =
  [ 0..4 ]
  |> List.map (fun i ->
    let y = staffTop + float i * staffSpace
    $"""  <line x1="{inv left}" y1="{inv y}" x2="{inv right}" y2="{inv y}" stroke="#1d1d1d" stroke-width="1.15"/>""")
  |> String.concat "\n"

let slur x1 x2 y =
  let mid = (x1 + x2) / 2.0
  $"""  <path d="M {inv x1} {inv y} Q {inv mid} {inv (y + 22.0)} {inv x2} {inv y}" fill="none" stroke="#1d1d1d" stroke-width="1.5"/>"""

let scoreChrome labels title width height showTime =
  let sb = StringBuilder()
  let add (line: string) = sb.AppendLine line |> ignore
  add $"""<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 {inv width} {inv height}" role="img" aria-label="{escape title}">"""
  add bravuraStyle
  add """  <rect width="100%" height="100%" fill="#f7f1de"/>"""
  add (staffLines 18.0 (width - 18.0))
  add (music 26.0 (staffY 67) "&#xE050;")
  add (music 62.0 (staffY 71) "&#xE260;")
  if showTime then
    add (music 86.0 (staffTop + staffSpace) "&#xE084;")
    add (music 86.0 (staffTop + 3.0 * staffSpace) "&#xE080;")
  sb.ToString()

let phrase startX =
  [ { midi = 60; duration = Quarter; ghost = false; staccato = false; beam = None }, startX
    { midi = 65; duration = Eighth; ghost = false; staccato = false; beam = Some 1 }, startX + 78.0
    { midi = 67; duration = Eighth; ghost = false; staccato = false; beam = Some 1 }, startX + 128.0
    { midi = 62; duration = Half; ghost = false; staccato = false; beam = None }, startX + 196.0 ]

let renderPhrase labels notes =
  let sb = StringBuilder()
  let stems = ResizeArray()
  let stemTops = ResizeArray()
  notes
  |> List.iter (fun (note, x) ->
    let markup, stemX, stemY = drawNote labels note x
    sb.Append markup |> ignore
    stems.Add stemX
    stemTops.Add (stemX, stemY))
  let beamMarkup = beam (notes |> List.map (fun (note, _) -> note)) (stemTops.ToArray()) (stems.ToArray())
  if beamMarkup <> "" then sb.AppendLine beamMarkup |> ignore
  sb.ToString()

let departScoreSvg labels =
  let width, height = 520.0, 176.0
  let notes = phrase 130.0
  let sb = StringBuilder()
  sb.Append(scoreChrome labels labels.departScore width height false) |> ignore
  sb.Append(renderPhrase labels notes) |> ignore
  sb.AppendLine $"""  <line x1="{inv (width - 28.0)}" y1="{inv staffTop}" x2="{inv (width - 28.0)}" y2="{inv (staffTop + 4.0 * staffSpace)}" stroke="#1d1d1d" stroke-width="1.6"/>""" |> ignore
  sb.AppendLine "</svg>" |> ignore
  sb.ToString()

let ghostScoreSvg labels =
  let width, height = 760.0, 214.0
  let ghost =
    { midi = 60; duration = Quarter; ghost = true; staccato = false; beam = None }
  let notes = phrase 430.0 |> List.map (fun (note, x) -> note, x)
  let sb = StringBuilder()
  sb.Append(scoreChrome labels labels.ghostScore width height true) |> ignore
  sb.AppendLine $"""  <text x="168" y="36" font-family="Georgia, serif" font-size="20" font-style="italic" fill="#1d1d1d">{escape labels.ghostNote}</text>""" |> ignore
  let ghostMarkup, _, _ = drawNote labels ghost 168.0
  sb.Append ghostMarkup |> ignore
  sb.AppendLine(music 268.0 (staffY 71) "&#xE4E5;") |> ignore
  sb.AppendLine(slur 176.0 276.0 (staffY 60 + 16.0)) |> ignore
  sb.AppendLine $"""  <line x1="340" y1="{inv staffTop}" x2="340" y2="{inv (staffTop + 4.0 * staffSpace)}" stroke="#1d1d1d" stroke-width="1.4"/>""" |> ignore
  sb.Append(renderPhrase labels notes) |> ignore
  sb.AppendLine(slur 438.0 638.0 (staffY 60 + 18.0)) |> ignore
  sb.AppendLine $"""  <line x1="{inv (width - 28.0)}" y1="{inv staffTop}" x2="{inv (width - 28.0)}" y2="{inv (staffTop + 4.0 * staffSpace)}" stroke="#1d1d1d" stroke-width="1.6"/>""" |> ignore
  sb.AppendLine "</svg>" |> ignore
  sb.ToString()

let staccatoScoreSvg labels =
  let width, height = 520.0, 190.0
  let notes =
    phrase 130.0
    |> List.map (fun (note, x) -> { note with staccato = true }, x)
  let sb = StringBuilder()
  sb.Append(scoreChrome labels labels.staccatoScore width height false) |> ignore
  sb.Append(renderPhrase labels notes) |> ignore
  sb.AppendLine $"""  <line x1="{inv (width - 28.0)}" y1="{inv staffTop}" x2="{inv (width - 28.0)}" y2="{inv (staffTop + 4.0 * staffSpace)}" stroke="#1d1d1d" stroke-width="1.6"/>""" |> ignore
  sb.AppendLine "</svg>" |> ignore
  sb.ToString()

type RollNote =
  { start    : float
    duration : float
    midi     : int
    ghost    : bool
    colour   : string }

let rollSvg labels title width rowH midiMin midiMax notes speeds marks =
  let left = 78.0
  let top = 28.0
  let lane = 46.0
  let plotWidth = width - left - 18.0
  let plotHeight = rowH * float (midiMax - midiMin + 1)
  let height = top + plotHeight + lane + 16.0
  let beats = 8.0
  let xOf beat = left + beat / beats * plotWidth
  let yOf midi =
    top + (float midiMax - float midi) * rowH
  let labelSize = if rowH >= 15.0 then 12.0 else 11.0
  let sb = StringBuilder()
  let add (line: string) = sb.AppendLine line |> ignore
  add $"""<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 {inv width} {inv height}" role="img" aria-label="{escape title}">"""
  add """  <style>
    .ghost { cursor: help; }
    .ghost .tip { opacity: 0; pointer-events: none; }
    .ghost:hover .tip, .ghost:focus .tip { opacity: 1; }
    .ghost:hover rect.note, .ghost:focus rect.note { stroke: #fff; stroke-width: 1.6; }
  </style>"""
  add """  <rect width="100%" height="100%" fill="#2b2b2b"/>"""
  add $"""  <rect x="0" y="0" width="{inv left}" height="{inv (top + plotHeight)}" fill="#d8d8d8"/>"""
  for midi in midiMin..midiMax do
    let y = yOf (float midi)
    let black = let p = midi % 12 in p = 1 || p = 3 || p = 6 || p = 8 || p = 10
    add $"""  <rect x="{inv left}" y="{inv y}" width="{inv plotWidth}" height="{inv rowH}" fill="{if black then "#262626" else "#3c3c3c"}"/>"""
    add $"""  <rect x="0" y="{inv y}" width="{inv left}" height="{inv rowH}" fill="{if black then "#3a3a3a" else "#ececec"}" stroke="#9a9a9a" stroke-width="0.4"/>"""
    if midi % 12 = 0 then
      add $"""  <text x="{inv (left - 8.0)}" y="{inv (y + rowH * 0.70)}" text-anchor="end" font-family="ui-sans-serif, sans-serif" font-size="{inv labelSize}" fill="#222">{noteName midi}</text>"""
    add $"""  <line x1="{inv left}" y1="{inv y}" x2="{inv (left + plotWidth)}" y2="{inv y}" stroke="#4a4a4a" stroke-width="0.6"/>"""
  for beat in 0..8 do
    let x = xOf (float beat)
    add $"""  <line x1="{inv x}" y1="{inv top}" x2="{inv x}" y2="{inv (top + plotHeight)}" stroke="#444" stroke-width="0.8"/>"""
  speeds
  |> List.iter (fun (colour, points) ->
    let d =
      points
      |> List.map (fun (beat, midi) -> inv (xOf beat) + "," + inv (yOf midi + rowH / 2.0))
      |> String.concat " "
    add $"""  <polyline fill="none" stroke="{colour}" stroke-width="2.4" points="{d}"/>""")
  marks
  |> List.iter (fun (beat, label) ->
    let x = xOf beat
    add $"""  <line x1="{inv x}" y1="{inv top}" x2="{inv x}" y2="{inv (top + plotHeight)}" stroke="#ddd" stroke-dasharray="3 4" stroke-width="1.2"/>"""
    add $"""  <text x="{inv (x + 8.0)}" y="{inv (top + 18.0)}" font-family="ui-sans-serif, sans-serif" font-size="13" fill="#eee">{escape label}</text>""")
  notes
  |> List.iter (fun note ->
    let x = xOf note.start
    let w = max 8.0 (xOf (note.start + note.duration) - x)
    let y = yOf (float note.midi)
    let h = max 7.0 (rowH - 2.0)
    if note.ghost then
      add $"""  <g class="ghost" tabindex="0">
    <title>{escape labels.ghostNote}</title>
    <rect class="note" x="{inv x}" y="{inv (y + 1.0)}" width="{inv w}" height="{inv h}" rx="2" fill="#8b5cf6"/>
{tip (x + w / 2.0) (y - 2.0) labels.ghostNote}
  </g>"""
    else
      add $"""  <rect x="{inv x}" y="{inv (y + 1.0)}" width="{inv w}" height="{inv h}" rx="2" fill="{note.colour}"/>""")
  add $"""  <rect x="{inv left}" y="{inv (top + plotHeight)}" width="{inv plotWidth}" height="{inv lane}" fill="#242424"/>"""
  notes
  |> List.filter (fun note -> not note.ghost)
  |> List.iter (fun note ->
    let x = xOf note.start
    add $"""  <rect x="{inv x}" y="{inv (top + plotHeight + 6.0)}" width="3" height="{inv (lane - 12.0)}" fill="{note.colour}"/>""")
  add $"""  <text x="{inv (left + 12.0)}" y="{inv (height - 14.0)}" font-family="ui-sans-serif, sans-serif" font-size="13" fill="#f5d76e">{escape labels.motorSpeed}</text>"""
  add "</svg>"
  sb.ToString()

let glidePerSemitone = 0.045

let holdThenGlide startTime startMidi (events: (float * int) list) endTime =
  let points = ResizeArray<float * float>()
  let mutable time = startTime
  let mutable pitch = float startMidi
  points.Add(time, pitch)
  for eventTime, midi in events do
    if eventTime > time then
      points.Add(eventTime, pitch)
    let target = float midi
    if abs (target - pitch) > 0.01 then
      let arrive = min endTime (eventTime + max 0.10 (abs (target - pitch) * glidePerSemitone))
      points.Add(arrive, target)
      time <- arrive
      pitch <- target
    else
      time <- max time eventTime
  if endTime > time then
    points.Add(endTime, pitch)
  points |> Seq.toList

let departRollSvg labels =
  let notes =
    [ { start = 0.15; duration = 0.22; midi = 60; ghost = true; colour = "#8b5cf6" }
      { start = 4.05; duration = 0.85; midi = 60; ghost = false; colour = "#e23b3b" }
      { start = 4.95; duration = 0.38; midi = 65; ghost = false; colour = "#e23b3b" }
      { start = 5.35; duration = 0.38; midi = 67; ghost = false; colour = "#e23b3b" }
      { start = 5.80; duration = 1.70; midi = 62; ghost = false; colour = "#e23b3b" } ]
  let speed =
    [ 0.15, 24.0
      4.05, 60.0 ]
    @ holdThenGlide 4.05 60 [ 4.95, 65; 5.35, 67; 5.80, 62 ] 7.60
    |> List.distinct
  rollSvg
    labels
    labels.departRoll
    980.0
    16.0
    24
    74
    notes
    [ "#f0d24a", speed ]
    [ 4.05, labels.shutterOpen ]

let staccatoRollSvg labels =
  let notes =
    [ { start = 0.40; duration = 0.38; midi = 60; ghost = false; colour = "#e23b3b" }
      { start = 2.35; duration = 0.32; midi = 65; ghost = true; colour = "#8b5cf6" }
      { start = 2.85; duration = 0.36; midi = 65; ghost = false; colour = "#e23b3b" }
      { start = 3.85; duration = 0.32; midi = 67; ghost = true; colour = "#8b5cf6" }
      { start = 4.35; duration = 0.36; midi = 67; ghost = false; colour = "#e23b3b" }
      { start = 5.35; duration = 0.32; midi = 62; ghost = true; colour = "#8b5cf6" }
      { start = 5.90; duration = 0.40; midi = 62; ghost = false; colour = "#e23b3b" } ]
  let speed = holdThenGlide 0.20 60 [ 2.35, 65; 3.85, 67; 5.35, 62 ] 7.70
  rollSvg labels labels.staccatoRoll 980.0 18.0 57 70 notes [ "#f0d24a", speed ] []

let alternanceRollSvg labels =
  // Both altos arrive on Fa, then S2 ghosts and plays Sol, S1 ghosts and
  // plays Sol#, and S2 ghosts Mi before playing Mi. The opening ramp has
  // no ghost notes.
  let notes =
    [ { start = 2.70; duration = 1.20; midi = 65; ghost = false; colour = "#3b6cff" }
      { start = 3.40; duration = 0.28; midi = 67; ghost = true; colour = "#8b5cf6" }
      { start = 4.00; duration = 0.26; midi = 68; ghost = true; colour = "#8b5cf6" }
      { start = 4.00; duration = 0.55; midi = 67; ghost = false; colour = "#22d3ee" }
      { start = 4.70; duration = 0.26; midi = 64; ghost = true; colour = "#8b5cf6" }
      { start = 4.70; duration = 0.55; midi = 68; ghost = false; colour = "#3b6cff" }
      { start = 5.40; duration = 1.80; midi = 64; ghost = false; colour = "#22d3ee" } ]
  let s1 =
    [ 0.20, 50.0
      2.70, 65.0 ]
    @ holdThenGlide 2.70 65 [ 4.00, 68 ] 7.70
    |> List.distinct
  let s2 =
    [ 0.20, 50.0
      2.70, 65.0 ]
    @ holdThenGlide 2.70 65 [ 3.40, 67; 4.70, 64 ] 7.70
    |> List.distinct
  rollSvg
    labels
    labels.alternanceRoll
    980.0
    16.0
    50
    74
    notes
    [ "#7aa2ff", s1; "#67e8f9", s2 ]
    []

let writeLang suffix labels =
  let dir = chartDir
  writeIfChanged (System.IO.Path.Combine(dir, "score-depart" + suffix + ".svg")) (departScoreSvg labels)
  writeIfChanged (System.IO.Path.Combine(dir, "score-ghost" + suffix + ".svg")) (ghostScoreSvg labels)
  writeIfChanged (System.IO.Path.Combine(dir, "score-staccato" + suffix + ".svg")) (staccatoScoreSvg labels)
  writeIfChanged (System.IO.Path.Combine(dir, "ghost-depart-roll" + suffix + ".svg")) (departRollSvg labels)
  writeIfChanged (System.IO.Path.Combine(dir, "ghost-staccato-roll" + suffix + ".svg")) (staccatoRollSvg labels)
  writeIfChanged (System.IO.Path.Combine(dir, "ghost-alternance-roll" + suffix + ".svg")) (alternanceRollSvg labels)

let write () =
  writeLang "" french
  writeLang ".en" english
