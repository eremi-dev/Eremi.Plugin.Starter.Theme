# 🖼️ Theme glyphs

Put your own SVG icons here and point to them from `../theme.json`:

```jsonc
"icons": { "eye": "glyphs/eye.svg" }
```

- Paths are **relative to `theme.json`** and may not leave its folder. A path that points outside is rejected with a
  message — a theme travels between computers, and a colour scheme has no business reading other files.
- Icons do **not** travel when a theme is pushed to a workspace: only the file's contents are sent, and these paths
  exist on the computer that made the theme. Colours and measurements do travel.
- Only add icons whose licence allows passing them on, and note that licence here.
