# Quiz Master – Unity 2D QuizGame

A clean, multiple-choice quiz game developed as part of the **Complete C# Unity Game Developer 2D** course (GameDev.tv / Udemy).  
The project demonstrates core Unity UI workflows, data-driven design with ScriptableObjects, basic game flow management, and responsive user interaction.

## Project Overview

Quiz Master is a single-player 2D quiz application where players answer a series of multiple-choice questions within a time limit.  
Correct answers increase the score; the game ends when all questions are answered or time runs out, displaying final results with an option to replay.

### Key Learning Objectives Demonstrated

- Unity UI system (Canvas, TextMeshProUGUI, Buttons, Sliders, Images)
- ScriptableObjects for storing reusable question data (question text, answers, correct index)
- C# fundamentals: Lists, Arrays, for-loops, getter methods, events
- Scene management and reloading
- Simple state machines / game manager pattern
- UI feedback (button states, timer visualization, score tracking)

## Features

- Multiple-choice questions with four answer options
- Randomized or sequential question order
- Per-question countdown timer with visual fill bar
- Real-time score tracking
- End-screen summary (final score, replay button)
- Data-driven design: questions stored as ScriptableObject assets (easy to expand or modify without code changes)
- Clean separation of concerns (UI, GameManager, Question data)

## Technologies & Versions

- **Engine**: Unity 2021.1+ (course originally built here; compatible with Unity 6 as of 2025/2026 updates)
- **Language**: C# (modern syntax used in course)
- **UI**: TextMeshPro, uGUI (Canvas Scaler + Layout Groups)
- **Assets**: Minimal – sprites for button states, background, timer fill

## LICENSE Music

- ZHRØ - 688767__zhr__sad-piano-music.wav
You are allowed to: Share/edit/remix/use/integrate this song in any project as long as the appropriate credits are given or if the project remains private. Failing to comply will result in your project, any type, being taken down. For questions feel free to send me. Website: https://freesound.org/people/ZHR%C3%98/sounds/688767/
- Producing_RayLite - 700641__producing_raylite__incorrect-buzzer website: https://freesound.org/people/Producing_RayLite/sounds/700641/
  No Known License
- bwg2020 - 456162__bwg2020__correct-2
  No Known License

  Nick_Simon-Adams - 647614__nick_simon-adams__piano-background-5
  Free to use - Website: https://freesound.org/people/Nick_Simon-Adams/sounds/647614/

No external packages are required beyond Unity's built-in features and TextMeshPro (imported via Package Manager).

