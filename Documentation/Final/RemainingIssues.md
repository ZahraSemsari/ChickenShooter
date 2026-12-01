# Remaining issues and manual checks

- Open Assets/Scenes/MainMenu.unity in Unity 6000.6.3f1, let importing and compilation finish, and enter Play Mode.
- Perform one uninterrupted human playthrough to judge balance, readability and attack telegraphs. Automation accelerates the campaign and directly resolves ordinary targets and boss health to exercise flow; it does not demonstrate that a person can clear the campaign without assistance.
- Visually review parallax, boss and weapon graphics, bloom, white hit flashes, particles and screen shake. Review sound balance with headphones, test the master-volume slider and listen to all stage tracks and cues. Automated coverage verifies setup and behavior without assessing appearance or sound quality.
- Click menus with the mouse and check the layout in your normal Game View aspect ratios. Automated menu checks invoke the actual Unity UI event callbacks.
- The game uses a single local checkpoint. Continue resumes the saved round at its beginning. A checkpoint in the final round restarts that round's ordinary enemies before its boss. Defeat returns the current stage to round one and restores three lives. It preserves the other statistics because the assignment does not specify resetting them.
- Submission remains separate. Do not use any old Part 1 binary as the final game. When requested, capture screenshots, prepare the repository link, create the Windows x86_64 build and package the required archive for the course.

No package changes or new standalone output were made.
