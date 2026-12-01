# LUMOS-Design-Mosaic

Live-tile **Mosaic** design pack for [LUMOS](https://github.com/Open-System-Query/lumos) and [LUMUI](https://github.com/open-system-query/lumui), spanning smartphone and widescreen desktop modes.

[![License: GPL-3.0-only](https://img.shields.io/badge/License-GPL--3.0--only-blue.svg)](LICENSE)

<p>
  <img src="docs/media/mosaic-hero.png" alt="Mosaic design pack across Start, App List, and Quick Actions" width="100%" />
</p>

---

## Overview

**Mosaic** pairs bold typography, full-bleed surfaces, and live tiles powered by LUMUI's shared live-card data. It includes a 20-color accent palette and registers its own personalization options dynamically in **Settings → Theme → Personalization**.

<p>
  <img src="docs/media/mosaic-desktop.png" alt="Mosaic widescreen desktop workspace" width="100%" />
</p>

---

## Using or Extending Mosaic

- **Switch live:** Open **Settings → Theme → Presentation** in LUMOS and choose **Mosaic**, or mix individual Mosaic components (such as Home screen, App drawer, Notification shade, or Lock screen) with any other design pack.
- **Create a custom variant:** Copy [Packs/mosaic.presentation.json](Packs/mosaic.presentation.json), adjust any of the 14 component slots or `accentPalette` entries, and place it in `/data/lumos/presentations/` on your device (or import it into [LUMOS-Companion](https://github.com/Open-System-Query/lumos-companion)).

## Building

```sh
dotnet build LUMOS-Design-Mosaic.slnx -c Release
```

## Related Repositories

- **[LUMOS](https://github.com/Open-System-Query/lumos):** Core mobile operating system.
- **[LUMUI](https://github.com/open-system-query/lumui):** General-purpose semantic UI framework.
- **[LUMOS-Design-Aura](https://github.com/Open-System-Query/lumos-design-aura):** Aura presentation pack.
- **[LUMOS-Companion](https://github.com/Open-System-Query/lumos-companion):** Cross-platform desktop companion window.

## License

GPL-3.0-only. See [LICENSE](LICENSE).
