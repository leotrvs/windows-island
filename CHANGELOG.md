# Changelog

## Unreleased

- **Football score:** a network failure no longer takes a live score off the island
- **Discord:** the mute indicator reconnects quickly after a drop, a slow Discord is no longer treated as a refusal, and an expired login without network no longer opens the approval window
- **Codex:** "done" is only announced for a task that completed (not a cancelled or stalled one), and session files are no longer read again and again
- **Claude:** a tool call left without an answer no longer shows "waiting for you" after you speak again; plans with only a weekly limit show that limit
- **Lighter:** Steam, OBS, Game Bar, Windows Update and privacy dots are read in the background, slow animations redraw less often, media keys are only watched with a player open, and the limits are read less often with no session open
- **Fixes:** a corrected Cloudflare token works right away, a Worker created again is found, a download you cancel no longer shows as "Failed", the unread dot pulses on the thin line, Ctrl+C on `island run` ends its activity, and an unknown `--lang` no longer crashes
- **Permission prompts:** Allow is no longer offered when the command or an argument was cut, and every argument of a request is shown (for example the content of a file being written)
- **Reminders:** understands "da tarde", "da noite", "in the afternoon", "por la mañana", "вечера" and the like, "1h30" and "an hour and a half", noon and midnight, and "in 2 days"
- **Favorites:** its own row in the list of pages (it showed as a second Timer), and folders can be added
- **Only on the active monitor:** goals, Cloudflare builds, Do not disturb and update messages follow the mouse too
- **Alerts:** a question or update status no longer clears the alerts that were waiting, and a burst never drops a timer or reminder
- **Fixes:** settings are saved without risk of a half-written file; with the local API off, changing a setting no longer ends the Steam, OBS, football and Cloudflare activities; a closed island stops all its timers; the settings search finds buttons such as Uninstall

## 4.12.4

- **Cloudflare card layout:** the build card now shows the branch, then the status and time, then the whole commit message below (wrapped up to three lines) instead of one cut-off line

## 4.12.3

- **Cloudflare build time:** while a build runs, the island shows how long it has been going and counts it live (for example "Building for 2m 14s"). When it finishes, it says how long it took

## 4.12.2

- **Cloudflare settings redone:** one numbered four-step flow with a short hint under each step, the read-only token permissions named exactly as the Cloudflare dashboard shows them (they change with Workers or Pages), and short links that open the dashboard and the token page

## 4.12.1

- **Cloudflare settings:** the Cloudflare fields no longer disappear when you search "cloud" in Settings. They now have hints, a link to the Cloudflare dashboard and a button to test the connection

## 4.12.0

- **Cloudflare builds (off by default):** shows when the build of one Cloudflare site (Workers or Pages) starts, finishes or fails. Each warning can be turned on or off, and there is a pulsing activity while a build runs. It asks `api.cloudflare.com` with a read-only API token you create, kept encrypted on this PC

## 4.11.2

- **Settings search:** it understands synonyms (for example "aceitar" finds the permission settings) and shows "Nothing found" when there is no match

## 4.11.1

- **Island style removed:** Glass is gone too, so the island is only black
- **Update found shows at once:** when you ask the island to look for an update, the answer replaces "Looking for updates..." right away instead of waiting behind it, and an answer already found (for example in Settings) is reused for two minutes instead of looking again

## 4.11.0

- **What's new card:** Settings shows a card with the news since 4.7
- **Island style:** only Black and Glass are kept (Gradient and Ocean are gone)
- **Lighter page transitions**

## 4.10.2

- **Limit forecast:** the "at this pace" warning no longer predicts the limit running out tomorrow after a short burst early in the week; far from the limit the forecast now follows your pace over the whole window, and a new window is not projected from its first minutes. The weekly warning is also shown once per week

## 4.10.1

- **Settings, Essentials:** the island style and the Favorites page are now in the Essentials group of Settings

## 4.10.0

- **Favorites page:** a new page with shortcuts you choose in Settings. Off by default

## 4.9.0

- **Island styles:** Settings → Appearance → Island style: Black (default), Glass, Gradient or Ocean
- **Claude read failures are logged:** when reading the Claude sessions keeps failing, it is written to `crash.log` at most once an hour, instead of failing silently

## 4.8.1

- **Song change, clean text:** changing songs quickly no longer leaves the old title and artist showing behind the new ones; the old text fades out first and only then the new one comes in

## 4.8.0

- **Click the song to open the player:** on the expanded music page, a click on the cover, title or artist brings Spotify (or the browser or app that is playing) to the front, restoring it if it is minimized. A click on the controls still controls the music
- **Reminders, easier to set:** two fields, one for what to remember and one for when. Everything can still go together in the first one ("call John tomorrow 3pm"), and a line under the fields says so. Other days work now: "tomorrow", "the day after tomorrow", a weekday ("friday 10am") or a date ("28/11 2pm"); a day without a time means 9am. While typing, the island shows when the reminder will go off ("→ fri 10:00")
- **Reminders, easier to read:** bigger fields and list, and when one goes off its own text is the large line, with "Reminder · 15:00" small above it

## 4.7.0

- **Limit forecast:** when the pace of use says the 5-hour (or weekly) limit will run out before it renews, the island says so once: "At this pace, the 5-hour limit runs out at 22:13". The same line shows under the rings on the Claude page. Option "Limit forecast" in Settings
- **Today, in one line:** the Claude page shows "Today: 4 sessions · 2h 15min working". Only numbers are kept, in `day.json`, and they reset at midnight
- **Click a chat to bring its window forward:** works for Claude Desktop and for chats in a terminal
- **Quick clipboard (off by default):** a page with the last 5 texts you copied; click one to copy it again. Only in memory, forgotten after 1, 5, 15 or 60 minutes, hidden while the screen is shared, and it ignores what Windows or a password manager marks as private. It never writes to disk, logs or the API
- **Download complete:** a small alert when a file of 10 to 500 MB (you choose) finishes downloading in your Downloads folder; a click opens it in Explorer. It reads only names and sizes, never the files
- **Reminders:** a new page where you type, for example, "call John 3pm" or "in 20 min drink water" (also in Portuguese, Spanish and Russian). They are kept in `reminders.json` on this PC, survive a restart, and alert you over a fullscreen window with a sound
- **Only on the active monitor:** with one island per monitor, alerts and music can show only on the monitor you are using
- **Presentation mode:** while the screen is shared, the island hides everything but the timer
- **Timer sound:** choose None, Soft, Bell or Beep, with a preview. Applies to the timer, the Pomodoro and reminders. Anyone who had the sound off keeps it off
- The Claude page is no longer cut off at the bottom when it shows both new lines

## 4.6.8

- **An alert when the timer ends:** the island now shows "Timer finished" with a timer icon for at least ten seconds, goes in front of any other banner, and plays a short sound (new option in Settings, Times: "Sound when the timer ends"). It also shows over a fullscreen game or video, which hide the island for everything else. The same goes for the Pomodoro changing from focus to a break and back. Do not disturb for the island does not hide it either, and a click closes it

## 4.6.7

- **Song change without the blink:** the cover, the title and the artist no longer fade out to nothing and fade back in. A picture of the old one leaves (up, or down when the song went back) while the new one arrives from the other side, both at once and one piece after the other, and the new one waits out of sight until its turn instead of showing the finished thing for a moment first. The name that opens beside the cover on the normal island comes in the same way

## 4.6.6

- **The island and Settings now share the update:** before, the tray menu's look for an update did not tell Settings, so clicking "Download" in Settings while the island was still looking could start a second download over the first, hang for a long time and fail. Now there is one look at a time that both wait for (Settings shows "Searching" and then the Download button too), and one download at a time; a download you ask for in Settings is announced on the island and restarts at once
- **A download that stops coming** is given up after 30 seconds and the other way is tried, instead of waiting for minutes

## 4.6.5

- **Looking for an update is much faster:** the list of the release and its signature are now asked for at the same time, and each one goes both ways at once (the release address and, a second later, GitHub's API): the first good answer wins and the other is dropped. Before, it waited for the release address to give up (and for a slow answer to finish) before trying the other way, which could take about 30 seconds. A small file now has 15 seconds at most. After the release address fails once, the API goes first for the next 30 minutes. This is the same from the tray menu and from Settings

## 4.6.4

- **Song change, up and down:** the cover, the title and the artist now move vertically, one after the other like a cascade: the old ones go up and the new ones come in from below (the other way round when the song went back), instead of sliding sideways
- **The notice after an update now shows:** the island's window was already loaded when the notice waited for it to load, so it never fired. After an update (or a failure) the island shows the green check, "Updated to version X", six seconds after it starts

## 4.6.3

- **The song's name opens and closes smoothly:** the cover and the equalizer now stay at the island's edges all along, so everything grows and shrinks together (before, the content squeezed first and the island followed). The content no longer fades and blurs while the island widens, and the name no longer flashes back at full strength before it goes away

## 4.6.2

- **The song's name no longer cuts the cover and the equalizer:** the island now takes its new width as soon as the name opens (before, it stayed narrow and the cover and the equalizer were cut off), and the content follows the island's edges while it grows and shrinks
- **The notice after an update:** it waits a moment after the island is up (it could be lost while the app was still starting) and stays for six seconds. The same for the notice after a failure

## 4.6.1

- **The song's name, in the island's own room:** on the normal island the name no longer swaps the island for another shape with a symbol. The island opens a little wider, the cover slides out and the new one slides in, the name comes in beside it, and after a moment the name fades and the island goes back to its size. It works with the name always shown too
- **Fewer glitches when a song changes:** a cover or a title that arrives while the slide is in progress is no longer overwritten by the older one, and two quick changes do not play on top of each other

## 4.6.0

- **The song's name:** when the song changes, the cover and the name slide to one side (the direction follows next or previous), the island gives a small nudge, and on the normal island the name shows for a moment beside the cover and then goes away. New in Settings, Activities: **Song name always shown** (off by default)
- **Pages come in one by one:** when the island opens, each row of the page (music, Claude, timer, shortcuts, system) comes in a little after the one before

## 4.5.3

- **After an update:** when the app restarts into the new version, the island shows the green check that pops in ("Updated to version X") instead of the gray bell. After a failure it reopens with the amber warning

## 4.5.2

- **Faster updates from the island:** when the release address does not answer, it is skipped for the next 30 minutes (it waited for it again on every file), the list of the release's files is asked for once, and after a download you asked for the app restarts at once instead of waiting for the notice to go away
- **Questions from Claude on the island:** a question (AskUserQuestion) is shown as plain words, the question and its options, and says to answer it in Claude, instead of showing raw text and "too long to approve"

## 4.5.1

- **Thin line by default:** with a maximized window in front the island is the thin line, and activities (music and the rest) become the thin line too, so it never covers the browser tabs. New installs start this way, and copies already installed get both switched on once (you can turn them off again in Settings)

## 4.5.0

- **Timer outline:** on the compact timer (and the Pomodoro), a ring runs around the pill: full at the start, fading away clockwise as the time runs out (orange for focus, green for a break), over a faint rail
- **Settings, Essentials:** the two buttons at the bottom ("More settings" and updates) are the same width now, and the update text is short so it never gets cut ("Updates", "Searching…", "Download 4.5.0", "Up to date")

## 4.4.3

- **Update question on the island:** it now has a green "Download" button, and stays in front even when the mouse is over the island (before, hovering opened the music instead and the answer was lost). It waits 30 seconds

## 4.4.2

- **Update notices on the island:** no more gray bell. Looking and downloading show the turning arrow, a new version a green arrow, "up to date" a green check that pops in, and a failure an amber warning. Each notice replaces the one before instead of waiting behind it

## 4.4.1

- **Settings:** the update line in Essentials wraps its text instead of cutting it off, and has more room than the "More settings" side
- The "What's new" card now describes 4.4

## 4.4.0

- **Tray menu:** icons on each item, "Quit" is now a red "Close", the timer is gone from it, and the background follows the theme (black in dark, white in light). It can switch the thin line on or off and turn on Do not disturb for the island (banners stay away; only what Claude asks still shows)
- **Check for updates from the tray:** it no longer opens Settings. It looks in the background and, when there is a new version, the island asks: tap to download, verify and restart
- **Settings, Pages:** drag a page by its handle to reorder them, instead of the arrows

## 4.3.2

- **Settings:** when a new version is found, the update button ("Download version X") and its arrow are green (so is "Up to date"), and in Essentials it has more room from the edges

## 4.3.1

- **Windows Update:** "Installing updates" showed up when nothing was installing (Windows runs its servicing process, TiWorker, for maintenance and when the Update page looks for updates). It now needs the update client's own log to say an installation started and not yet finished, as well as TiWorker working

## 4.3.0

- **Shortcuts page:** a new page when the island is open, with round buttons to mute the microphone or the speakers (red or white while muted), take a screenshot (Win+Shift+S), open Windows' sound settings, and a volume slider. Settings, Behavior, Pages has its switch and its place in the order. Only the default devices are touched
- **Pomodoro:** dots on the timer page show the cycle you are on, and the thin line flashes (green for a break, orange for focus) when a phase changes. The thin line also flashes green when Claude finishes

## 4.2.4

- **A downloaded `.exe` that is not the newest:** when you open it to install, it checks for a newer version first and offers to download and install that one instead (the same signature and hash checks as an update). And if a newer version than the file is already installed, it warns that this is a step back and asks, with "No" as the default

## 4.2.3

- **Updates:** "Check for updates" failed on some connections because GitHub's release download address timed out; when it does not answer, the app now asks GitHub's API for the same file (the signature and the hash are checked just the same)
- **Settings, the news card:** the title shows the full version, each change has a title and a sentence, the dismiss button is a cross in the corner, and the link has the GitHub mark and an arrow. Every link that opens a web page now ends with that arrow. The "Change history" row was missing and is back
- **Thin line:** Claude's glow is always Claude's orange; it no longer turns yellow or red as the 5-hour limit fills (the limit already has its alerts)

## 4.2.2

- **Updates:** when the automatic check (every hour while the app runs, the first one 30 seconds after it opens) finds a new version, the island now says "Update X available · downloading" before it downloads and restarts into it

## 4.2.1

- **Settings:** the version and the project's link stay at the bottom of every page; Essentials ends with a row split in two, "More settings" and the update button (so "Check for updates" in the tray menu shows its result there); "Report a problem" is one button that copies the report and opens the issues page; the language is a row of flags (globe for automatic) on the same line as its name

## 4.2.0

- **Pomodoro:** a third button on the timer page starts focus and break cycles (25, 5 and a long 15 after four, adjustable in Settings, Behavior, Pomodoro), with an alert at each change; the "+" button skips to the next phase. A break is green, focus is orange (also on the thin line)
- **Smoother transitions:** the content of a new view waits until the shape is a third of the way there, so the thin line grows into a pill before its content appears; the old content slides up as it leaves and the new one comes from below; alerts arrive with a little more spring
- **Volume and brightness:** brightness is a sun that lights up (its rays grow with the level) and the volume speaker gains waves, with a cross when muted
- **News in the app:** after an update, a card on top of Settings lists the main changes (with a link to the changelog in your language) until you dismiss it, and the update note on the island says so; Settings, System has a change history link

## 4.1.0

- **Problems:** the app keeps a record of its own failures in `crash.log` (in the settings folder, only on this PC, sent nowhere) and, after a failure, reopens itself (at most 3 times in 5 minutes) with a note. Settings, System has **Copy report for a problem** (version, system, the settings that differ from the defaults and the last failures, without names or keys) and **Report a problem on GitHub**, which opens the issues page to paste it into
- **Automatic tests on GitHub:** a workflow builds the app and runs the unit tests on every push and pull request

## 4.0.6

- **Permission prompts on the island:** a long command is no longer "too long to approve": it is shown whole (up to 1,800 characters) and scrolls inside the island, and Allow stays available (it is only left out when the arguments are not readable as a command, a file or an address)
- **Open Claude** now goes to the chat that needs you (it uses the app's own `claude://` link), instead of only bringing the app to the front
- **A prompt answered in Claude itself** now leaves the island at once (it used to stay for a minute or two); the island notices that a tool result appeared in the chat

## 4.0.5

- **Claude asking you something the island did not notice:** besides showing the Claude app's notice, the thin line now pulses orange (as "Claude waits for you") until you look at the island, for at most three minutes, or until Claude finishes

## 4.0.4

- **Claude asking you something the island did not notice:** the Claude app's own Windows notice was always hidden because the island expected to announce it itself, so a question it could not read passed in silence (only the white dot showed). Now, if the island has not announced Claude within a moment of that notice, the notice is shown

## 4.0.3

- **Thin line:** the dots (recording, microphone, camera, screen sharing and the unread notification) now sit at the left end of the line, always, instead of in the middle
- **README:** the features start with six highlights and the full list is folded below them; the Settings image shows the tabs as columns side by side

## 4.0.2

- **Settings, Essentials:** without the theme (it is in Advanced, Appearance), without the long description under Windows notifications and with a shorter one under "Thin line always"

## 4.0.1

- **Settings:** the row with the Chrome and Edge buttons now says what it is: "Browser extension", an extension to install in Chrome or Edge (site icons for web audio and the progress of downloads)

## 4.0.0

- **Welcome:** on the first run, and once after updating to 4.0, a short welcome asks how the island should look (a thin line when idle, always a thin line, or a pill) and what it should show (music, Claude, Windows notifications, microphone and camera dots, answering Claude permissions, start with Windows)
- **Settings started again:** the settings of earlier versions go back to the new defaults, once. Kept: language, Discord, the local API, the permission hook and the apps hidden from the privacy dots
- **Essentials and Advanced:** Settings opens on Essentials (a few switches and "More settings"); Advanced is every setting, in four tabs, with the search
- **New defaults:** start with Windows on, Windows notifications on, the idle island is a thin line (also with a maximized window), it never hides by itself, and "Thin line always" is off
- **Search:** typing is never held up (the page changes when you pause), the page is built once per search, and the window stops at a comfortable height and stays on the taskbar's edge
- **Blue switches** instead of green

## 3.0.12

- **Fixed a crash:** typing in the Settings search box closed the app. Every row is now built as usual and the ones that do not match are only hidden
- **Settings reorganized:** the thin line, the system monitor and the sizes are now in Appearance (the thin line group opens first); Behavior keeps only how the island behaves (hover, fullscreen, hotkey, times, pages). With "Thin line always" on, the options that only matter without it are hidden

## 3.0.11

- **Screen recording stays in sight:** a red dot for a recording (OBS or the Game Bar) sits with the microphone and camera dots (inside the line on the thin line), so it no longer disappears when music and Claude take the island's two places

## 3.0.10

- **Screen recording (OBS and Game Bar):** the icon on the normal island is red, not blue; on the thin line it is a dim red line with a blinking dot, no longer the red pulse that means an error or a low battery

## 3.0.9

- **Steam downloads, in real time:** Steam writes a download's progress to its files only now and then (a new install stayed at 0% until it was paused and resumed). The island now counts the bytes Steam writes to disk while it works, starting from what its files said when the run began, so the percent moves while the download runs. When the island opens in the middle of a download it shows an ellipsis until the run is paused and resumed, instead of a wrong 0%
- **The thin line is bigger:** wider and taller (108 x 9), with larger dots and a bigger equalizer
- **README, images and animation:** the four READMEs describe every state of the thin line, and all images and the animation were redrawn with them

## 3.0.8

- **Screen recording:** the Windows Game Bar's recording (Win+Alt+R) now shows in the island, with its time, as OBS does (a pulsing red line on the thin line). It is noticed by the video the Game Bar writes in Videos\Captures while it records. The switch is now "Screen recording" (OBS and Game Bar)

## 3.0.7

- **Settings:** the search box looks like one: a magnifier, the words "Search settings", a thin outline and an x to clear it

## 3.0.6

- **Thin line, system monitor:** the two rings now read fresh numbers every second (they used to update only when the island was opened); the part that is not filled is black; with "keep the monitor in sight" the rings stay beside the line while another activity runs, and that activity's bubble moves out beyond them
- **Thin line, privacy:** the microphone, camera and screen dots sit inside the line
- **Thin line, more states when nothing else is happening:** no internet (a dashed red line that blinks), low battery (the line pulses red) and a white dot for a notification nobody looked at yet (it goes away when you hover the island, or after 10 minutes)
- **Thin line, volume and brightness:** a small bar inside the line instead of the big one

## 3.0.5

- **Thin line, system monitor:** with the system monitor on, the thin line shows processor and memory as two tiny rings beside it (blue and green, amber from 70%, red from 90%) while nothing else is happening
- **Undone:** the steady orange outline for Claude working beside another activity (3.0.4). Claude working beside music is a tiny bubble again

## 3.0.3

- **Thin line:** the second activity (a Steam download while Claude works, music while a timer runs, and so on) shows as a tiny bubble beside the line, with its own icon, cover or progress ring, so nothing important stays hidden

## 3.0.2

- **Thin line:** the glow while Claude works is wider, repeats along the line and moves faster, so most of the line is lit; the music equalizer takes the color of the cover; the privacy dots are smaller beside the thin line and go back to their place at once when the name or the dot goes away
- **Music notice:** the symbol (pause, play, next, previous) sits at the right end, apart from the cover and the name; "previous" is told right every time: the island's buttons and the keyboard's media keys say which way the song went (only whether those two keys are down is looked at, 8 times a second; nothing is kept)

## 3.0.1

- **The thin line is the default look** ("Thin line always" in Settings, Behavior): the collapsed island is a thin line, and hovering opens it
- **The line shows what is happening on the line itself:** a glow sweeps along it while Claude works (yellow or red as the limit fills), it pulses when Claude waits for you, a tiny equalizer plays for music, a timer, a download or the charge fill it, an alert (or OBS recording) pulses it red and "done" turns it green. The focus moon stays a small moon
- **Privacy dots:** they follow the island much faster, with no bounce, when it grows or shrinks

## 3.0.0

- **The thin line grows up:** with a maximized window (and "Activities become the line too"), the line shows a tiny icon of what matters most, in its own color: music (pink note), Claude (clay spark, yellow from 75% of the limit and red from 90%, breathing while it works, pulsing while it waits for you), timer (clock, the line empties as time runs out), an app's activity (its icon, the line fills with its progress), charging (green, the line fills with the charge) and focus (a crescent moon). Only the most important state shows, never a mix
- **Music on the line:** pause, play, next and previous make the line grow for a moment with the cover, a symbol and the song's name. Optional: the line fills along the song (Settings, Behavior)
- **New live activities:** OBS recording or streaming with its time (read from OBS's own log); Windows installing updates and "Restart to finish"; browser downloads with their percent (the browser extension now has the `downloads` permission: reload it); and the live score of your team (off by default: type your team and the ESPN league codes, such as `bra.1`)
- **Progress bars:** thinner, under the name of the main activity
- **Settings:** a search box; what is inside a group is set apart (darker, indented, blue edge); "Hidden apps" replaces one row per app with chips (+ to hide, x to bring back); games, OBS and the like sit in one group

## 2.10.0

- **`island run`:** `island run --title Tests -- npm test` runs the command and shows it in the island until it ends (done, or error with the exit code, which `island run` returns as its own)
- **Settings:** with a maximized window and the thin line, "Activities become the line too" makes music, Claude and the others a thin line as well (hover to see them). Off by default

## 2.9.1

- **Settings:** shorter descriptions

## 2.9.0

- **Steam downloads, fixed:** a paused or queued download is no longer shown as running (Steam's own log says what runs and what is paused), a second game being downloaded now takes its place, and the percent keeps moving between the moments Steam writes its files instead of waiting for the next 5%
- **Progress bar:** the main activity shows a thin progress bar under its name
- **Second activity:** a small icon inside a ring that fills with the progress; when it is done, a green disc with a check pops in and then goes away

## 2.8.2

- **Steam downloads** is now on by default (it only reads Steam's local manifest files; turn it off in Settings, Activities)

## 2.8.1

- **Limit alerts:** "renewed" is now announced also when the limit had not reached 75% (any drop of 10 points or more back to below 75%)

## 2.8.0

- **Steam downloads (off by default):** the progress of a game being downloaded or updated in Steam shows on the island as an activity with a progress bar, and "Done" when it finishes. It is read from the small manifest files Steam keeps beside the games (`appmanifest_*.acf`), in every Steam library folder; nothing is sent anywhere. Settings, Activities, "Steam downloads". Not yet tried with a download in progress: please report how it behaves
- Activities the island posts itself (like this one) no longer need the local API to be on

## 2.7.1

- Muting or unmuting in Discord brings the island back for a moment, even when it was put away or auto-hidden, so the change is seen; the crossed icon stays while you are muted


## 2.7.0

- **Discord muted or deafened (experimental, off by default):** a crossed microphone or crossed headphones beside the island while you are muted or deafened in Discord, however you did it. It uses Discord's local RPC, which needs a Discord application of your own and a one-time approval inside Discord; the step-by-step guide is in docs/DISCORD.md and a link is in Settings, Activities, Discord. The client secret and the tokens are kept encrypted for your Windows user, and the island only talks to the pipe if Discord itself serves it. Tested against the real Discord for the connection and the refusal of a wrong application id; the approval and the muted state could not be tried without a Discord application, so please report what you see
- **Security review of the Discord feature:** the pipe is only trusted when its server runs in your session and is an executable inside your own Discord folder, and it cannot act as you; a refusal is final until you change the ID or the secret (Discord is not asked to show its approval window again and again) and failures back off up to five minutes; a saved token is tied to its application id; a rejected renewal token is dropped; a secret typed meanwhile is never overwritten; there is a **Forget the Discord data** button
- **Games and videos that fill the screen** are now treated as full screen, not as a maximized window, so the island no longer shrinks to a thin line over them (it hides, as set in "Hide in fullscreen")
- **New options in Settings, Behavior:** what the island looks like when nothing is happening (small pill or thin line) and what it does with a maximized window in front (thin line, normal or hidden)
- **System monitor stays in sight:** with the monitor on, music, Claude and other activities become the small bubble beside it instead of covering it (Settings, Appearance, "Keep the monitor in sight", on by default)
- Unit tests for the Discord message format

## 2.6.1

- **Ignore an app's dots:** apps seen using the microphone, camera or screen are listed in Settings, Activities, Privacy, and one can be turned off (a call app such as Discord keeps the microphone busy for hours)
- The screen sharing option now says that only apps that tell Windows about their capture are seen (Discord does; many browsers and web apps do not)


## 2.6.0

- **Screen sharing dot:** a blue dot beside the island while an app shares or records the screen (read from the same Windows record as the microphone and camera dots). Settings, Activities, Privacy, "Screen sharing"
- **Permission prompt, after a security review:** the buttons wake up after about half a second and a click must be pressed and released on the same button; the summary is the technical text only (command, file, address, query) with line breaks shown as ⏎ and the project folder; when it is cut or has no such field, Allow is replaced by "Open Claude"; a prompt that cannot be shown (full-screen window, island closing) gets no answer instead of holding Claude for a minute; the Claude settings file is not rewritten when the hook is already right, and every change keeps a copy of the file before it
- **Settings:** a light theme (Auto follows Windows, or choose Light or Dark; the island stays black), the order of the pages, which limit alerts to show (75, 90, 100 %, renewed) and separate durations for Windows notifications and limit alerts
- **Tests:** `dotnet test tests` runs unit tests for the chat transcript reader, the limit alert rules and the Claude settings editor
- Smaller: site icons are smoothed once instead of on every title change, and copying the extension folder no longer freezes Settings

## 2.5.1

- Permission prompt: Deny is red with a cross and Allow is green with a check mark, and tools from the Supabase connector show the Supabase mark


## 2.5.0

- **Answer permissions on the island (experimental, off by default):** Settings, Activities, "Answer permissions on the island" adds a `PermissionRequest` hook to Claude Code's user settings. When Claude Code is about to ask for a permission (a command, a file, a database query or migration from a connected tool), the island shows the tool and what it wants to do with Allow and Deny. Only a click decides; if you do not click within 60 seconds, the island is closed or anything fails, Claude asks as usual. Details and limits in SECURITY.md
- The GitHub page now has a description and topics

## 2.4.4

- The app now declares in its manifest that it is made for Windows 10 and 11, which should stop the "Program Compatibility Assistant" warning that could appear after an update


## 2.4.3

- **Questions from Claude Desktop:** a chat that ends with a question (such as "Publish?") is now recognized even when it is not marked as blocking, which is why the last one showed as idle. The alert and the Claude page show the question (shortened) and an **Open Claude** link brings the desktop app to the front to answer it. The island cannot click the answer for you


## 2.4.2

- The uninstall button in Settings is now the last row and all in red, to mark it as dangerous


## 2.4.1

- **Uninstall:** a new "Uninstall Windows Island" button at the end of Settings, System (installed copy only), because the entry in Windows' apps list is not always shown. The entry is now refreshed at every start (its version was never updated after the first install) and carries a size, date and link; the exe's product version no longer has a build hash


## 2.4.0

- **Limit alerts:** a note when the Claude 5-hour or weekly limit reaches 75%, 90% and 100% and when it renews (after it had reached 75% or more). The 100% note says "Limit reached" with the window below. On by default; turn it off in Settings, Activities, Limit alerts. The first reading when the island starts is never announced
- **New defaults** (for new installs; an existing settings file keeps its values): alert duration 3 s, auto-hide when idle after 5 s, paused music hidden at once


## 2.3.5

- **Claude Desktop questions:** a chat that ends its turn with a question for you (the yellow dot in Claude Desktop, such as "Publish?") now shows as waiting for you in the island, and the alert says Claude needs you instead of only "finished"
- README images: the notification and battery images are correct again, and new ones show Claude asking for you, several chats working and one of two waiting


## 2.3.4

- Settings footer shows the GitHub mark and `@leotrvs/windows-island` (a link to the project)
- **Security review:** the site-icon download refuses addresses on this computer or the local network and has a 4 second, 256 KB limit for the whole transfer; website notification icons are read only from Chrome's and Edge's own folders, never through links, and only if they are PNG, JPEG or ICO; the extension's `config.json` is readable only by your Windows user; the extension button types the address in one batch; the API token is kept out of the Win+V clipboard history; the Windows volume popup is given back at the next start even after a crash
- **Performance:** the volume is read every 250 ms and only every 40 ms for two seconds after a change; the transcript of a chat that cannot be found is not searched for every second
- README images and GIFs regenerated, READMEs and security notes updated for the new features


## 2.3.3

- Settings footer: the version (Windows Island v2.3.3) on the left and a link to the project on GitHub on the right


## 2.3.2

- Resting the mouse on the small second activity beside the island (for example the Claude spark while music plays) opens the island directly on that activity's page


## 2.3.1

- Compact island with several chats: when some are waiting it shows how many of them (1/2 · Waiting) instead of the total, which looked like all were waiting


## 2.3.0

- **Claude Desktop permissions:** the island now shows "waiting for you" when a chat in Claude Desktop is asking for a permission or putting a question (Desktop reports those chats as busy). It reads only tool names and times from the chat transcript
- **Several chats at once:** with more than one chat working, the compact island shows a count before the time (for example 2 · 0:58) and the Claude panel lists up to three chats, each with its own state and time


## 2.2.3

- Settings window keeps the edge nearest the taskbar in place when it grows or shrinks: near the bottom it stays anchored there (and goes back down when a group is folded); in the upper half it keeps its top


## 2.2.2

- Settings window now also shrinks when a group is folded or a shorter tab is opened (it only grew before)


## 2.2.1

- **Settings window** fits its content: it opens, switches tabs and unfolds groups at the height it needs, so nothing has to be scrolled (as far as the screen allows); it grows upwards when it reaches the bottom edge
- Cards stacked in a tab (Behavior and Pages) now have a clear gap between them


## 2.2.0

- **Tray icon:** a second left click now closes the Settings window
- **Tray menu:** redrawn to match the Settings window (dark, rounded, with a soft entrance and exit); the Timer choices fold open under their row; Esc or a click elsewhere closes it


## 2.1.9

- **YouTube and other video sites:** the island no longer stays on the browser logo. The video preview is read again when it arrives late, and a preview already shown is kept instead of flipping back to the logo


## 2.1.8

- **Volume bar:** reads the volume every 40 ms (was 250 ms) and glides to each level, so holding a key moves smoothly instead of in jumps
- **Hide Windows' volume popup:** its window is made fully transparent ahead of time, so the instant before it is hidden no longer flashes; it is restored when the option is turned off or the island quits


## 2.1.7

- Website audio: the island now uses the site's own touch icon (apple-touch-icon.png) when it has one, so WhatsApp shows its logo instead of a blurry tab icon with the unread badge. Downloaded once per site, HTTPS only (see SECURITY.md)


## 2.1.6

- **Tidier Settings:** related options fold under arrows (Privacy, Battery, System alerts, Volume and brightness, Times, Size and position; and the API token, guide and browser extension). The system monitor style only shows while the monitor is on


## 2.1.5

- Notification icons (apps and websites) no longer sit on a gray tile: they show directly on the island with rounded corners, so transparent icons blend in


## 2.1.4

- Small website icons in the music view are enlarged with smooth interpolation, so they look soft instead of blocky


## 2.1.3

- **Website audio:** the equalizer takes the color of the site icon (WhatsApp is green, not purple); icons are drawn smoother and the extension sends a larger one (reload the extension to get it)
- **Website notifications** from Chrome/Edge now show the site icon and name instead of the browser logo
- **Microphone/camera dots** no longer hide or slide when the island is tucked away or auto-hidden; they stay in place


## 2.1.2

- **Browser extension button:** opens the extensions page itself (browsers ignore chrome:// addresses from the command line and show a blank tab, so the address is typed into that tab, only when a blank new tab is in front)
- Copying the folder path is retried and checked; if it still fails, the folder opens in Explorer instead of saying it was copied. The steps also name "Modo de programador" and "Carregar descompactada" for Portuguese (Portugal) browsers

## 2.1.1

- **Tuck away:** the island now comes back after 2.5 seconds, and also when the mouse rests on the top edge of the screen in the middle (where it sits), so it does not have to be on its exact spot

## 2.1.0

- **System monitor:** an option in Settings, Appearance, keeps the processor and memory load on the island when nothing else is happening. Rings (the default), bars or numbers; off by default
- **Tuck away:** drag the island up (down when it sits at the bottom) to put it away so you can use what is behind it, such as browser tabs. It comes back with a new activity, an alert, a microphone or camera in use, or when the mouse rests on its spot for a few seconds

## 2.0.1

- **Settings window:** remembers its size and place, and no longer jumps when it opens
- **Browser extension button:** opens the extensions page in the profile you used last (no more "who is using Chrome?" page), with short numbered steps
- **Local API settings:** now say what the token is for (only for your own scripts; the island command and the extension need none) and link to the guide
- **App name on the dots:** shows when you hover the dots themselves, not when you open the island
- **Hide Windows' volume popup (experimental):** now reacts the instant the popup appears, so it no longer flashes

## 2.0.0

- **App names on the dots:** hover the island to see which app uses the microphone or camera, beside the dot. Settings can also show the name by itself for 1, 2 or 3 seconds when an app starts (off by default)
- **Battery as an activity:** while the charger is plugged in and the battery is not full, the island shows the charge level like any other activity
- **Choose your pages:** Settings, Behavior, lets you turn each page of the open island on or off
- **App icons on notifications:** Windows notifications show the real icon of the app that sent them (loaded from the shell, only for plain app ids)
- **Volume and brightness:** a small bar while you change the volume or the laptop screen brightness
- **Hide Windows' volume popup (experimental, off by default):** hides Windows' own volume and brightness popup so only the island's bar shows. It relies on an undocumented shell window, so a Windows update may stop it working
- **Devices and network:** a short note when a Bluetooth or USB device connects or disconnects, and when the internet goes away or comes back
- **Do not disturb:** a small moon on the island while Do not disturb or a focus session is on
- **Clock and system page:** the time and date, with processor and memory load
- **Keyboard shortcut:** opens and closes the island from anywhere. Off by default and configurable (Ctrl+Alt+I to begin with); it uses Windows' own hotkey call, so no keyboard hook is installed
- **Browser extension:** the `extension/` folder has a small Chrome and Edge extension that tells the island which tab is playing, so web audio shows that site's icon instead of a letter. Settings has an install button that unpacks it with its token and opens the browser's extensions page
- **Local API:** scripts and apps can show their own live activities and alerts, and a browser extension can say which tab is playing. Off by default; it listens on 127.0.0.1 only and needs a secret token. The `island.cmd` command line beside the app does the same from a terminal. See [docs/API.md](docs/API.md)

## 1.13.0

- **Sharp on every monitor:** the island now follows each monitor's own display scale (per-monitor DPI), so it is no longer stretched and blurry on a screen with a different scale than the main one
- `--dev` no longer needs `--portable`

## 1.12.0

- **Screenshot alert:** a very small note, "Screenshot taken", when you take a screenshot with Print Screen or Win+Shift+S. It does not queue up or repeat for a burst of screenshots, and it can be turned off in Settings, Activities. It only notices that an image reached the clipboard from Windows' own screenshot tools: it never reads the picture and does not watch the keyboard
- **Tabs and options slide:** every tab bar and choice in Settings now has a pill that slides to the one you pick
- The language choice is now just **Auto**, English, Português, Español and Русский
- Sharper text in Settings (ClearType instead of grayscale smoothing)
- Fixed the spinning update icon turning around a point outside itself
- The Claude and Codex rows in Settings use their own marks
- `--dev` runs a build beside the installed copy, for testing

## 1.11.0

- **Check for updates** now shows what it is doing: a spinning icon and "Checking for updates…", then a download icon and "Download update 1.x" when one is found. Nothing is downloaded until you click. Automatic updates still install by themselves
- **Languages:** English, Portuguese, Spanish and Russian, picked automatically from Windows. Change it in Settings, System, Language
- **Inter** is now the font, bundled in the app (SIL Open Font License)
- **Smaller alerts:** notifications and alerts are about 20% smaller, with a Small or Normal choice in Settings, Appearance
- **Battery alerts** have their own icon (charging, low, full). Previews are in the README
- **Icons** on every row of the Settings window, and a really thin scroll bar
- **Defaults:** collapsed size 90%, expanded size 95%, distance from the edge 5 px (new installs; your own choices are kept)
- `--preview=Settings` opens the Settings window with sample data

## 1.10.1

- The Settings window now behaves like a tray flyout: it takes the focus (which closes the hidden-icons panel), slides up into the corner by the taskbar, stays above other windows until you click elsewhere, and Esc closes it
- Animated GIF at the top of the README, recorded from sample data (`scripts/render-gif.ps1`)

## 1.10.0

- **Codex icon:** the Codex logo replaces the old prompt symbol in the island
- **Usage ring color:** blue by default, like in Claude and Codex themselves, with Green and Purple in Settings, under Appearance. The rings still turn amber and red as the limit gets close
- **Settings window:** a black header with a close button instead of the gray Windows title bar (no minimize or maximize), and it opens higher, clear of the hidden-icons flyout
- The collapsed music view is narrower
- New README picture showing the collapsed and expanded states, and a blue Download button that stands out on the dark GitHub theme

## 1.9.0

- **Pages in the island:** when it is expanded, scroll the mouse wheel over it or click the dots to move between music, Claude (with Codex) and the timer. You can see Claude's limits and sessions without pausing the music
- **Timer page:** choose a length with - and +, start a countdown or a stopwatch, pause, resume and stop, all inside the island
- The expanded music view is shorter, with less empty space
- The compact Claude and Codex views are a little narrower

## 1.8.0

- **App icon** for the exe, the shortcuts and the Settings window, instead of the default Windows one
- **Settings window:** opens in the corner by the taskbar (and can be moved), with tabs on top (Activities, Behavior, Appearance, System) instead of one long page. Thinner scroll bar and smaller switches
- **Microphone dots:** smaller and softer, and the microphone is now also detected through Windows' audio sessions, which catches apps the previous method missed, such as dictation in some desktop apps

## 1.7.3

- Fixed the island briefly showing Claude as working, with a timer, every time the limits were read. The short-lived Claude Code started for the `/usage` read no longer counts as a chat

## 1.7.2

- The Codex section of the Claude panel now shows only while Codex is working, instead of whenever its files exist on the PC

## 1.7.1

- Fixed the expanded Claude panel cutting off the Codex section at the bottom

## 1.7.0

- **Timer and stopwatch** from the tray menu (**Timer**): a live activity in the island, with an alert when the countdown ends
- **Microphone and camera dots:** a small orange or green dot beside the island while an app uses them. Off with **Microphone and camera dots** in Settings
- **Battery alerts** on laptops: charger connected or removed, low battery (20% and 10%) and fully charged

## 1.6.0

- **Lighter app:** the tray icon and the monitor list now use Windows directly instead of Windows Forms. The download is about 10 MB smaller (78 MB to 68 MB) and the behavior is the same
- Memory stays around 40 MB, also with one island on each of three monitors

## 1.5.0

- **Codex** joins the island: a live activity with a timer while Codex works, its 5-hour and weekly limits under Claude's in the expanded panel, and a **Codex finished** alert. Read from the session files Codex keeps, without touching its login
- **Show Codex** and **Codex alerts** in Settings

## 1.4.1

- Fixed the **With the mouse** monitor mode: after moving to another screen the island flashed and then stayed invisible on every screen
- Arriving on a new screen counts as activity, so auto-hide waits its full time there

## 1.4.0

- **Monitor** in Settings: show the island on the primary monitor, on a specific one, on all of them at once, or on the one with the mouse, where it hops over as the cursor moves
- Fullscreen and maximized windows are now detected on each island's own monitor

## 1.3.0

- **Settings window** in the style of iOS Settings, with every option. Click the tray icon, choose **Settings…**, or open the shortcut while the island runs
- **Size:** separate sizes for the collapsed and the expanded island, from 80% to 130%
- **Position:** distance from the edge and horizontal position
- The tray menu keeps only the quick actions

## 1.2.0

- **Auto-hide when idle:** the island hides after it has shown nothing for 5 seconds to 5 minutes, and comes back with new activity or when the mouse reaches its spot. Off by default
- **Alert duration:** choose how long Claude alerts, notifications and app messages stay on screen
- **Hide paused music after:** choose how long a paused song stays, from at once to a minute
- Values typed in `settings.json` are kept within sensible bounds

## 1.1.0

- **Empty island** in the tray menu: the collapsed island stays a plain pill and no longer grows while music plays or Claude works. Hover or click it to see the activities. Alerts and notifications keep following their own options

## 1.0.2

- Notification text is read more defensively: XML definitions (DTDs) are refused, and oversized notifications and texts are cut, since any app or website can send a notification

## 1.0.1

- Updates are signed with the same key as Claude Usage Taskbar. Each update file now names its app, and the island rejects any file meant for another app
- Copies of 1.0.0 cannot update to this version by themselves: download it once from this release

## 1.0.0

First release.

- Signed automatic updates from GitHub releases: the island checks every hour, verifies the signature and the file's hash, and restarts into the new version when you are not using it. **Automatic updates** and **Check for updates** are in the tray menu
- A paused song leaves the island after 5 seconds instead of 30
- Everything from the previews: music, Claude Code activity and limits, alerts, Windows notifications, the installer and spring animations

## 0.2.1

- Music follows whichever player is actually playing. Before, a paused player could stay on the island for several seconds after another one started
- Web pages that play audio without artwork, such as a WhatsApp voice message, show a tile with the page's initial instead of the browser logo

## 0.2.0

- Reads Claude's limits by itself through Claude Code's `/usage` command, so Claude Usage Taskbar is no longer needed. Its numbers are still used when they are fresher
- Windows notifications in the island, off by default. The Claude app's own toasts are skipped while the island's Claude alerts are on
- The Claude spark plays a smooth thinking animation while Claude works
- Installer: Start menu and Desktop shortcuts, start with Windows, an entry in Windows' app list and an uninstaller. `--portable` runs without installing
- The exe runs without .NET installed
- About 40 MB of memory instead of 166 MB, by drawing the island on the CPU
- Roadmap in `docs/ROADMAP.md`

## 0.1.0

First preview.

- An island at the top of the screen that morphs between idle, compact and expanded states with spring animations
- Music from any player in the Windows media controls: artwork, an equalizer tinted by the artwork, a progress bar you can click to seek, and play, pause, next and previous
- Claude Code live activity: how long Claude has been working, when it waits for you, and idle sessions
- Claude usage rings for the 5-hour and weekly limits, read from Claude Usage Taskbar
- Alerts when Claude finishes a task or needs you
- A second activity splits off into a bubble beside the island
- Shrinks to a thin line when a maximized window is in front and hides in fullscreen
- Tray menu with top or bottom position, start with Windows and what to show
- English and Brazilian Portuguese
