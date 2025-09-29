# 🎮 Scene Layout - Suika Game

Ce document illustre la disposition visuelle de la scène du jeu.

## 📐 Vue d'ensemble de la Scène (Coordonnées Unity)

```
                        Y = 4.5
  ════════════════════════════════════════════════════
                          
                      Y = 4.0
              ╔═══════════════════╗
              ║   FRUIT DROPPER   ║  ← FruitDropper + SpawnPoint
              ╚═══════════════════╝
                  (Move A/D)
                      ↓
                      
  ════════════════════════════════════════════════════
                      Y = 3.0       ← TOP BOUNDARY (Game Over Line)
                                      Trigger Zone
                                      
                      Y = 2.0
                                      
  ║                   Y = 1.0                        ║
  ║                                                  ║
  ║                   Y = 0.0       🍒 🍓           ║
  ║    LEFT                              RIGHT       ║
  ║    WALL            Y = -1.0                WALL  ║
  ║                                                  ║
  ║   X=-3            Y = -2.0               X=3    ║
  ║                                                  ║
  ║                   Y = -3.0      🍊 🍎           ║
  ║                                                  ║
  ║                   Y = -4.0                       ║
  ║                                                  ║
  ╚═══════════════════════════════════════════════════
                      Y = -5.0      ← BOTTOM WALL
```

## 🎯 Positions Exactes des GameObjects

### Gameplay Objects

```yaml
FruitDropper:
  Position: (0, 4, 0)
  SpawnPoint (child): (0, 0, 0) local → (0, 4, 0) world
  Boundaries: X entre -2.5 et 2.5

TopBoundary:
  Position: (0, 3, 0)
  Size: 5 units de large, 0.1 units de haut
  Trigger: YES

Container:
  Position: (0, -3, 0)
  Purpose: Parent de tous les fruits tombés

LeftWall:
  Position: (-3, 0, 0)
  Scale: (0.2, 10, 1)

RightWall:
  Position: (3, 0, 0)
  Scale: (0.2, 10, 1)

BottomWall:
  Position: (0, -5, 0)
  Scale: (6, 0.2, 1)
```

## 🍎 Tailles des Fruits

```
Cherry           ●  Scale: 0.3
Strawberry       ⬤  Scale: 0.4
Raspberry        ⬤  Scale: 0.5
Orange           ⬤  Scale: 0.6
Apple            ⬤  Scale: 0.7
Apricot          ⬤  Scale: 0.8
Grapefruit       ⬤  Scale: 0.9
Honeydew Melon   ⬤  Scale: 1.0
Watermelon       ⬤  Scale: 1.2
```

## 🎨 Couleurs des Fruits

```
Cherry:         RGB(255,   0,   0)  🔴 Rouge vif
Strawberry:     RGB(255,  51,  51)  🔴 Rouge clair
Raspberry:      RGB(204,   0, 102)  💜 Rose foncé
Orange:         RGB(255, 128,   0)  🟠 Orange
Apple:          RGB(255, 204,   0)  🟡 Jaune
Apricot:        RGB(255, 153,  51)  🟠 Orange clair
Grapefruit:     RGB(255, 230,  77)  🟡 Jaune clair
Honeydew Melon: RGB(179, 255,  77)  🟢 Vert-jaune
Watermelon:     RGB( 26, 204,  26)  🟢 Vert
```

## 🖥️ UI Layout (Canvas)

```
┌─────────────────────────────────────────────────────┐
│  Score: 0                          Best: 0          │  ← Top
│                                                     │
│                                                     │
│                    [GAME AREA]                      │
│                                                     │
│                                                     │
│                                                     │
│                                                     │
└─────────────────────────────────────────────────────┘

Canvas Anchors:
- ScoreText: Top-Left (-800, 450)
- HighScoreText: Top-Right (800, 450)
```

### Game Over Panel (Overlay)

```
┌─────────────────────────────────────────────────────┐
│                                                     │
│            ╔═══════════════════════╗                │
│            ║                       ║                │
│            ║    GAME OVER         ║                │
│            ║                       ║                │
│            ║  Final Score: 150     ║                │
│            ║  High Score: 200      ║                │
│            ║                       ║                │
│            ║   ┌──────────────┐    ║                │
│            ║   │   RESTART    │    ║                │
│            ║   └──────────────┘    ║                │
│            ║   ┌──────────────┐    ║                │
│            ║   │     QUIT     │    ║                │
│            ║   └──────────────┘    ║                │
│            ║                       ║                │
│            ╚═══════════════════════╝                │
│                                                     │
└─────────────────────────────────────────────────────┘
```

## 🎮 Zone de Jeu Détaillée

```
      X: -2.5            0            2.5
        ↓                ↓              ↓
        
Y: 4  ┊      [Fruit Dropper Range]      ┊
      ┊◄─────────────────────────────────►┊
      ┊                                   ┊
      ┊         🍒 (preview)              ┊
      ┊            ↓ Drop                 ┊
- - - ┊- - - - - - - - - - - - - - - - - ┊- - -  Y: 3 (TOP BOUNDARY)
      ┊                                   ┊       ⚠️ Game Over Zone
      ┊                                   ┊
      ┊    🍓                             ┊
Y: 2  ┊                                   ┊
      ┊                    🍒             ┊
      ┊          🍎                       ┊
Y: 1  ┊                                   ┊
      ┊    🍊         🍊                  ┊
      ┊                                   ┊
Y: 0  ┊                    🍓             ┊
      ┊              🍎                   ┊
      ┊    🍒    🍒              🍓       ┊
Y:-1  ┊                                   ┊
      ┊         🍎     🍎                 ┊
      ┊    🍓              🍊             ┊
Y:-2  ┊                                   ┊
      ┊                                   ┊
      ┊    🍊    🍎    🍊    🍓    🍒    ┊
Y:-3  ┊                                   ┊  ← Container position
      ┊    🍓    🍊    🍎    🍊    🍓    ┊
      ┊                                   ┊
Y:-4  ┊    🍒    🍓    🍒    🍎    🍊    ┊
      ┊                                   ┊
      ════════════════════════════════════      Y:-5 (BOTTOM)
```

## 📊 Camera Setup

```yaml
Main Camera:
  Position: (0, 0, -10)
  Projection: Orthographic
  Size: 6 (ajuster selon préférence)
  Background: Couleur unie ou Skybox
  
Clear Flags: Solid Color
Background Color: (0.8, 0.9, 1.0) bleu ciel clair
                  ou (0.1, 0.1, 0.15) bleu nuit foncé
```

## 🔍 Zones Importantes

### Zone de Spawn
```
Position: Y = 4.0
Largeur: 5 units (X: -2.5 à 2.5)
Purpose: Où les fruits apparaissent
```

### Zone de Jeu Safe
```
Position: Y = -5.0 à Y = 3.0
Largeur: 6 units (X: -3.0 à 3.0)
Purpose: Zone où les fruits peuvent exister sans déclencher game over
```

### Zone de Danger
```
Position: Y = 3.0 et au-dessus
Purpose: Si un fruit reste ici > 2 secondes → Game Over
```

### Zone de Collecte
```
Position: Y = -5.0 à Y = 0.0
Purpose: Où les fruits s'accumulent principalement
```

## 🎯 Flux Visuel du Gameplay

```
1. Spawn
   ┌─────┐
   │ 🍒  │  ← Apparaît au SpawnPoint (Y = 4)
   └─────┘
      ↓
      
2. Mouvement (Input A/D)
   ┌─────┐      ┌─────┐      ┌─────┐
   │ 🍒  │  →   │     │  ←   │  🍒 │
   └─────┘      └─────┘      └─────┘
      ↓            ↓            ↓
      
3. Drop (Input Space)
   ┌─────┐
   │     │
   └──↓──┘
     🍒    (Kinematic → Dynamic)
     ↓
     
4. Chute
     🍒
     ↓
     ↓
   ║ 🍒 ║
   ║  ↓  ║
   ║  ↓  ║
   ╚════╝
     
5. Collision & Fusion
   🍒 + 🍒  →  ✨ 🍓 ✨
   (Score +1)
   
6. Accumulation
   ╔════════════════╗
   ║                ║
   ║    🍎    🍊    ║
   ║  🍓  🍒  🍓    ║
   ║ 🍒 🍊 🍎 🍓 🍒 ║
   ╚════════════════╝
   
7. Game Over (si trop haut)
   ═══════════════════  ← Y = 3 (Boundary)
        🍒 🍓         ⚠️ Au-dessus pendant 2s
   ───────────────────
```

## 🏗️ Hiérarchie de la Scène

```
Scene: one-player-scene
│
├── 📦 GameManager (0, 0, 0)
│
├── 📦 UIManager (0, 0, 0)
│
├── 📦 AudioManager (0, 0, 0)
│
├── 🎮 FruitDropper (0, 4, 0)
│   └── 📍 SpawnPoint (0, 0, 0) local
│
├── 📦 Container (0, -3, 0)
│   └── (Fruits créés dynamiquement ici)
│
├── 🚫 TopBoundary (0, 3, 0)
│
├── 🧱 Walls
│   ├── LeftWall (-3, 0, 0)
│   ├── RightWall (3, 0, 0)
│   └── BottomWall (0, -5, 0)
│
├── 📷 Main Camera (0, 0, -10)
│
├── 💡 Directional Light (optionnel)
│
└── 🖼️ Canvas (UI)
    ├── ScoreText
    ├── HighScoreText
    └── GameOverPanel (désactivé au début)
        ├── Background (semi-transparent)
        ├── GameOverText
        ├── FinalScoreText
        ├── RestartButton
        └── QuitButton
```

## 🎨 Rendu Visuel Final

```
┌─────────────────────────────────────────────────────────┐
│ Score: 127                            Best: 250         │
│                                                         │
│                         🍒                              │
│ ┊                       ↓                            ┊  │
│ ┊ - - - - - - - - - - - - - - - - - - - - - - - - - ┊  │
│ ┊                                                    ┊  │
│ ┊                                                    ┊  │
│ ┊                    🍓                              ┊  │
│ ┊          🍎                                        ┊  │
│ ┊                           🍒                       ┊  │
│ ┊                                                    ┊  │
│ ┊    🍊              🍊                              ┊  │
│ ┊                                   🍓               ┊  │
│ ┊                                                    ┊  │
│ ┊         🍎                    🍎                   ┊  │
│ ┊    🍓                                      🍊      ┊  │
│ ┊                                                    ┊  │
│ ┊    🍊    🍎    🍊    🍓    🍒                      ┊  │
│ ┊    🍓    🍊    🍎    🍊    🍓                      ┊  │
│ ┊    🍒    🍓    🍒    🍎    🍊                      ┊  │
│ ╚════════════════════════════════════════════════════╝  │
└─────────────────────────────────────────────────────────┘
```

## 📝 Notes de Layout

1. **Zone de jeu** : 6 units de large × 9 units de haut
2. **Ratio** : Approximativement 2:3 (portrait-ish)
3. **Camera Size** : 6 units pour voir toute la zone
4. **Margins** : 0.5 unit de chaque côté (murs)
5. **Safe Zone** : Entre les murs et sous la boundary

## ✅ Checklist Visuelle

Vérifiez visuellement :
- [ ] Les murs sont visibles sur les côtés
- [ ] La ligne de boundary (rouge recommandé) est visible
- [ ] Le dropper peut se déplacer dans toute la largeur
- [ ] Les fruits ne sortent pas de la caméra
- [ ] Le UI est lisible et bien positionné
- [ ] Le panneau game over couvre tout l'écran

---

**💡 Astuce** : Utilisez le Scene Gizmos dans Unity pour voir les colliders et triggers !
