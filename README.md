# Gravity Test
A 2D gravity-based platformer built in Unity, where instead of jumping, you control the direction of gravity itself to navigate through levels.
## Story
Preparing for a mission to explore the interior of a newly discovered planet—which defies known laws of physics—by using existing knowledge within a specially designed simulation.<br>
(I wanted to provide a detailed explanation here because it was on my mind. Gravity actually applies to all four sides, but thanks to the rockets providing thrust, the gravitational pull in the direction of movement prevails. I should have made this clearer in the story.)
## Gameplay
Press W / A / S / D to instantly redirect gravity up, left, down, or right — the player character falls in that direction until hitting something or changing direction again.<br>
Boost platforms temporarily multiply gravity strength for being faster.<br>
Reduce platforms slow gravity down for precise, controlled movement.<br>
Reverse zones invert the current gravity direction while inside them or on enter.<br>
Moving death zones patrol back and forth (horizontally or vertically) and end the run on contact.<br>
## Tech Stack
Engine: Unity (2D, URP/Built-in — update based on your setup)<br>
Language: C#<br>
Physics: Unity's Rigidbody2D / Physics2D gravity system<br>
UI: TextMeshPro
## Project Structure
| Script | Responsibility |
|---|---|
| PlayerMoves | Core gravity-direction movement, state (boosting/reducing/reversed), sound |
| MovingDeathZone | Patrolling hazards (horizontal or vertical, set via Inspector) |
| BoostOrReduce | Platforms that modify gravity strength on contact |
| ReverseZone | Inverts gravity while the player is inside |
| Portal | Level completion / game over panel logic |
| DialogueController | Typewriter-style dialogue system |
| SkipLevel | Tracks deaths per level, offers a skip after a threshold |
| Constants | Centralized tags, PlayerPrefs keys, and scene names |
## Development Notes
This project went through a refactoring pass focused on:<br>
Merging duplicate scripts (separate horizontal/vertical hazards, separate boost/reduce platforms) into single, parameterized components using enums<br>
Replacing scattered FindObjectOfType calls with a singleton pattern for frequently accessed objects (player, portal, dialogue controller)<br>
Centralizing magic strings (tags, PlayerPrefs keys, scene names) into a single Constants class<br>
Encapsulating player state (isBoosting, isReducing, etc.) behind properties with controlled setters instead of public fields<br>
## Explanation
When I first wanted to edit the file, I created a copy and worked on that instead, as I didn't know how to use GitHub's features. I plan to manage my future projects by committing changes and updating them on GitHub. This project is the updated version of the Gravity Test project.
