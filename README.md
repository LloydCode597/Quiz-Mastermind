# Quiz Master | Unity 2D Trivia Game

Quiz Master is a single-player, multiple-choice trivia game developed using Unity and C#. Players test their general knowledge by answering randomized questions within a time limit, aiming to achieve the highest possible score.

Originally developed as part of the **Complete Unity 2D Developer (Archive)** course by GameDev.tv on Udemy, this project has been revisited and refined to demonstrate my understanding of Unity development, data-driven programming, UI design, debugging, and game flow management.

## 🎮 Project Overview

Quiz Master challenges players to complete a series of timed multiple-choice questions. Players receive immediate feedback after submitting an answer, while their score and overall progress are tracked throughout the game.

Once all questions have been completed, players receive their final score and have the option to replay the quiz.

## ✨ Features

- Single-player trivia gameplay
- Multiple-choice questions with four answer options
- Randomized question order without repetition
- Per-question countdown timer
- Visual timer and progress indicators
- Real-time percentage-based score tracking
- Skip question functionality
- Immediate feedback for correct and incorrect answers
- Background music and sound effects
- Final results screen with replay functionality
- Data-driven question management using ScriptableObjects
- Modular and organized C# scripts

## 🎮 Play the Game

[![Play on itch.io](https://img.shields.io/badge/Play%20on-itch.io-FA5C5C?style=for-the-badge&logo=itch.io&logoColor=white)](https://madallen.itch.io/quiz-master)

## 🕹️ How to Play

1. Select **Play** from the main menu.
2. Read the question and select one of the four available answers.
3. Submit your answer before the countdown expires.
4. Review the answer feedback before continuing.
5. Use the **Skip** button if you are unsure of an answer.
6. Complete all questions to receive your final score.
7. Replay the quiz to try to improve your performance.

### Controls

| Input | Action |
|---|---|
| Left Mouse Click | Select answers |
| Left Mouse Click | Interact with menu buttons |
| Skip Button | Skip the current question |
| Replay Button | Restart the quiz |

## 🛠️ Technologies & Tools

| Technology | Purpose |
|---|---|
| Unity 2022.3.7f1 | Game engine |
| C# | Gameplay programming |
| ScriptableObjects | Question data management |
| Unity UI (uGUI) | User interface development |
| TextMeshPro | Typography and text rendering |
| Unity Audio System | Music and sound effects |
| Git & GitHub | Version control |

## 📂 Project Architecture

The project separates its core systems into individual scripts to improve maintainability, readability, and scalability.

| Script | Responsibility |
|---|---|
| `Quiz.cs` | Question selection, answer validation, and gameplay logic |
| `QuestionSO.cs` | Storage and retrieval of question data |
| `ScoreKeeper.cs` | Score calculation and tracking |
| `Timer.cs` | Question countdown and feedback timing |
| `GameManager.cs` | Game progression and state management |
| `AudioManager.cs` | Background music and sound effect management |
| `EndScreen.cs` | Final score and results presentation |
| `MainMenu.cs` | Main menu and scene navigation |

### Data-Driven Design

Questions are stored as ScriptableObject assets containing:

- Question text
- Four possible answers
- Correct answer index

This approach separates question content from gameplay logic, allowing new questions to be created or existing questions to be modified directly through the Unity Inspector without changing the underlying code.

## 🧠 Development & Learning Objectives

This project demonstrates my experience with:

- Object-oriented programming in C#
- Modular programming and separation of responsibilities
- Arrays, lists, loops, and conditional logic
- ScriptableObjects and data-driven development
- Unity component-based architecture
- UI development and event handling
- Game state and scene management
- Timer-based gameplay mechanics
- Audio integration
- Debugging and troubleshooting
- Git-based version control

## 🔧 Post-Course Improvements

After completing the original course project, I began revisiting the prototype to improve its reliability, usability, and overall presentation for my game development portfolio.

The refinement process focuses on:

- Improving score calculation and tracking
- Refining the skip question system
- Handling skipped and timed-out questions consistently
- Preventing duplicate answer submissions
- Improving gameplay initialization
- Correcting question data and spelling errors
- Improving user interface scaling
- Reviewing asset licenses and attribution
- Preparing the game for public distribution

These improvements provide an opportunity to practice identifying technical issues, refactoring existing systems, and preparing a prototype for release.

## 🚀 Running the Project Locally

### Requirements

- Unity Hub
- Unity 2022.3.7f1 or a compatible editor version
- Git (optional)

### Installation

1. Clone or download this repository.
2. Open Unity Hub.
3. Select **Add Project from Disk**.
4. Navigate to the downloaded project folder.
5. Open the project using the appropriate Unity Editor version.
6. Allow Unity to import the required assets and packages.
7. Open the `MainMenu` scene located in `Assets/Scenes`.
8. Press the Play button in the Unity Editor.

## 📋 Future Improvements

Potential improvements for future versions include:

- Expanded trivia question bank
- Randomized answer positions
- Question categories
- Difficulty selection
- Personal high-score tracking
- Music and sound effect volume controls
- Keyboard support
- Enhanced user interface and animations
- More detailed results screen
- Browser-playable WebGL release

## 🎵 Asset Credits & Licensing

All third-party assets remain the property of their respective creators and are subject to their individual licenses.

### Background Music

| Asset | Creator | License |
|---|---|---|
| [Sad Piano Music](https://freesound.org/people/ZHR%C3%98/sounds/688767/) | ZHRØ | [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/) |
| [Piano Background 5](https://freesound.org/people/Nick_Simon-Adams/sounds/647614/) | Nick_Simon-Adams | [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/) |

### Sound Effects

| Asset | Creator | License |
|---|---|---|
| [Correct-2](https://freesound.org/people/bwg2020/sounds/456162/) | bwg2020 | [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/) |
| [Incorrect Buzzer](https://freesound.org/people/Producing_RayLite/sounds/700641/) | Producing_RayLite | [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/) |

Audio assets were obtained from [Freesound](https://freesound.org/).

### Fonts

| Font | Source | License |
|---|---|---|
| Oxanium | [Google Fonts](https://fonts.google.com/specimen/Oxanium) | SIL Open Font License 1.1 |

### Course Attribution

This project was originally developed as part of the **Complete Unity 2D Developer (Archive)** course by GameDev.tv on Udemy.

Special thanks to GameDev.tv and its instructors for providing the educational resources and foundation for this project.

## 👨‍💻 About the Developer

**Developer:** Lloyd Allen (MadAllen)

I am an aspiring game and software developer interested in creating interactive experiences while strengthening my programming, problem-solving, and game design skills.

Quiz Master is part of my growing game development portfolio and reflects my continued learning and practical experience with Unity and C#.

**Portfolio:** [View My Portfolio](https://lloydcode597.github.io/lloyd-portfolio/)

## 📌 Project Status

**Status:** Prototype Refinement / Pre-release

This project is being refined as a portfolio showcase, with an emphasis on reliable gameplay, maintainable code, and a complete player experience.

Feedback and suggestions are welcome.

![Unity](https://img.shields.io/badge/Unity-2022.3-black?style=flat-square&logo=unity)
![C#](https://img.shields.io/badge/Language-C%23-68217A?style=flat-square)
![Genre](https://img.shields.io/badge/Genre-Trivia-blue?style=flat-square)
![Status](https://img.shields.io/badge/Status-Pre--release-orange?style=flat-square)

---

*Developed with Unity and C# as part of my ongoing game development journey.*
