Starve or Survive:

You have 5 creatures, feed them to keep them alive. But be careful! you have limited food and the evil cubes can steal it and leave your creatures starving. To win at least one creature must survive for 90 secs.



HOW TO PLAY:

Left click: Place a creature

Right click: Place a food





UNITY EVENTS:

* OnTimeChanged: is the timer in the HUD. Invoked by GameManager, listened by GameHUD.
* OnCreaturesCountChanged: how many creatures are alive, is Creatures in the HUD. Invoked by GameManager, listened by GameHUD.
* OnFoodLeftChanged: how many foods you have left, is Food Left in the HUD. Invoked by GameManager, listened by GameHUD.
* OnWon/ OnLost: Shows "You win!" or "You Lose! and the restart button. Invoked by GameManager, listened by GameHUD.
* OnFoodSpawned: Invoked by FoodSpawner when food is spawned and listened by GameManaget to update de the food left.





NOTES:



I used the scripts Rafael gave us on the last class, so there are a few things in it that I'm not using in my game. 

