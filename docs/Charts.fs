module Docs.Charts

open System
open System.Globalization
open System.IO
open System.Text

type Siren =
  { id         : string
    title      : string
    category   : string
    pitchOrder : int
    colour     : string }

type Category =
  { name          : string
    noteMin       : int
    noteMax       : int
    noteMinClipped: int
    noteMaxClipped: int
    realNoteMin   : int
    realNoteMax   : int }

type Response =
  { siren    : string
    fromMidi : int
    toMidi   : int
    ms       : int }

type Labels =
  { tessitureTitle : string
    responseTitle  : string
    realRange      : string
    softwareRange  : string
    timeMs         : string
    categoryName   : string -> string }

let french =
  { tessitureTitle = "Tessiture de l'orchestre"
    responseTitle  = "Temps de réponse mécanique"
    realRange      = "Tessiture réelle"
    softwareRange  = "Tessiture logicielle (ComposeSiren)"
    timeMs         = "Temps en ms"
    categoryName   =
      function
      | "Bass"    -> "BASSE"
      | "Tenor"   -> "TÉNOR"
      | "Alto"    -> "ALTOS"
      | "Soprano" -> "SOPRANOS"
      | "Piccolo" -> "PICCOLO"
      | other     -> other.ToUpperInvariant() }

let english =
  { tessitureTitle = "Orchestra range"
    responseTitle  = "Mechanical response time"
    realRange      = "Physical range"
    softwareRange  = "ComposeSiren range"
    timeMs         = "Time in ms"
    categoryName   =
      function
      | "Bass"    -> "BASS"
      | "Tenor"   -> "TENOR"
      | "Alto"    -> "ALTOS"
      | "Soprano" -> "SOPRANOS"
      | "Piccolo" -> "PICCOLO"
      | other     -> other.ToUpperInvariant() }

let dataDir = Path.Combine(__SOURCE_DIRECTORY__, "data")
let chartDir = Path.GetFullPath(Path.Combine(__SOURCE_DIRECTORY__, "..", "Doc", "pics", "methode"))

let splitCsv (line: string) = line.Split(',')

let readRows path =
  File.ReadAllLines path
  |> Array.map _.Trim()
  |> Array.filter (fun line -> line <> "" && not (line.StartsWith("#")))
  |> Array.skip 1
  |> Array.map splitCsv

let sirens () =
  readRows (Path.Combine(dataDir, "sirens.csv"))
  |> Array.map (fun row ->
    { id         = row[0]
      title      = row[1]
      category   = row[2]
      pitchOrder = int row[3]
      colour     = row[4] })

let categories () =
  readRows (Path.Combine(dataDir, "siren-categories.csv"))
  |> Array.map (fun row ->
    { name           = row[0]
      noteMin        = int row[1]
      noteMax        = int row[2]
      noteMinClipped = int row[3]
      noteMaxClipped = int row[4]
      realNoteMin    = int row[5]
      realNoteMax    = int row[6] })

let responses () =
  readRows (Path.Combine(dataDir, "response-times.csv"))
  |> Array.map (fun row ->
    { siren    = row[0]
      fromMidi = int row[1]
      toMidi   = int row[2]
      ms       = int row[3] })

let noteName midi =
  let names = [| "C"; "C#"; "D"; "D#"; "E"; "F"; "F#"; "G"; "G#"; "A"; "A#"; "B" |]
  names[midi % 12] + string (midi / 12 - 1)

let intervalLabel fromMidi toMidi =
  noteName fromMidi + "/" + noteName toMidi

let inv (value: float) = value.ToString("0.##", CultureInfo.InvariantCulture)

let escape (text: string) =
  text
    .Replace("&", "&amp;")
    .Replace("<", "&lt;")
    .Replace(">", "&gt;")
    .Replace("\"", "&quot;")

let writeIfChanged path contents =
  let utf8 = UTF8Encoding(false)
  if File.Exists path && File.ReadAllText(path, utf8) = contents then
    ()
  else
    Directory.CreateDirectory(Path.GetDirectoryName path) |> ignore
    File.WriteAllText(path, contents, utf8)

let categoryOrder = [| "Bass"; "Tenor"; "Alto"; "Soprano"; "Piccolo" |]

let sirensOf category (all: Siren array) =
  all
  |> Array.filter (fun siren -> siren.category = category)
  |> Array.sortBy _.pitchOrder

let categoryColour category all =
  sirensOf category all
  |> Array.tryHead
  |> Option.map _.colour
  |> Option.defaultValue "#c45c26"

let tessitureSvg labels (allSirens: Siren array) (allCategories: Category array) =
  let midiMin = 0
  let midiMax = 84
  let width = 980.0
  let height = 430.0
  let left = 118.0
  let right = 42.0
  let plotWidth = width - left - right
  let pianoTop = 48.0
  let pianoHeight = 42.0
  let rowTop = 128.0
  let rowHeight = 48.0
  let xOf midi =
    left + float (midi - midiMin) / float (midiMax - midiMin + 1) * plotWidth
  let bar (fromMidi, toMidi) =
    let x = xOf fromMidi
    let w = xOf (toMidi + 1) - x
    x, max 2.0 w
  let byName =
    allCategories |> Array.map (fun category -> category.name, category) |> Map.ofArray
  let rows =
    categoryOrder
    |> Array.choose (fun name -> Map.tryFind name byName)
  let sb = StringBuilder()
  let add (line: string) = sb.AppendLine line |> ignore
  add $"""<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 {inv width} {inv height}" role="img" aria-label="{escape labels.tessitureTitle}">"""
  add """  <rect width="100%" height="100%" fill="#f4efe4"/>"""
  add $"""  <text x="{inv (width / 2.0)}" y="32" text-anchor="middle" font-family="Georgia, serif" font-size="26" fill="#e36a12">{escape labels.tessitureTitle}</text>"""
  add $"""  <rect x="{inv left}" y="{inv pianoTop}" width="{inv plotWidth}" height="{inv pianoHeight}" fill="#d9d3c7" stroke="#8d877c"/>"""
  for midi in midiMin..midiMax do
    let pitch = midi % 12
    let black = pitch = 1 || pitch = 3 || pitch = 6 || pitch = 8 || pitch = 10
    if not black then
      let x = xOf midi
      let w = xOf (midi + 1) - x
      add $"""  <rect x="{inv x}" y="{inv pianoTop}" width="{inv w}" height="{inv pianoHeight}" fill="#f7f1c8" stroke="#b7b09f" stroke-width="0.6"/>"""
  for midi in midiMin..midiMax do
    let pitch = midi % 12
    let black = pitch = 1 || pitch = 3 || pitch = 6 || pitch = 8 || pitch = 10
    if black then
      let x = xOf midi
      let w = xOf (midi + 1) - x
      add $"""  <rect x="{inv (x + w * 0.18)}" y="{inv pianoTop}" width="{inv (w * 0.64)}" height="{inv (pianoHeight * 0.62)}" fill="#3a3a3a"/>"""
  for midi in midiMin..midiMax do
    if midi % 12 = 0 then
      let x = xOf midi + (xOf (midi + 1) - xOf midi) / 2.0
      add $"""  <text x="{inv x}" y="{inv (pianoTop + pianoHeight + 14.0)}" text-anchor="middle" font-family="ui-sans-serif, sans-serif" font-size="11" fill="#333">{noteName midi}</text>"""
  add """  <defs>"""
  add """    <pattern id="real-hatch" width="7" height="7" patternUnits="userSpaceOnUse" patternTransform="rotate(35)">"""
  add """      <rect width="7" height="7" fill="#f0c2b0"/>"""
  add """      <line x1="0" y1="0" x2="0" y2="7" stroke="#c45c26" stroke-width="2"/>"""
  add """    </pattern>"""
  add """  </defs>"""
  rows
  |> Array.iteri (fun index category ->
    let y = rowTop + float index * rowHeight
    let colour = categoryColour category.name allSirens
    let members = sirensOf category.name allSirens
    let ids = members |> Array.map _.id |> String.concat " – "
    let realX, realW = bar (category.realNoteMin, category.realNoteMax)
    let softX, softW = bar (category.noteMinClipped, category.noteMaxClipped)
    add $"""  <text x="16" y="{inv (y + 22.0)}" font-family="ui-sans-serif, sans-serif" font-size="13" font-weight="700" fill="#333">{escape ids}</text>"""
    add $"""  <text x="16" y="{inv (y + 38.0)}" font-family="ui-sans-serif, sans-serif" font-size="11" fill="#666">{escape (labels.categoryName category.name)}</text>"""
    add $"""  <rect x="{inv realX}" y="{inv (y + 8.0)}" width="{inv realW}" height="28" rx="4" fill="url(#real-hatch)" opacity="0.95"/>"""
    add $"""  <rect x="{inv softX}" y="{inv (y + 12.0)}" width="{inv softW}" height="20" rx="3" fill="{colour}"/>"""
    add $"""  <text x="{inv (realX - 4.0)}" y="{inv (y + 27.0)}" text-anchor="end" font-family="ui-sans-serif, sans-serif" font-size="11" fill="#4a2a1c">{noteName category.realNoteMin}</text>"""
    add $"""  <text x="{inv (realX + realW + 4.0)}" y="{inv (y + 27.0)}" font-family="ui-sans-serif, sans-serif" font-size="11" fill="#4a2a1c">{noteName category.realNoteMax}</text>"""
    add $"""  <text x="{inv (softX + 6.0)}" y="{inv (y + 26.0)}" font-family="ui-sans-serif, sans-serif" font-size="11" fill="#1d1d1d">{noteName category.noteMinClipped}</text>"""
    add $"""  <text x="{inv (softX + softW - 6.0)}" y="{inv (y + 26.0)}" text-anchor="end" font-family="ui-sans-serif, sans-serif" font-size="11" fill="#1d1d1d">{noteName category.noteMaxClipped}</text>"""
    members
    |> Array.iteri (fun dot siren ->
      let cx = softX + softW * 0.55 + float dot * 14.0
      add $"""  <circle cx="{inv cx}" cy="{inv (y + 22.0)}" r="6" fill="{siren.colour}" stroke="#222" stroke-width="1"/>"""))
  let legendY = rowTop + float rows.Length * rowHeight + 18.0
  add $"""  <rect x="{inv left}" y="{inv legendY}" width="28" height="14" fill="url(#real-hatch)"/>"""
  add $"""  <text x="{inv (left + 36.0)}" y="{inv (legendY + 12.0)}" font-family="ui-sans-serif, sans-serif" font-size="13" fill="#333">{escape labels.realRange}</text>"""
  add $"""  <rect x="{inv (left + 190.0)}" y="{inv legendY}" width="28" height="14" fill="#c45c26"/>"""
  add $"""  <text x="{inv (left + 226.0)}" y="{inv (legendY + 12.0)}" font-family="ui-sans-serif, sans-serif" font-size="13" fill="#333">{escape labels.softwareRange}</text>"""
  add "</svg>"
  sb.ToString()

let responsePanel
  labels
  (allSirens: Siren array)
  (allResponses: Response array)
  (sirenIds: string array)
  (intervals: (int * int) array)
  originX
  originY
  panelWidth
  panelHeight
  yMax
  =
  let sb = StringBuilder()
  let add (line: string) = sb.AppendLine line |> ignore
  let tableLeft = originX + 12.0
  let tableTop = originY + 28.0
  let nameWidth = 62.0
  let colWidth = 58.0
  let rowHeight = 22.0
  let tableWidth = nameWidth + float intervals.Length * colWidth
  add $"""  <rect x="{inv originX}" y="{inv originY}" width="{inv panelWidth}" height="{inv panelHeight}" rx="10" fill="#f7f3ea" stroke="#cfc6b6"/>"""
  add $"""  <text x="{inv tableLeft}" y="{inv (tableTop - 8.0)}" font-family="ui-sans-serif, sans-serif" font-size="12" font-weight="700" fill="#333">{escape labels.timeMs}</text>"""
  add $"""  <rect x="{inv tableLeft}" y="{inv tableTop}" width="{inv tableWidth}" height="{inv rowHeight}" fill="#e7e0d2"/>"""
  intervals
  |> Array.iteri (fun index (fromMidi, toMidi) ->
    let x = tableLeft + nameWidth + float index * colWidth
    add $"""  <text x="{inv (x + colWidth / 2.0)}" y="{inv (tableTop + 15.0)}" text-anchor="middle" font-family="ui-sans-serif, sans-serif" font-size="11" fill="#333">{intervalLabel fromMidi toMidi}</text>""")
  sirenIds
  |> Array.iteri (fun row sirenId ->
    let siren = allSirens |> Array.find (fun item -> item.id = sirenId)
    let y = tableTop + float (row + 1) * rowHeight
    add $"""  <rect x="{inv tableLeft}" y="{inv y}" width="{inv tableWidth}" height="{inv rowHeight}" fill="{if row % 2 = 0 then "#fffdf8" else "#f3eee4"}"/>"""
    add $"""  <circle cx="{inv (tableLeft + 12.0)}" cy="{inv (y + 11.0)}" r="6" fill="{siren.colour}" stroke="#222" stroke-width="0.8"/>"""
    add $"""  <text x="{inv (tableLeft + 24.0)}" y="{inv (y + 15.0)}" font-family="ui-sans-serif, sans-serif" font-size="12" fill="#222">{sirenId}</text>"""
    intervals
    |> Array.iteri (fun index (fromMidi, toMidi) ->
      let value =
        allResponses
        |> Array.tryFind (fun item -> item.siren = sirenId && item.fromMidi = fromMidi && item.toMidi = toMidi)
        |> Option.map (fun item -> string item.ms)
        |> Option.defaultValue ""
      let x = tableLeft + nameWidth + float index * colWidth
      add $"""  <text x="{inv (x + colWidth / 2.0)}" y="{inv (y + 15.0)}" text-anchor="middle" font-family="ui-sans-serif, sans-serif" font-size="12" fill="#222">{value}</text>"""))
  let chartLeft = originX + 36.0
  let chartTop = tableTop + float (sirenIds.Length + 1) * rowHeight + 28.0
  let chartWidth = panelWidth - 58.0
  let chartHeight = originY + panelHeight - chartTop - 36.0
  add $"""  <rect x="{inv chartLeft}" y="{inv chartTop}" width="{inv chartWidth}" height="{inv chartHeight}" fill="#6f6f6f"/>"""
  let ticks =
    if yMax >= 1000 then [| 0; 400; 800; 1200 |]
    else [| 0; 100; 200; 300; 400 |]
  for value in ticks do
    let y = chartTop + chartHeight - float value / float yMax * chartHeight
    add $"""  <line x1="{inv chartLeft}" y1="{inv y}" x2="{inv (chartLeft + chartWidth)}" y2="{inv y}" stroke="#9a9a9a" stroke-width="0.8"/>"""
    add $"""  <text x="{inv (chartLeft - 6.0)}" y="{inv (y + 4.0)}" text-anchor="end" font-family="ui-sans-serif, sans-serif" font-size="10" fill="#333">{value}</text>"""
  intervals
  |> Array.iteri (fun index (fromMidi, toMidi) ->
    let x = chartLeft + (float index + 0.5) / float intervals.Length * chartWidth
    add $"""  <line x1="{inv x}" y1="{inv chartTop}" x2="{inv x}" y2="{inv (chartTop + chartHeight)}" stroke="#9a9a9a" stroke-width="0.8"/>"""
    add $"""  <text x="{inv x}" y="{inv (chartTop + chartHeight + 16.0)}" text-anchor="middle" font-family="ui-sans-serif, sans-serif" font-size="10" fill="#333">{intervalLabel fromMidi toMidi}</text>""")
  sirenIds
  |> Array.iter (fun sirenId ->
    let siren = allSirens |> Array.find (fun item -> item.id = sirenId)
    let points =
      intervals
      |> Array.mapi (fun index (fromMidi, toMidi) ->
        allResponses
        |> Array.tryFind (fun item -> item.siren = sirenId && item.fromMidi = fromMidi && item.toMidi = toMidi)
        |> Option.map (fun item ->
          let x = chartLeft + (float index + 0.5) / float intervals.Length * chartWidth
          let y = chartTop + chartHeight - float item.ms / float yMax * chartHeight
          inv x + "," + inv y))
      |> Array.choose id
    if points.Length > 1 then
      let dash = if sirenId = "S2" || sirenId = "S6" then """ stroke-dasharray="6 4" """ else " "
      add $"""  <polyline fill="none" stroke="{siren.colour}" stroke-width="2.4"{dash}points="{String.concat " " points}"/>"""
    points
    |> Array.iter (fun point ->
      let parts = point.Split(',')
      add $"""  <circle cx="{parts[0]}" cy="{parts[1]}" r="3.2" fill="{siren.colour}" stroke="#222" stroke-width="0.6"/>"""))
  sb.ToString()

let responseSvg labels allSirens allResponses =
  let width = 980.0
  let height = 520.0
  let lowIntervals = [| 12, 24; 12, 36; 12, 48; 12, 60; 12, 72 |]
  let highIntervals = [| 36, 48; 36, 60; 36, 72; 36, 79 |]
  let sb = StringBuilder()
  sb.AppendLine($"""<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 {inv width} {inv height}" role="img" aria-label="{escape labels.responseTitle}">""") |> ignore
  sb.AppendLine("""  <rect width="100%" height="100%" fill="#f4efe4"/>""") |> ignore
  sb.AppendLine($"""  <text x="{inv (width / 2.0)}" y="32" text-anchor="middle" font-family="Georgia, serif" font-size="26" fill="#e36a12">{escape labels.responseTitle}</text>""") |> ignore
  sb.Append(responsePanel labels allSirens allResponses [| "S1"; "S2"; "S3"; "S4" |] lowIntervals 16.0 48.0 468.0 452.0 1200) |> ignore
  sb.Append(responsePanel labels allSirens allResponses [| "S5"; "S6"; "S7" |] highIntervals 496.0 48.0 468.0 452.0 400) |> ignore
  sb.AppendLine("</svg>") |> ignore
  sb.ToString()

let sirenById id (allSirens: Siren array) =
  allSirens
  |> Array.find (fun siren -> siren.id = id)

let relativeLuminance (colour: string) =
  let hex = colour.TrimStart('#')
  let channel offset =
    let value = Convert.ToInt32(hex.Substring(offset, 2), 16) |> float
    let scaled = value / 255.0
    if scaled <= 0.04045 then scaled / 12.92
    else ((scaled + 0.055) / 1.055) ** 2.4
  0.2126 * channel 0 + 0.7152 * channel 2 + 0.0722 * channel 4

let labelInk colour =
  if relativeLuminance colour > 0.35 then "#1a1a1a" else "#ffffff"

type PhotoLabel =
  { x      : float
    y      : float
    width  : float
    height : float
    text   : string
    ids    : string list }

let frenchPhotoLabels =
  [ { x = 18.0; y = 24.0; width = 230.0; height = 36.0; text = "Sirène Alto (S1)"; ids = [ "S1" ] }
    { x = 454.0; y = 23.0; width = 268.0; height = 37.0; text = "Sirène Piccolo (S7)"; ids = [ "S7" ] }
    { x = 8.0; y = 515.0; width = 246.0; height = 37.0; text = "Sirène Ténor (S4)"; ids = [ "S4" ] }
    { x = 641.0; y = 463.0; width = 350.0; height = 37.0; text = "Sirènes Soprano (S5 & S6)"; ids = [ "S5"; "S6" ] }
    { x = 1333.0; y = 412.0; width = 254.0; height = 39.0; text = "Sirène Basse (S3)"; ids = [ "S3" ] }
    { x = 1222.0; y = 515.0; width = 226.0; height = 37.0; text = "Sirène Alto (S2)"; ids = [ "S2" ] } ]

let englishPhotoLabels =
  [ { x = 18.0; y = 24.0; width = 230.0; height = 36.0; text = "Alto siren (S1)"; ids = [ "S1" ] }
    { x = 454.0; y = 23.0; width = 268.0; height = 37.0; text = "Piccolo siren (S7)"; ids = [ "S7" ] }
    { x = 8.0; y = 515.0; width = 246.0; height = 37.0; text = "Tenor siren (S4)"; ids = [ "S4" ] }
    { x = 641.0; y = 463.0; width = 350.0; height = 37.0; text = "Soprano sirens (S5 & S6)"; ids = [ "S5"; "S6" ] }
    { x = 1333.0; y = 412.0; width = 254.0; height = 39.0; text = "Bass siren (S3)"; ids = [ "S3" ] }
    { x = 1222.0; y = 515.0; width = 226.0; height = 37.0; text = "Alto siren (S2)"; ids = [ "S2" ] } ]

let photoLabelSvg allSirens (label: PhotoLabel) =
  let colours = label.ids |> List.map (fun id -> (sirenById id allSirens).colour)
  let fills =
    match colours with
    | [ colour ] ->
      $"""    <rect x="{inv label.x}" y="{inv label.y}" width="{inv label.width}" height="{inv label.height}" rx="2" fill="{colour}"/>"""
    | left :: right :: _ ->
      let mid = label.x + label.width / 2.0
      $"""    <rect x="{inv label.x}" y="{inv label.y}" width="{inv (label.width / 2.0)}" height="{inv label.height}" fill="{left}"/>
    <rect x="{inv mid}" y="{inv label.y}" width="{inv (label.width / 2.0)}" height="{inv label.height}" fill="{right}"/>"""
    | [] -> ""
  let ink =
    match colours with
    | [ colour ] -> labelInk colour
    | _ -> "#ffffff"
  let stroke =
    match colours with
    | [ _ ] -> ""
    | _ -> """ stroke="#1a1a1a" stroke-width="3" paint-order="stroke" """
  let tx = label.x + label.width / 2.0
  let ty = label.y + label.height / 2.0 + 7.0
  $"""  <g>
{fills}
    <rect x="{inv label.x}" y="{inv label.y}" width="{inv label.width}" height="{inv label.height}" rx="2" fill="none" stroke="#ffffff" stroke-width="1.6"/>
    <text x="{inv tx}" y="{inv ty}" text-anchor="middle" font-family="ui-sans-serif, sans-serif" font-size="22" font-weight="600" fill="{ink}"{stroke}>{escape label.text}</text>
  </g>"""

let orchestraPhotoSvg labels allSirens =
  let width = 1594.0
  let height = 589.0
  let sb = StringBuilder()
  sb.AppendLine($"""<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 {inv width} {inv height}" role="img" aria-label="Orchestre des sirènes, étiquettes colorées">""") |> ignore
  sb.AppendLine("""  <image href="orchestre-labels.jpg" x="0" y="0" width="1594" height="589"/>""") |> ignore
  labels |> List.iter (fun label -> sb.AppendLine(photoLabelSvg allSirens label) |> ignore)
  sb.AppendLine("</svg>") |> ignore
  sb.ToString()

let write () =
  let allSirens = sirens ()
  let allCategories = categories ()
  let allResponses = responses ()
  writeIfChanged (Path.Combine(chartDir, "tessiture.svg")) (tessitureSvg french allSirens allCategories)
  writeIfChanged (Path.Combine(chartDir, "reponse.svg")) (responseSvg french allSirens allResponses)
  writeIfChanged (Path.Combine(chartDir, "tessiture.en.svg")) (tessitureSvg english allSirens allCategories)
  writeIfChanged (Path.Combine(chartDir, "reponse.en.svg")) (responseSvg english allSirens allResponses)
  writeIfChanged (Path.Combine(chartDir, "orchestre-labels.svg")) (orchestraPhotoSvg frenchPhotoLabels allSirens)
  writeIfChanged (Path.Combine(chartDir, "orchestre-labels.en.svg")) (orchestraPhotoSvg englishPhotoLabels allSirens)
