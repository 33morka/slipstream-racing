# Slipstream

A two-player split-screen time trial through a neon city. Race on a shared keyboard, take the jumps and pass every checkpoint in order. The first driver across the line wins.

![Driving on Azure Shift](Media/AzureShift.png)

## Play in Unity

Open the repository root in Unity Hub using Unity 2022.3.62f3. Open `Assets/Scenes/MainMenu.unity` and press **Play**. Select a course with the arrow keys and Enter or use the mouse. Press Esc to pause or return.

| Action | Left player | Right player |
|---|---|---|
| Accelerate | W | Up |
| Brake or reverse | S | Down |
| Steer | A and D | Left and Right |
| Drift while steering | Left Shift | Right Shift |
| Reset to checkpoint | R | Backspace |

## Courses

**Azure Shift** has five checkpoints across 600 metres. Choose a landing lane before the alternating jumps and aim for either opening in each twin tunnel.

**Ember Station** has three checkpoints over 600 metres. Pick a lane through the speed traps and protect your lead with a shield.

![Racing through Ember Station](Media/EmberStation.png)

| Road sign | Effect |
|---|---|
| Cyan double chevron | Temporary acceleration |
| Amber launch arrows | Jump across the gap |
| Red minus | Temporary slowdown |
| Green shield | Clear a slowdown and block one slow tile within five seconds |

## Build

The project uses Unity's built-in render pipeline. **Slipstream → Check project** validates the three scenes, models, cameras, tiles, sound clips and shaders. **Slipstream → Build Windows player** produces a local 64-bit build at `Windows/Slipstream.exe`.

## Art and sound

- [Apex GT and Apex RS credits](Documentation/VehicleCredits.md) cover both adaptations of Eric Chadwick's [Car Concept](https://github.com/KhronosGroup/glTF-Sample-Assets/tree/main/Models/CarConcept), © 2024 Darmstadt Graphics Group GmbH, under [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/).
- The track uses Rob Tuytel's [Asphalt 02](https://polyhaven.com/a/asphalt_02) from Poly Haven, under [CC0](https://creativecommons.org/publicdomain/zero/1.0/).
- [Racing Sans One](https://github.com/google/fonts/tree/main/ofl/racingsansone) by Impallari Type is included with its [SIL Open Font License](Assets/StreamingAssets/RacingSansOne-OFL.txt).
- The road, gate, tunnel, tile and building meshes are original designs. The menu illustration and distant skyline use OpenAI ImageGen. The engine, pickup and impact effects use OpenAI Sound.
