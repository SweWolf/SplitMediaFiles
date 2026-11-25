# Split Media Files

A clean Windows desktop application that splits an audio or video file into one or more output files — trim a range, cut into equal-length chunks, or divide into an exact number of pieces.

---

## Features

- **Browse, drag & drop, or pass as an argument** — pick the Media File via the browse button, drag a file from Windows Explorer onto the textbox or anywhere in the Input group box, or launch the app with a file path as a command-line argument
- **Length display** — once a Media File is picked, its duration is shown next to it (e.g. `Length: 1:48:12`, `Length: 3:48`, `Length: 59 s`)
- **Trim a range** — optionally limit the split to a Start at/End at window instead of using the complete file, with optional fade in/out
- **Split into segments** — choose either:
  - a fixed **length per segment** (`h:mm:ss`, `m:ss`, or plain/fractional seconds — dot or comma decimal), with any remainder going into the last segment, or
  - a fixed **number of segments**, each as close to equal length as possible (rounded to whole seconds)
- **Fades stay at the true edges** — when segmenting, fade in only applies to the very start of the first segment and fade out only to the very end of the last one, so internal cuts stay clean
- **Flexible output naming** — a `?` or `#` run in the output filename (e.g. `Output??`) is replaced with a zero-padded segment number (`Output01`, `Output02`, …); without a placeholder, files are named `Output - part1`, `Output - part2`, …
- **Output folder is optional** — leave it blank to save alongside the input file, or pick a different one
- **Output File Type dropdown** — lists every supported output format; picking one sets the Output File Name's extension. Typing your own extension directly into the name always wins over the dropdown
- **Audio and video support** — split audio into audio, video into video, or extract just the audio from a video file by giving the output an audio extension; converting an audio file into a video is intentionally not supported
- **Auto-create the output folder** — if the destination folder (or any of its parent folders) doesn't exist yet, you're asked whether to create it before the split starts
- **Live progress bar** — shows overall progress across all segments as a percentage with an estimated time remaining
- **Cancel at any time** — cancelling deletes the segment currently being written; already-completed segments are kept
- **Overwrite protection** — if any output file already exists, a confirmation dialog appears before overwriting
- **Post-split shortcuts** — after splitting, three buttons appear: **Open File** (play the first output file), **Open Folder** (open Explorer with it selected), and **Open Log File** (view the FFmpeg output log)
- **Create Shortcut** — easily add the app to your Desktop, Start Menu, or Send To menu via Setup → Create Shortcut

---

## Requirements

- **Windows 10 / 11**
- **.NET 10 Runtime** ([download](https://dotnet.microsoft.com/download))
- **FFmpeg** — place `ffmpeg.exe` (and `ffprobe.exe`) next to the application, or install it anywhere on your system PATH
  ([download FFmpeg](https://ffmpeg.org/download.html))

### Supported formats

| Audio | Video |
|---|---|
| `.mp3` `.wav` `.aac` `.m4a` `.flac` `.ogg` `.opus` `.wma` | `.mp4` `.m4v` `.mov` `.mkv` `.avi` `.webm` `.flv` `.wmv`, `.rm` `.rmvb` (input only) |

`.rm`/`.rmvb` (RealMedia) can only be used as the input file — FFmpeg can decode old RealVideo/RealAudio content, but it has no encoder for writing new RealMedia files, so they can't be picked as an output format.

---

## Usage

1. Select or type the path to a **Media File**
2. Optionally uncheck **Use the Complete File** to trim a Start at/End at range (with optional fade in/out)
3. Optionally check **Split into segments** and choose a **Length** or a **Number of Segments**
4. Confirm the **Output File Name** (auto-filled from the input, but can be changed — use `?`/`#` for custom segment numbering) and **Output File Type**; optionally set an **Output Folder** (blank = same folder as the input file)
5. Click **Split**

### Command-line

You can pass a media file directly as an argument, for example via a shortcut or the Send To menu:

```
SplitMediaFiles.exe "C:\Videos\MyClip.mp4"
```

The application will open with that file pre-loaded as the Media File.

---

## Built With

- [.NET 10 / Windows Forms](https://dotnet.microsoft.com/)
- [FFmpeg](https://ffmpeg.org/) — media splitting/conversion engine

---

## License

To be decided at first public release.

## Support

All of my software is completely free to use. If this application is useful to you and you would like to support future updates, you can [buy me a coffee on Ko-fi](https://ko-fi.com/swewolfsoftware). No pressure at all!

[![Ko-fi](https://img.shields.io/badge/Ko--fi-Buy%20me%20a%20coffee-ff5e5b?logo=ko-fi&logoColor=white)](https://ko-fi.com/swewolfsoftware)

---

*Developed by [SweWolf](https://github.com/SweWolf)*
