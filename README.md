# Simulation-êtres-vivants
## Introduction
Dans le cadre de l'atelier application, nous avons dû réaliser un projet C# en MonoGame.
Ce projet permet de simuler le cycle de vie d'espèces animals ainsi que la chaîne alimentaire

## Prérequis
* Windows
* Visual Studio, ou tout autre outil de développement.
* .NET 9.0

## Installation
1. Télécharger le projet
2. Ouvrer les terminal et dans le projet, entrer ceci:
```` bash
dotnet tool restore
dotnet build
dotnet run
````
3. À l’aide d'un outil adapté (Visual Studio, VSCode, etc.), ouvrez le projet.
4. Exécuter celui-ci

## Commandes
- Touches ↑ et ↓: Sélectionner une option du menu.
- Touche Enter: Confirmer l'option.
- Touches ← et →: Changer l'élément à poser.
- Touches Q: Accélérer la croissance ainsi que les mouvements des animaux
- Clique gauche: Poser un élément dans l'espace de simulation

## Architecture du projet
    Simulation-etres-vivants
    ├───Documentation
    │   └───includes
    │       ├───img
    │       └───logo_default
    └───Simulation
    ├───.vs    
    │   ├───ProjectEvaluation    
    │   └───Simulation_etre_vivant    
    │       ├───CopilotIndices    
    │       │   └───17.14.1700.50054    
    │       ├───DesignTimeBuild    
    │       ├───FileContentIndex    
    │       ├───v17    
    │       │   └───TestStore    
    │       │       └───0    
    │       └───v18    
    ├───Simulation_etre_vivant    
    │   ├───.config        
    │   ├───.vscode    
    │   ├───bin    
    │   │   └───Debug    
    │   │       └───net9.0-windows
    │   │           └───Content
    │   │               └───Font
    │   ├───Class
    │   │   ├───Entite
    │   │   ├───Input
    │   │   ├───Menu
    │   │   └───Renderer
    │   ├───Content
    │   │   ├───bin
    │   │   │   └───Windows
    │   │   │       └───Content
    │   │   │           └───Font
    │   │   ├───Font
    │   │   └───obj
    │   │       └───Windows
    │   │           └───net9.0-windows
    │   │               └───Content
    │   │                   └───Font
    │   └───obj
    │       └───Debug
    │           └───net9.0-windows
    │               ├───ref
    │               └───refint
    ├───Test
    │   ├───bin
    │   │   └───Debug
    │   │       └───net9.0-windows
    │   │           ├───Content
    │   │           │   └───Font
    │   │           ├───cs
    │   │           ├───de
    │   │           ├───es
    │   │           ├───fr
    │   │           ├───it
    │   │           ├───ja
    │   │           ├───ko
    │   │           ├───pl
    │   │           ├───pt-BR
    │   │           ├───ru
    │   │           ├───tr
    │   │           ├───zh-Hans
    │   │           └───zh-Hant
    │   └───obj
    │       └───Debug
    │           └───net9.0-windows
    │               ├───ref
    │               └───refint
    └───TestResults
        ├───Deploy_Admin 20261118T151341_19024
        │   ├───In
        │   │   └───DESKTOP-4QDNO1O
        │   └───Out
        ├───Deploy_Admin 20261118T151412_14288
        │   ├───In
        │   │   └───DESKTOP-4QDNO1O
        │   └───Out
        ├───Deploy_Admin 20261119T082438_21196
        │   ├───In
        │   │   └───DESKTOP-4QDNO1O
        │   └───Out
        ├───Deploy_Admin 20261119T083338_20752
        │   ├───In
        │   │   └───DESKTOP-4QDNO1O
        │   └───Out
        ├───Deploy_Admin 20261119T083654_6648
        │   ├───In
        │   │   └───DESKTOP-4QDNO1O
        │   └───Out
        ├───Deploy_Admin 20261119T083757_21448
        │   ├───In
        │   │   └───DESKTOP-4QDNO1O
        │   └───Out
        └───Deploy_Admin 20261125T135324_20336
            ├───In
            │   └───DESKTOP-4QDNO1O
            └───Out
