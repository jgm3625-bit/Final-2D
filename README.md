# GDIM 31 Final: 2D
## Devlogs
### Milestone 1
1. There were so much technical problems that I struggled, but the one I have partially succeeded, but most felt proud of is the checklist in the HUD. It was confusing at first, because the checklist isn't just one script. It's spread out across several: GameController for the List<GameObject>, which sends to HUD with _hud.SetRequiredItems, then uses a "for" loop to "Instantiate" to make ChecklistItemUI prefab for each item. It was just a lot of back and forth between script and Inspector. The worst part I couldn't tell which part was broken, because nothing was shown on screen.

So, I used Debug.log to track which script the code was reaching. I put a log inside: Player.Kick, Kickattack.OnTriggerEnter2D, Kickable.Kick, and HUD.SetRequiredItems, then pressed play. I found that kick object never turned  on, because the _kickLeft and _kickRight slots were pointing at the wrong objects. I also found NullReferenceException because my _checklistItems list in HUD was never created, so I fixed it with a new List<ChecklistItemUI>(). I learned that HUD.KickedItem compares objects, so the items in _requiredItems have to be the actual objects in the scene, not prefabs. The Debug method helped track easier, but I did use AI to help me along to fix any minors mistakes in my code along the way. The only time I was grateful for AI was when my HUD script got corrupted. I couldn't get it back, but I had the script saved before in the AI. So, I was able to retrieve it back by making a NewHUD script and use that instead as my HUD

### Milestone 2
Today I worked on polishing my game and the hardest part was the checklist UI. I wanted each row to show the item's rarity, so I added a public property Rarity to kickable that exposes the private _rarity enum value, then used it in ChecklistItemUI.SetItem to set a TextMeshPro label with Rarity.ToStrint(). I first got a compile error where it says, "already defines a member called SetItem", because I had left the original skeleton method in the file. So, I deleted the duplicate and kept the one version. Then, while adjusting the layout, one of my Rect Transforms showed a red X, the rows disappeared, and I couldn't edit the width and height because a Vertical Layout Group was driving those values. 
I decided to rebuild the checklist from scratch. I built the ChecklistItem row outside the layout group, added the ChecklistItemUI script, filled in its slots, saved it as a prefab, and reconnected it to HUD through the _checklistParent and _checklistItemPrefab fields. After that, the HUD.SetRequiredItems loop spawned the rows correctly again. I also updated the HUD.UpdatePointsText to show the points for each rarity with the rubric multipliers (x1, x2, x3), and changed GameController.EndGame to calculate the total the same way. Later I fixed the lag in my Animator by turning off the Exit Time and setting the Transition Duration to 0 on the transition into the Jumping and Kick states, and I set up a Platform Effector 2D so the cat can jump up through platforms and land on top. 

## Playtesting Reports
### Milestone 1
#### Report 1
One playtest I really liked is this Alice and Wonderland theme. It had the proper function of kick, walk, run, and idle. But, it was really cool to see someone make a whole new avatar and animate it as their own without using the standard cat animation.

#### Report 2
Another playtest is just the same where it had all the proper animation, and check off list worked as intended, but I noticed a streak of colored line that followed the player as it moved, almost like a glitch on the player. Though, it worked as intended.

### Milestone 2
#### Report 1
One playtest I found really cool is the design choice. The jumping animation is full of fire upward motion, and when hitting the objects, it moves slowly then knocks them off with gravity. Although we all have the same rubric and objective, it was a different experience. Overall, the animation is smooth, and the brown glitch does come by, but overall the timer, checklist, and the score for the items are there.

#### Report 2
Another playtest I have done felt a bit more clunky, and actually had similar issues to mine when it comes to the animation where it would lag a bit. But overall, it had what the rubric needed. It was cool to see the player have a bit more gravity in their jumps, so it felt alive, and a design choice to make their platform not jump-through.

## Open-Source Assets
- [Interior sprites](https://rcpstd.itch.io/interior-tileset-asset-pack-16x16)
- [Ninja cat sprites](https://opengameart.org/content/cat-fighter-sprite-sheet)
- [Food sprites](https://ghostpixxells.itch.io/pixelfood)
- [More food and item sprites](https://ipixl.itch.io/pixel-art-items-part-1)
