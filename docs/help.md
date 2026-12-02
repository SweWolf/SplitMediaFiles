# Split Media Files Help

Split Media Files cuts an audio or video file into pieces. You can keep only a part of a file, cut a
section out of the middle, or split the file into several files: of equal length, a given number of
pieces, at times you choose, or at the scene changes of a video. It can also turn a video file into an
audio file, or convert a file to another format.

## Contents

- [Getting Started](#getting-started)
- [The Main Window](#the-main-window)
  - [Media File](#media-file)
  - [Trim to a Range](#trim-to-a-range)
  - [Remove a Range](#remove-a-range)
  - [Split into Segments](#split-into-segments)
  - [Overwrite Existing File](#overwrite-existing-file)
  - [Output](#output)
  - [Running and Canceling](#running-and-canceling)
- [Time Formats](#time-formats)
- [Supported Formats](#supported-formats)
- [Scene Detect](#scene-detect)
- [Settings](#settings)
- [Create Shortcut](#create-shortcut)
- [Command Line](#command-line)
- [Keyboard Shortcuts](#keyboard-shortcuts)
- [Log Files](#log-files)
- [Troubleshooting](#troubleshooting)

## Getting Started

### What You Need

- Windows 10 or Windows 11.
- **FFmpeg**, the free program that does the actual work. Download it from
  [ffmpeg.org](https://ffmpeg.org/download.html) and either put `ffmpeg.exe` and `ffprobe.exe` in the
  same folder as Split Media Files, or install FFmpeg so that it is on the system PATH. Split Media
  Files also looks in `C:\Program Files\FFmpeg\bin`.
- **PySceneDetect**, only if you want to split a video at its scene changes. See
  [Scene Detect](#scene-detect).

You can see which versions of FFmpeg and PySceneDetect are found under **Help > About**.

### Your First Split

1. Click the **...** button next to **Media File** and choose your file. You can also drag the file
   onto the window.
2. Check **Split into Segments** and choose **Length (h:mm:ss)**. Type `5:00` in the field next to it.
3. Click **Start**.

The new files are saved in the same folder as the original, with names like `My Song - part1.mp3`,
`My Song - part2.mp3` and so on. When it is finished you hear a sound. Click **Open Folder** to see
them.

Your original file is never changed, unless you choose
[Overwrite Existing File](#overwrite-existing-file).

## The Main Window

The window has an **Input** area at the top, where you choose the file and what to do with it, and an
**Output** area below it, where you choose where the new files are saved. The **Status** box and the
buttons at the bottom show what is going on.

### Media File

The file to work on. Click **...** to browse for it, drag it onto the field (or anywhere in the
**Input** area) from File Explorer, or type or paste its path. The quotes that Windows puts around a
copied path are removed for you.

The length of the file is shown to the right of the field, for example `Length: 1:48:12`, `Length: 3:48`
or `Length: 59 s`.

When you choose a file, the **Output File Name(s)** is filled in with its name, and **Output File
Type** is set to the same type as the file. If the type can only be read and never written (`.rm` and
`.rmvb`), `mp4` is suggested instead.

The **Clear** button puts everything back as it was when the program started.

### Trim to a Range

Check **Trim to a Range** to use only a part of the file. Four fields appear:

- **Start at**: where the part begins. Leave it empty to begin at the start of the file.
- **End at**: where the part ends. Leave it empty to end at the end of the file.
- **Fade in (s)**: how many seconds the sound fades in at the start (and the picture fades up from
  black). `0` means no fade.
- **Fade out (s)**: how many seconds the sound fades out at the end (and the picture fades to black).
  `0` means no fade.

Times can be written in several ways, see [Time Formats](#time-formats).

When the file is also split into segments, the segments are made from the trimmed part only. The fade
in only applies to the very start of the first segment and the fade out only to the very end of the
last one, so the cuts in between stay clean.

### Remove a Range

Check **Remove a Range** to cut a section out of the middle of the file. The part before the section and
the part after it are joined into one new file.

- **Remove from**: where the removed section begins. Required.
- **Remove to**: where the removed section ends. Required.
- **Fade out (s)** fades out the end of the first part, just before the cut.
- **Fade in (s)** fades in the start of the second part, just after the cut.

The fades do not make the result any longer or shorter: it is exactly as long as what is kept.

The section has to be inside the file. It cannot start at the very beginning or end at the very end. To
remove the beginning or the end of a file, use **Trim to a Range** instead.

**Remove a Range** cannot be combined with **Trim to a Range** or **Split into Segments**. Checking one
of them unchecks the other.

### Split into Segments

Check **Split into Segments** to make several files. Choose how to cut:

- **Length (h:mm:ss)**: every file is this long, for example `5:00` for five minutes. The last file
  gets whatever is left, so it can be shorter.
- **Number of Segments**: the file is divided into this many files of equal length, at least 2. The
  cut points are rounded to whole seconds, so a 20 second file split in 3 gives 7, 7 and 6 seconds.
- **Scene Detect**: the cuts are made where the scene changes. Only for video files. See
  [Scene Detect](#scene-detect). With it, **Approve Timestamps Before Splitting** appears.
- **Split at Timestamps**: you type the times where the file is cut, separated by semicolons, for
  example `1:30; 4:00; 7:15`. The first file always starts at 0, so you don't enter 0: *n* times give
  *n* + 1 files. The times can be given as percentages too, for example `25%; 50%; 75%`. Each time has
  to be inside the file (or inside the range, if **Trim to a Range** is checked) and no time may be
  entered twice.

**Split into Segments** cannot be combined with **Remove a Range** or **Overwrite Existing File**.

#### Naming the Files

If you don't say anything else, the files are named after **Output File Name(s)** with ` - part1`,
` - part2` and so on added: `Concert - part1.mp3`, `Concert - part2.mp3`.

To choose the numbering yourself, put one or more `?` (or `#`) in the name. The first group of them is
replaced by the number of the file, with leading zeros to fill it up: `Concert??` gives `Concert01`,
`Concert02`, ... and `Track ###` gives `Track 001`, `Track 002`, ... If you use both, `?` wins. The
name cannot contain any other `?`, because Windows doesn't allow it in file names.

If only one file is made, it gets exactly the name you typed, without ` - part1`.

### Overwrite Existing File

Check **Overwrite Existing File** to let the result replace the original file, for example to trim a
recording in place. The option is only shown while **Split into Segments** is unchecked. The **Output
Folder**, **Output File Type** and **Output File Name(s)** are then not used: the new file has the name
and type of the original.

This is done safely:

1. The new file is first made in a subfolder called `_new`, inside the folder of the original.
2. When it is complete, the original is moved to a subfolder called `_old`, also inside the folder of
   the original (you can change this folder in [Settings](#settings)), and the new file takes its place.
3. Nothing is ever overwritten in `_old`: if a file with that name is already there, the original
   gets a name like `Song (2).mp3`.

So the original is kept, and you can delete it yourself when you are happy with the result. If the
swap fails, the original is put back and the finished new file stays in the `_new` folder. During the
swap, **Cancel** is turned off and the window can't be closed: it only takes a moment.

Files of the type `.rm` and `.rmvb` can't be overwritten, because they can be read but not written.

### Output

- **Output Folder**: where the new files are saved. Leave it empty to save them in the same folder as
  the original. Click **...** to browse for a folder. A default folder can be set in
  [Settings](#settings): it is put in this field when the program starts and when you click **Clear**.
  If the folder does not exist, you are asked if you want to create it.
- **Output File Type**: the format of the new files, for example `mp3 - MP3 Audio File`. It sets the
  extension of the file name. If you type an extension yourself in **Output File Name(s)**, that one
  is used instead, and the list follows what you typed.
- **Output File Name(s)**: the name of the new file, or the base name of the new files. Click **...**
  to choose a name and folder in a Save As window.

**Audio and video.** A video file can be saved as a video file (the picture is kept) or as an audio
file (only the sound is kept: choose an audio type such as `mp3`). An audio file can only become an
audio file; making a video from it is not supported.

**Quality.** The new files are always encoded again, so that the cuts are exact to the frame and the
fades work. Video is saved with H.264 (MP4, M4V, MOV, MKV and FLV), VP9 (WebM), MPEG-4 (AVI) or WMV2
(WMV). Audio quality is set in [Settings](#settings) under **Audio Quality**.

Before FFmpeg starts, Split Media Files checks the names. It stops with a message if the output file
would be the same as the input file, or if a name contains a character that Windows doesn't allow
(`" < > | : * ?`). If an output file already exists, it asks if you want to overwrite it. The default
answer is No.

### Running and Canceling

Click **Start** to begin. The button always says **Start**, and the **Status** box says what is
happening: **Trimming...**, **Removing the range...**, **Splitting...** or **Converting...** (when you
only change the format). A green status means it went well and a red one means it failed.

The progress bar and **Estimated remaining time** show how far it has come across all files.

Click **Cancel** to stop. You are asked to confirm. The file that is being written is deleted. Files
that were already finished are kept.

If you close the window while it is working, you are asked to confirm, and then all the output files of
that run are deleted.

When it is finished, what happens is up to the setting
[Action When Split Finished](#settings) (a sound is played by default). Three buttons are now available:

- **Open File**: plays the first new file. It opens in SweWolf Media Player if that is found next to
  Split Media Files or in a folder `SwewolfMediaPlayer` beside it, otherwise in the program that
  Windows uses for the file.
- **Open Folder**: opens the folder of the new files with the first file selected, in SweWolf File
  Explorer if it is found in the same way, otherwise in Windows Explorer.
- **Open Log File**: opens the FFmpeg log of the latest run. See [Log Files](#log-files).

## Time Formats

Every time field accepts:

| You type | Meaning |
|----------|---------|
| `1:23:45` | 1 hour, 23 minutes, 45 seconds |
| `2:07` | 2 minutes, 7 seconds |
| `90` | 90 seconds |
| `7.5` or `7,5` | 7.5 seconds (a dot and a comma both work) |
| `45%` | 45 percent of the length of the file |

A percentage is calculated from the length of the whole file each time you start, so `50%` is always the
middle of the file, whichever file you open.

The **Length (h:mm:ss)** field uses the same formats, except percentages. The fade fields take a number
of seconds, such as `2` or `3.5`.

## Supported Formats

| | Types |
|---|---|
| **Audio** | `.mp3` `.wav` `.aac` `.m4a` `.flac` `.ogg` `.opus` `.wma` |
| **Video** | `.mp4` `.m4v` `.mov` `.mkv` `.avi` `.webm` `.flv` `.wmv` |
| **Input only** | `.rm` `.rmvb` |

`.rm` and `.rmvb` (RealMedia) can be read, but FFmpeg can't write them, so they can only be used as the
input file. Hover over the **Media File** or **Output File Type** field to see the list.

## Scene Detect

**Scene Detect** splits a video where the picture changes from one scene to the next. It needs the free
program **PySceneDetect**, which you can download from
[scenedetect.com](https://www.scenedetect.com). Split Media Files looks for `scenedetect.exe` in the
following places, and uses the first one that it finds:

1. The path in [Settings](#settings), if you have set one. Then only that path is used.
2. The same folder as Split Media Files.
3. The system PATH.
4. `C:\Program Files\PySceneDetect`.

When you choose **Scene Detect** and PySceneDetect isn't found, you are asked if you want to go to the
website.

**Scene Detect** is only available for video files. If **Trim to a Range** is checked, scenes are only
looked for inside that range. Detecting scenes can take a while: **Cancel** works during that time too,
and the remaining time shown is only a rough guess.

### Approve Timestamps Before Splitting

Check **Approve Timestamps Before Splitting** to look at the scenes before the file is cut. A window
lists the start and end time of every scene found. You can:

- edit a time by clicking it,
- click **Add Row** to add a scene,
- select rows and click **Delete Row** to remove them,
- select rows and click **Merge with Previous Row** to join them with the row above,

and then click **OK** to continue, or **Cancel** to stop. The rows are sorted by time for you.

## Settings

Open the settings with **Tools > Settings**. Click **OK** to save your changes, or **Cancel** to close
the window without saving.

### Check for New Version

**Check for new version at startup**: when **Yes**, Split Media Files checks on GitHub each time it
starts whether there is a newer version. If there is, **New Version Available** appears in green at the
right end of the menu bar. Click it to open the download page. When it can't connect, nothing is shown.

### Default Output Folder

The folder that is put in **Output Folder** when the program starts. Leave it empty to save new files
next to the original. Click **...** to browse for a folder. You can always change or empty the field
in the main window.

### PySceneDetect

The folder of `scenedetect.exe`, or the full path of the file. Leave it empty to look for it
automatically, see [Scene Detect](#scene-detect). If you set a path that doesn't work, PySceneDetect is
reported as not found, instead of being looked for somewhere else.

### Action When Split Finished

**Action** decides what happens when it is finished:

- **Play a Sound**: plays the chosen **Sound**. Click **▶** to listen to it. Choose **Custom Sound
  File** at the end of the list to use a WAV file of your own, and select the file under **Custom Sound
  File**.
- **Message Box**: shows a message with the name of the new file, or the number of new files.
- **None**: does nothing. The **Status** box still says that it is done.

### Audio Quality

**Optimize Audio for** decides the quality of lossy audio: MP3, AAC and M4A, OGG, Opus and WMA files, and
the sound of video files.

- **Quality (Recommended)**: the best quality, with larger files.
- **Smaller File Size**: smaller files, with lower quality.

WAV and FLAC are lossless and not affected.

### Overwrite Media File

Used by [Overwrite Existing File](#overwrite-existing-file).

- **Folder for the Original File**: where the original is moved to. Leave it empty for `_old`. A name
  without a path is a subfolder inside the media file's folder. A full path can contain variables such as
  `%USERPROFILE%`.
- **Set the Folder to Hidden**: when checked (the default), the folder is hidden in File Explorer, so
  it doesn't clutter the folder with your files.

## Create Shortcut

**Tools > Create Shortcut...** makes a shortcut to the program you are running now:

- **Desktop**, **Start Menu (Programs)** and/or **Send To menu**: where to put it. With the Send To
  shortcut you can right-click a media file in File Explorer, choose **Send to > Split Media Files**,
  and the file is opened here.
- **Current user only** or **All users**: for whom. All users may require administrator privileges. The
  Send To shortcut is always for the current user only.

## Command Line

You can start Split Media Files from a shortcut, a script or another program. Options work like the
ones in FFmpeg, and the file is the first thing: either just its path, or after `-i`.

```
SplitMediaFiles.exe "C:\Videos\MyClip.mp4"
SplitMediaFiles.exe -i "C:\Videos\MyClip.mp4" -ss 1:30 -to 4:00 -fadein 2 -fadeout 3
```

| Option | Meaning |
|--------|---------|
| `-i file` | The media file (the path alone works too) |
| `-ss time` | Start of the range to keep |
| `-to time` | End of the range to keep |
| `-fadein seconds` | Fade in length |
| `-fadeout seconds` | Fade out length |
| `-remove` | `-ss` and `-to` (both needed) are the range to cut out, instead of the one to keep |
| `-split "1:30;4:00"` | Cut the file at these times, in separate files |
| `-overwrite` | Replace the original with the result, see [Overwrite Existing File](#overwrite-existing-file) |
| `-run` | Do the work and close, keeping the original |

Times are written as described in [Time Formats](#time-formats).

**Without `-overwrite` and `-run`**, the window opens with all the values filled in, and you check them
and click **Start**. The suggested file name gets ` (trimmed)` or, with `-remove`, ` (cut)` added to the
name, so it doesn't replace the original.

**With `-overwrite` or `-run`**, the program works by itself without asking: the window only shows what is
going on and closes when it is finished. Only **Cancel** can be used. `-run` saves the new files next to
the original, named ` (trimmed)`, ` (cut)` or ` - part1`, ` - part2` and so on. It needs something to do:
`-ss` and/or `-to`, `-remove` or `-split`. Messages that would be shown in windows are written to
`command-line.log` in the [log folder](#log-files) instead, and the program never overwrites an existing
file by itself.

The exit code tells a script how it went: `0` done, `-1` failed and `-2` canceled.

Some options can't be combined: `-split` can't be used with `-overwrite` (the original is never replaced
when it is split) or `-remove`. With `-ss` and `-to`, the times of `-split` have to be inside that range.

## Keyboard Shortcuts

| Key | Action |
|-----|--------|
| **F1** | Open this help |
| **Enter** | Start |
| **Ctrl+E** | Start |
| **Ctrl+O** | Open File (the first new file) |
| **Ctrl+Shift+O** | Open Folder |
| **Alt+B** | Browse for a media file |
| **F6** | Go to the **Media File** field |

When you click in a text field, its text is selected, so you can replace it by typing.

## Log Files

Split Media Files writes a log of what FFmpeg did every time you click **Start**. The logs are kept in
`%AppData%\SweWolfSoftware\SplitMediaFiles\Logs`, in files named `split_` followed by the date and
time. The log of the latest run can be opened with **Open Log File**.

Problems with a command-line run (where no message windows are shown) are written to `command-line.log`
in the same folder.

## Troubleshooting

**"FFmpeg not found."**
Split Media Files can't find `ffmpeg.exe`. Put it in the same folder as Split Media Files, or install
FFmpeg so that it is on the system PATH. See [What You Need](#what-you-need).

**"Could not determine the duration of the input file."**
FFmpeg couldn't read the file. It may be damaged, or not a media file. Also check that `ffprobe.exe` is
in the same folder as `ffmpeg.exe`.

**"... failed: FFmpeg exited with code ..."**
Something went wrong inside FFmpeg. Click **Open Log File** and look near the end of the log for lines
with "Error" in them. They usually say what the problem is.

**"... contains the character ..., which is not allowed in file and folder names."**
The output file or folder name contains a character Windows doesn't allow, such as `?`, `*`, `:` or `|`.
Remove it and try again. (A `?` in the file name is only allowed as a [number placeholder](#naming-the-files).)

**"Cannot create a video file from an audio file."**
An audio file can only be saved as an audio file. Choose an audio type under **Output File Type**.

**"The output file cannot be the same as the input file."**
Change the **Output Folder** or the **Output File Name(s)**, or use
[Overwrite Existing File](#overwrite-existing-file) if you want to replace the original.

**The Scene Detect option is gray.**
**Scene Detect** is only for video files. Choose a video file as **Media File**.

**"The range to remove must be inside the file."**
**Remove from** can't be at the very start of the file and **Remove to** can't be at the very end. Use
**Trim to a Range** to remove the beginning or the end.

**The size of the new file is very different from the original.**
The file is encoded again, with the settings of the output type. Choose **Smaller File Size** under
**Audio Quality** in [Settings](#settings) for smaller audio.
