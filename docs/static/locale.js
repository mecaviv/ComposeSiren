(() => {
  const french = document.documentElement.lang === "fr";
  const base = "/ComposeSiren";
  const prefix = french ? `${base}/fr` : base;

  const rewrite = (anchor) => {
    const href = anchor.getAttribute("href");
    if (!href) return;
    if (href === `${base}/` || href === base) {
      anchor.setAttribute("href", `${prefix}/`);
      return;
    }
    if (href.startsWith(`${base}/guide/`)) {
      anchor.setAttribute("href", href.replace(`${base}/guide/`, `${prefix}/guide/`));
    }
    if (href.startsWith(`${base}/methode/`)) {
      anchor.setAttribute("href", href.replace(`${base}/methode/`, `${prefix}/methode/`));
    }
  };

  document
    .querySelectorAll(".nacara-navbar__brand, .nacara-navbar__link, .nacara-sidebar a, .nacara-page-nav a, .nacara-footer a")
    .forEach(rewrite);

  document.querySelectorAll("a[href]").forEach((anchor) => {
    const href = anchor.getAttribute("href");
    if (!href || href.startsWith("#") || href.startsWith("mailto:") || href.startsWith("tel:")) return;
    try {
      const url = new URL(href, location.href);
      if (url.origin !== location.origin) {
        anchor.setAttribute("target", "_blank");
        anchor.setAttribute("rel", "noopener noreferrer");
      }
    } catch {
      // Ignore malformed hrefs; the browser will handle them as usual.
    }
  });

  if (!french) return;

  const labels = {
    "Developer Guide": "Guide développeur",
    "Composition method": "Méthode de composition",
    "The orchestra": "L'orchestre",
    Tools: "Outils",
    Method: "Méthode",
    Company: "Compagnie",
    Search: "Rechercher",
    Next: "Suivant",
    Previous: "Précédent",
    "On this page": "Sur cette page",
    "Edit this page": "Modifier cette page",
    "Skip to content": "Aller au contenu",
    "Open the menu": "Ouvrir le menu",
    "Colour scheme": "Thème",
    Light: "Clair",
    Dark: "Sombre",
    System: "Système",
  };

  const translate = (value) => labels[value] || value;
  const frenchTitles = {
    [`${prefix}/methode/`]: "Méthode de composition",
    [`${prefix}/methode/fonctionnement/`]: "Principe et fonctionnement d'une sirène",
    [`${prefix}/methode/orchestre/`]: "Présentation de l'orchestre",
    [`${prefix}/methode/tessiture/`]: "Tessiture et temps de réponse",
    [`${prefix}/methode/controleurs/`]: "Contrôleurs et répertoire",
    [`${prefix}/methode/live/`]: "OneSiren dans Live",
    [`${prefix}/methode/musescore/`]: "OneSiren dans MuseScore",
    [`${prefix}/methode/siren-orchestra/`]: "Siren Orchestra",
    [`${prefix}/methode/ghostnotes/`]: "Utilisation des ghost notes",
    [`${prefix}/methode/compagnie/`]: "Mécanique Vivante",
  };

  document.querySelectorAll(".nacara-navbar__link, .nacara-sidebar__sections a, .nacara-sidebar__title, .nacara-footer a, .nacara-skip-link, .nacara-page-nav__label, .nacara-toc__title").forEach((node) => {
    node.textContent = translate(node.textContent.trim());
  });

  document.querySelectorAll(".nacara-sidebar__list a, .nacara-page-nav a").forEach((anchor) => {
    const title = frenchTitles[anchor.getAttribute("href")];
    if (!title) return;
    const label = anchor.querySelector("span:last-child") || anchor;
    label.textContent = title;
  });

  const searchTrigger = document.querySelector(".nacara-search__trigger");
  if (searchTrigger) {
    const search = searchTrigger.querySelector("span");
    if (search) search.textContent = translate(search.textContent.trim());
    const label = searchTrigger.getAttribute("aria-label");
    if (label) searchTrigger.setAttribute("aria-label", translate(label));
  }

  const edit = document.querySelector(".nacara-edit-link span:last-child");
  if (edit) edit.textContent = " " + translate(edit.textContent.trim());

  const menu = document.querySelector("[data-nacara-menu-toggle]");
  if (menu) menu.setAttribute("aria-label", translate(menu.getAttribute("aria-label") || ""));

  const theme = document.querySelector(".nacara-theme-select");
  if (theme) {
    theme.setAttribute("aria-label", translate(theme.getAttribute("aria-label") || ""));
    [...theme.options].forEach((option) => {
      option.textContent = translate(option.textContent.trim());
    });
  }
})();
