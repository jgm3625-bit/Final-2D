# GDIM 31 Final: 2D
## Devlogs
### Milestone 1
1. There were so much technical problems that I struggled, but the one I have partially succeeded, but most felt proud of is the checklist in the HUD. It was confusing at first, because the checklist isn't just one script. It's spread out across several: GameController for the List<GameObject>, which sends to HUD with _hud.SetRequiredItems, then uses a "for" loop to "Instantiate" to make ChecklistItemUI prefab for each item. It was just a lot of back and forth between script and Inspector. The worst part I couldn't tell which part was broken, because nothing was shown on screen.

So, I used Debug.log to track which script the code was reaching. I put a log inside: Player.Kick, Kickattack.OnTriggerEnter2D, Kickable.Kick, and HUD.SetRequiredItems, then pressed play. I found that kick object never turned  on, because the _kickLeft and _kickRight slots were pointing at the wrong objects. I also found NullReferenceException because my _checklistItems list in HUD was never created, so I fixed it with a new List<ChecklistItemUI>(). I learned that HUD.KickedItem compares objects, so the items in _requiredItems have to be the actual objects in the scene, not prefabs. The Debug method helped track easier, but I did use AI to help me along to fix any minors mistakes in my code along the way. The only time I was grateful for AI was when my HUD script got corrupted. I couldn't get it back, but I had the script saved before in the AI. So, I was able to retrieve it back by making a NewHUD script and use that instead as my HUD

2. One playtest I really liked is this Alice and Wonderland theme. It had the proper function of kick, walk, run, and idle. But, it was really cool to see someone make a whole new avatar and animate it as their own without using the standard cat animation. Another playtest is just the same where it had all the proper animation, and check off list worked as intended, but I noticed a streak of colored line that followed the player as it moved, almost like a glitch on the player. Though, it worked as intended.

### Milestone 2
TODO.

## Playtesting Reports
### Milestone 1
#### Report 1
TODO.

#### Report 2
TODO.

### Milestone 2
#### Report 1
TODO.

#### Report 2
TODO.

## Open-Source Assets
- [Interior sprites](https://rcpstd.itch.io/interior-tileset-asset-pack-16x16)
- [Ninja cat sprites](https://opengameart.org/content/cat-fighter-sprite-sheet)
- [Food sprites](https://ghostpixxells.itch.io/pixelfood)
- [More food and item sprites](https://ipixl.itch.io/pixel-art-items-part-1)
