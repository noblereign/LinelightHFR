# LinelightHFR
A BepInEx 5 plugin for [Linelight](https://store.steampowered.com/app/469790/Linelight/) which patches a couple things to look better at higher framerates.

Current patches:
- "Carts" (the player character, and enemies) now update their visuals on every frame, rather than being tied to the fixed 60hz update loop.

## Linelight at a high framerate?
By default, Linelight goes up to 60FPS on the PC version. You can change this yourself using [dnSpy](https://github.com/dnSpyEx/dnSpy/).

In dnSpy, open `Linelight\Linelight_Data\Managed\Assembly-CSharp.dll`. Then find `GameVisualProperties`. You'll see a field called `targetFrameRate`.

On the top left of the window, open `Edit > Edit Class (C#)`, then change the value from 60 to whatever you'd like. *(I personally chose 144.)*

Click **Compile**, then go to `File > Save All...` and hit **OK**.

When you next launch Linelight, it will run at the new framerate.