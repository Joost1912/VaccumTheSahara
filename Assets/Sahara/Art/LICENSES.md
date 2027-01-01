# Third-party assets
Everything in `Models/`, `Textures/` and `Sky/` comes from Poly Haven (https://polyhaven.com) and is CC0:
free for any use, including commercial, no attribution required. The folder name is the asset's id,
so the source page is https://polyhaven.com/a/<folder name>. The sky is `kloofendal_48d_partly_cloudy_puresky`.
`ms.png` files were packed from the originals (R metal, G occlusion, A smoothness).

## Cleaner and loose sand
`Crew/crew.fbx` was modelled for this game (Blender script: `Crew/Source~/build.py`). The fabrics in
`Crew/Fabrics/` come from Poly Haven and are CC0 as well; the folder name is the asset's id.

## Outpost
`Base/base.fbx` was modelled for this game (Blender script: `Base/Source~/base.py`). The lettering on the signs
uses the font Paytone One, SIL Open Font License 1.1; font and licence text are in `Base/Source~/font/`.

## Machines and upgrades
`Gear/gear.fbx` was modelled for this game (Blender script: `Gear/Source~/gear.py`). The upgrade terminal uses the
font Paytone One, SIL Open Font License 1.1 (`Resources/Fonts/PaytoneOne-OFL.txt`).

## Tools, sand wave and music note
`Tools/tools.fbx` was modelled for this game (Blender script: `Tools/Source~/tools.py`; it needs `Base/Source~/base.py`).

## Mascots, title logo and menu backdrop
`Cast/cast.fbx` and `Resources/Menu/logo.png` were made for this game after the team's own reference picture
(Blender scripts: `Cast/Source~/`). The logo lettering uses Paytone One, SIL Open Font License 1.1.

## Giant picture under the sand
`Resources/Picture/ground.bytes` (PNG, 1024 x 576) was made from a picture supplied by the project owner.

## Finds, museum, casino and helpers
`Fun/fun.fbx` was modelled for this game (Blender script: `Fun/Source~/fun.py`; it needs `Base/Source~/base.py` and `Crew/Source~/build.py`).

## Sounds and music
Everything in `Resources/Sounds/` was synthesised for this game with `Fun/Source~/sounds.py` (Python + numpy, no samples).

## Steamworks.NET
Package `com.rlabrecque.steamworks.net` by Riley Labrecque, MIT licence (https://github.com/rlabrecque/Steamworks.NET). It contains Valve's `steam_api` libraries, which belong to the Steamworks SDK.
