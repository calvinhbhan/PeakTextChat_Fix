# PeakTextChat_Fix

An unofficial add-on for [PeakTextChat](https://github.com/borealityy/PeakTextChat) by borealityy. It fixes Korean characters that show up as empty squares (□) in chat.

[PeakTextChat](https://github.com/borealityy/PeakTextChat)(제작: borealityy)에서 일부 한글이 □로 나오는 문제를 고치는 비공식 보조 모드입니다.

## 한국어

- 게임 폰트에 없는 글자만 윈도우 기본 폰트(맑은 고딕)로 대신 표시합니다.
- PeakTextChat이 필요합니다. 모드 관리자로 설치하면 함께 설치됩니다.
- **각자 자기 화면에만 적용됩니다.** 한글이 깨져 보이는 사람이 설치해야 합니다.
- 다른 폰트를 쓰려면 `.ttf` 또는 `.otf` 파일을 `PeakTextChat_Fix.dll`과 같은 폴더에 넣고 게임을 다시 켜세요.
- 문제가 있으면 `BepInEx/LogOutput.log` 파일과 함께 GitHub Issues에 남겨 주세요.

## English

- Only characters missing from the game font are drawn with a Windows Korean font (Malgun Gothic).
- Requires PeakTextChat. Mod managers install it automatically.
- **Client-side.** Everyone who sees squares needs to install it.
- To use another font, put a `.ttf` or `.otf` file next to `PeakTextChat_Fix.dll` and restart the game.

## Build

Every push to `main` is built by GitHub Actions. When `version_number` in `manifest.json` is new, a release with a Thunderstore-ready zip is published. Change `Version` in `src/Plugin.cs` to match.

## License

MIT. This repository contains no PeakTextChat code and no font files.
