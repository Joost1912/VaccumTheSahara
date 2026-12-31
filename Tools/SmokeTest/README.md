Automatic test for Vacuum the Sahara. Never run it inside this project: it deletes worlds and rebuilds the scene.
1. Copy the project (without Library/Temp) to another folder; set productName in its ProjectSettings.asset to VTSTest (separate saves).
2. Put SmokeTest.cs in Assets/TestOnly/Editor/ and run.sh, sheet.ps1 in the copy's root, create Shots/.
3. SMOKE_PART=menu|game bash run.sh (use two copies to run both at once). sheet.ps1 makes contact sheets from Shots/.
   SMOKE_PART=old only loads a world with id altewueste01.
SMOKE_PART=pic checks the giant picture, the pixel mapping and the finale.
PlayBot.cs + bot.sh <copy>: plays the whole game without graphics and prints the hours (BOT_SKILL=0.8, BOT_FUSS=6 is a normal player).
Play time is tuned in Assets/Sahara/Scripts/Terrain.cs (DuneHeight, FlatDunes, HighDunes).
Picture: Resources/Picture/ground.bytes is a PNG of exactly 1024 x 576 pixels (copy: Tools/ground-picture.png).
SMOKE_PART=fun checks finds, hotbar, museum, secret door, roulette and emotes; SMOKE_PART=fun2 bird's-eye view, helpers, cacti, rocks, mountains and saving.
SMOKE_PART=old needs altewueste01.world in the test copy's own save folder. fun2 also checks that the helpers work on their own, take naps and fill Rocco's box; game checks that a vehicle drives home after a minute.
BOT_PLAN=1: buys everything at the minutes listed in PlayBot.Plan (times BOT_PACE) and prints PLAN name|level|minute|percent|money: that is how prices and percent limits were found. BOT_LIMIT = longest real run time in seconds.
