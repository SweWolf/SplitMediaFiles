# Split Media Files

A Windows desktop application that cuts an audio or video file into pieces. Keep only a part of a file, cut a section out of the middle, or split the file into several files: of equal length, a given number of pieces, at times you choose, or at the scene changes of a video.

![The Split Media Files main window, with a video file chosen and Split into Segments checked](Assets/Screenshot.png)

---

## Features

- **Browse, drag and drop, or pass as an argument**: pick the **Media File** with the browse button, drag a file from File Explorer onto the field or anywhere in the **Input** area, or start the app with a file path as an argument (for example from the Send To menu)
- **Length display**: once a file is picked, its duration is shown next to it (for example `Length: 1:48:12`, `Length: 3:48` or `Length: 59 s`)
- **Trim to a Range**: use only a part of the file, with optional fade in and fade out
- **Remove a Range**: cut a section out of the middle; the part before it and the part after it are joined into one new file, with optional fades at the cut
- **Split into Segments**: choose how to cut:
  - **Length**: every file has a fixed length (`h:mm:ss`, `m:ss` or seconds), with the remainder in the last file
  - **Number of Segments**: a fixed number of files, each as close to equal length as possible
  - **Scene Detect**: cut a video where the scene changes (needs the free [PySceneDetect](https://www.scenedetect.com)), with an optional window where you can check and edit the scenes before the file is cut
  - **Split at Timestamps**: type the times where the file is cut, for example `1:30; 4:00; 7:15` or `25%; 50%; 75%`
- **Flexible time input**: times can be written as seconds, `m:ss`, `h:mm:ss` or a percentage of the file's length (dot or comma as the decimal sign)
- **Fades stay at the true edges**: when splitting, the fade in only applies to the very start of the first file and the fade out only to the very end of the last one, so the cuts in between stay clean
- **Flexible output naming**: a `?` or `#` run in the output name (for example `Output??`) is replaced with a zero-padded number (`Output01`, `Output02`, ...); without one, the files are named `Output - part1`, `Output - part2`, ...
- **Overwrite Existing File**: let the result replace the original, for example to trim a recording in place. It is done safely: the new file is made in a `_new` folder and the original is moved to an `_old` folder, so nothing is lost
- **Audio and video**: split audio into audio, video into video, or save only the sound of a video by choosing an audio output type. The **Output File Type** list sets the extension of the output name
- **Optional output folder**: leave it empty to save next to the original, or choose another one
- **Safety checks** before the work starts: offers to create a missing output folder, asks before overwriting an existing file, and catches names that are not allowed in Windows file names
- **Live progress bar** with estimated remaining time, and **Cancel** at any time (the file being written is deleted; finished files are kept)
- **After splitting**: **Open File**, **Open Folder** and **Open Log File** buttons, and a sound or message when it is finished. If SweWolf Media Player or SweWolf File Explorer is found next to the app, they are used for **Open File** and **Open Folder**
- **Settings** (**Tools > Settings**): check for a new version at startup, default output folder, PySceneDetect location, what happens when a split is finished (sound or message), audio quality, and where the original goes when you overwrite it
- **Create Shortcut** (**Tools > Create Shortcut...**): add the app to your Desktop, Start Menu or Send To menu
- **Keyboard shortcuts**, for example Ctrl+E to start
- **Help** (**Help > Split Media Files Help**, F1): a complete user guide
- **Log files** for every run, opened with **Open Log File**
- **Update check**: a green **New Version Available** item appears in the menu bar when a newer version is on GitHub (can be turned off in Settings)

---

## Requirements

- **Windows 10 / 11**
- **.NET 10 Desktop Runtime** ([download](https://dotnet.microsoft.com/download)), only for the small download; the standalone EXE includes it
- **FFmpeg**: place `ffmpeg.exe` (and `ffprobe.exe`) next to the application, or install it so that it is on the system PATH (`C:\Program Files\FFmpeg\bin` is also checked)  
  ([download FFmpeg](https://ffmpeg.org/download.html))
- **PySceneDetect**, only for **Scene Detect** ([download](https://www.scenedetect.com))

### Supported Formats

| Audio | Video |
|---|---|
| `.mp3` `.wav` `.aac` `.m4a` `.flac` `.ogg` `.opus` `.wma` | `.mp4` `.m4v` `.mov` `.mkv` `.avi` `.webm` `.flv` `.wmv`, `.rm` `.rmvb` (input only) |

`.rm` and `.rmvb` (RealMedia) can only be used as the input file: FFmpeg can read old RealVideo and RealAudio content, but it has no encoder for writing new RealMedia files.

The new files are always encoded again, so that the cuts are exact and the fades work.

---

## Usage

1. Choose or drag in a **Media File**
2. Optionally check **Trim to a Range** or **Remove a Range**, and fill in the times
3. Optionally check **Split into Segments** and choose how to cut
4. Check the **Output File Name(s)** and **Output File Type** (filled in automatically, but you can change them), and optionally an **Output Folder** (empty = the folder of the original)
5. Click **Start**

For all the details, press **F1** in the application or see [docs/help.md](docs/help.md).

### Command Line

You can pass a media file directly as an argument, for example via a shortcut or the Send To menu:

```
SplitMediaFiles.exe "C:\Videos\MyClip.mp4"
```

The application opens with that file already chosen. Options such as `-ss`, `-to`, `-split`, `-remove`, `-overwrite` and `-run` fill in the values or do the work without a window, and the exit code tells a script how it went. See **Command Line** in the help.

---

## Built With

- [.NET 10 / Windows Forms](https://dotnet.microsoft.com/)
- [FFmpeg](https://ffmpeg.org/): media splitting and conversion engine
- [PySceneDetect](https://www.scenedetect.com): scene detection (optional)
- [Pandoc](https://pandoc.org/): builds the help file from Markdown

---

## License

[MIT License](LICENSE)

## Support

All of my software is completely free to use. If this application is useful to you and you would like to support future updates, you can [buy me a coffee on Ko-fi](https://ko-fi.com/swewolfsoftware). No pressure at all!

[![Ko-fi](https://img.shields.io/badge/Ko--fi-Buy%20me%20a%20coffee-ff5e5b?logo=ko-fi&logoColor=white)](https://ko-fi.com/swewolfsoftware)

---

*Developed by [SweWolf](https://github.com/SweWolf)*
