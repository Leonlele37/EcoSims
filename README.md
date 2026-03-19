# GameLab Project Repository

|  General Info  | |
| ---|---|
| Title | EcoSims |
| Target Platform(s) | Windows |
| Engine Version | Unity 2023.2.20f1|

### Ecosims

The EcoSims project is an interactive, agent-based simulation 
modeling the interaction between human settlements and a natural forest ecosystem. 
Players manage a primitive settlement, making strategic decisions
about resource gathering, hunting, and expansion while striving
to maintain the ecological balance. The simulation features
dynamic interactions among vegetation, prey, predators, and
humans within a 2D tile-based world, with behaviors and life
cycles governed by configurable parameters. A biodiversity
index and real-time population graphs provide insights into
complex ecological relationships. EcoSims combines engaging
gameplay with educational value, raising awareness of the
impacts of human activity on natural environments

### Outside packages used/referenced
Animal sprites "MiniFolks Forest Animals"
-Source: Lyaseek, https://lyaseek.itch.io/miniffanimals

Tiles "Ground Tiles v3"
-Source: PixelLifeStudio, https://pixellifestudio.itch.io/ground-textures-32x32-tileset-v3 

UIGridRenderer and UILineRenderer
-Referenced source: Game Dev Guide, video "Creating a UI Line Renderer in Unity" https://www.youtube.com/watch?v=--LB7URk60A
-Own contribution: making the grid produce fewer meshes after a certain threshold and scaling the lines accordingly

UILabeler
-Referenced source: CodeMonkey, video "Unity Tutorial - Create a Graph: Axis Separators" https://www.youtube.com/watch?v=YVgMyQ3FWjI

GridController
-Referenced source: https://lukashermann.dev/writing/unity-highlight-tile-in-tilemap-on-mousever/
Own contribution: Making the script also place objects and designate gathering tiles for the settlement
