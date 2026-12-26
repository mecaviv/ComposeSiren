module Docs.Site

open System.IO
open Feliz.ViewEngine
open Nacara.Core
open Nacara.Plugins
open Nacara.Theme

let origin, baseUrl =
  let lines =
    File.ReadAllLines(Path.Combine(__SOURCE_DIRECTORY__, "site-root.txt"))
    |> Array.map (fun line -> line.Trim())
    |> Array.filter (fun line -> line <> "")
  lines.[0], lines.[1]

let theme =
  Theme.defaults
  |> Theme.navbar
    [
      NavbarSection("Composition method", "methode", "/methode/")
      NavbarLink("Releases", "https://github.com/mecaviv/ComposeSiren/releases")
    ]
  |> Theme.menu
    "methode"
    [
      Menu.page "content/methode/index.md"
      Menu.section
        "The orchestra"
        [
          Menu.page "content/methode/fonctionnement.md"
          Menu.page "content/methode/orchestre.md"
          Menu.page "content/methode/tessiture.md"
          Menu.page "content/methode/controleurs.md"
        ]
      Menu.section
        "Tools"
        [
          Menu.page "content/methode/live.md"
          Menu.page "content/methode/musescore.md"
          Menu.page "content/methode/siren-orchestra.md"
        ]
      Menu.section "Method" [ Menu.page "content/methode/ghostnotes.md" ]
      Menu.section "Company" [ Menu.page "content/methode/compagnie.md" ]
    ]
  |> Theme.navbarEnd
    [
      NavbarDynamicWidget Search.trigger
      NavbarLocalePicker
      NavbarIcon("GitHub", "https://github.com/mecaviv/ComposeSiren", Icons.github)
    ]
  |> Theme.css (File.ReadAllText(Path.Combine(__SOURCE_DIRECTORY__, "landing.css")))
  |> Theme.editUrl "https://github.com/mecaviv/ComposeSiren/edit/master/docs"
  |> Theme.footer (
    Html.p [
      Html.a [ prop.href (baseUrl + "guide/getting-started/"); prop.text "Developer Guide" ]
      Html.text " · ComposeSiren · GPL-3.0"
    ]
  )

let site =
  Site.create "ComposeSiren"
  |> Site.baseUrl baseUrl
  |> Site.origin origin
  |> Site.locales
    [
      Locale.root "en" |> Locale.withLabel "English"
      Locale.other "fr" |> Locale.withLabel "Français"
    ]
  |> Site.output "output"
  // the plugin screenshots the README shows, served at the site root
  |> Site.staticFiles "../Doc/pics"
  |> Site.script "static/locale.js"
  |> Markdown.register
  |> TreeSitter.register
  |> Search.register
  |> Sitemap.register
  |> LightningCss.register
  |> Esbuild.register
  |> Nuglify.minifyHtml
  |> GitHubPages.register
  |> Theme.register theme
  |> Site.collection (Theme.docs theme "content")

[<EntryPoint>]
let main argv =
  Charts.write ()
  GhostFigures.write ()
  Nacara.run site argv
