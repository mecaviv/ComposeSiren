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
      NavbarSection("Guide", "guide", "/guide/getting-started/")
      NavbarLink("Releases", "https://github.com/mecaviv/ComposeSiren/releases")
    ]
  |> Theme.navbarEnd
    [
      NavbarDynamicWidget Search.trigger
      NavbarIcon("GitHub", "https://github.com/mecaviv/ComposeSiren", Icons.github)
    ]
  |> Theme.css (File.ReadAllText(Path.Combine(__SOURCE_DIRECTORY__, "landing.css")))
  |> Theme.editUrl "https://github.com/mecaviv/ComposeSiren/edit/master/docs"
  |> Theme.footer (Html.p [ Html.text "ComposeSiren · GPL-3.0 · Built with Nacara" ])

let site =
  Site.create "ComposeSiren"
  |> Site.baseUrl baseUrl
  |> Site.origin origin
  |> Site.output "output"
  // the plugin screenshots the README shows, served at the site root
  |> Site.staticFiles "../Doc/pics"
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
let main argv = Nacara.run site argv
