# Changelog - Suika Game

All notable changes to this project will be documented in this file.

## [Phase 1 - Single Player] - 2025-09-29

### ✨ Added

#### Core Gameplay
- **GameManager.cs** : Gestionnaire principal du jeu
  - Système de score avec valeurs par type de fruit
  - Gestion du game over avec délai
  - Instanciation dynamique des fruits
  - Système singleton pour accès global

- **Fruit.cs** : Comportement des fruits
  - 9 types de fruits (Cherry à Watermelon)
  - Système de fusion quand deux fruits identiques se touchent
  - Détection de la ligne de game over
  - Système de drop avec physique 2D
  - États : kinematic avant drop, dynamic après

- **FruitDropper.cs** : Contrôleur de spawn et drop
  - Mouvement horizontal avec limites
  - Spawn aléatoire des 5 premiers types de fruits
  - Intégration avec Unity Input System
  - Délai entre chaque spawn

#### UI & Feedback
- **UIManager.cs** : Gestion de l'interface utilisateur
  - Affichage du score en temps réel
  - High score sauvegardé avec PlayerPrefs
  - Panneau de game over avec score final
  - Boutons de restart et quit

- **AudioManager.cs** : Gestion des sons et musique
  - Système de musique de fond en boucle
  - Sons pour : drop, fusion, game over
  - Sons différents par type de fusion
  - Contrôle du volume (musique et SFX)
  - Sauvegarde des préférences audio

#### Visual Effects
- **MergeEffect.cs** : Effet visuel lors de la fusion
  - Animation de scale avec courbe personnalisable
  - Fade out progressif
  - Support pour système de particules
  - Destruction automatique après l'effet

#### Utilities
- **TopBoundary.cs** : Détection de la ligne de game over
  - Trigger qui détecte les fruits qui dépassent
  - Log pour debug

- **FruitConfig.cs** : Configuration des fruits (ScriptableObject)
  - Données configurables par fruit
  - Support pour sprites personnalisés
  - Paramètres de physique

#### Editor Tools
- **FruitPrefabCreator.cs** : Outil d'éditeur Unity
  - Création automatique de tous les prefabs de fruits
  - Configuration des couleurs, tailles et masses
  - Génération individuelle ou en batch
  - Interface graphique dans Unity

### 📚 Documentation
- **README.md** : Documentation complète du projet
  - Explication des mécaniques de jeu
  - Guide de setup détaillé étape par étape
  - Configuration de tous les GameObjects
  - Instructions pour créer les prefabs
  - Section debug et troubleshooting

- **QUICKSTART.md** : Guide de démarrage rapide
  - Configuration minimale en 15 minutes
  - Checklist de vérification
  - Test avec un seul fruit
  - Résolution des problèmes courants

- **MULTIPLAYER_PLAN.md** : Planification Phase 2
  - Architecture réseau détaillée
  - Choix de technologies (Netcode, Mirror, Photon)
  - Design du système de lobby
  - Structure des scripts réseau
  - Flow du matchmaking
  - Checklist d'implémentation

- **CHANGELOG.md** : Ce fichier
  - Historique des changements
  - Versions et fonctionnalités

### 🎮 Features

#### Mechanics Implemented
- [x] Physique 2D réaliste avec gravité
- [x] Spawn contrôlé des fruits
- [x] Mouvement horizontal avec limites
- [x] Drop des fruits avec la touche espace
- [x] Fusion de deux fruits identiques
- [x] Progression à travers 9 types de fruits
- [x] Détection de game over (fruits au-dessus de la ligne)
- [x] Système de score progressif
- [x] High score sauvegardé

#### Input System
- [x] Support clavier (A/D ou Flèches)
- [x] Support souris/clic (optionnel)
- [x] Unity Input System (nouvelle version)

#### Technical Features
- [x] Singleton pattern pour managers
- [x] Coroutines pour timings
- [x] Physics Material 2D customizable
- [x] Tag system pour détection
- [x] ScriptableObjects pour configuration

### 🎨 Visual & Audio

#### Graphics
- Cercles de couleur pour représenter les fruits
- 9 couleurs différentes par type
- Tailles progressives (0.3 à 1.2)
- Effet de fusion avec scale et fade

#### Audio
- Support pour musique de fond
- Support pour SFX (drop, merge, game over)
- Système de volume ajustable
- Sauvegarde des préférences

### 🔧 Project Structure

```
Assets/
├── Editor/
│   └── FruitPrefabCreator.cs
├── Objects/
│   ├── Fruit Container/
│   ├── Fruit Dropper/
│   │   └── Scripts/
│   │       └── FruitDropper.cs
│   └── Fruits/
│       ├── Physic Materials 2d/
│       ├── Prefabs/
│       └── Scripts/
│           └── Fruit.cs
├── Scenes/
│   └── one-player-scene.unity
├── Scripts/
│   ├── AudioManager.cs
│   ├── FruitConfig.cs
│   ├── GameManager.cs
│   ├── MergeEffect.cs
│   ├── TopBoundary.cs
│   └── UIManager.cs
└── Settings/
```

### 📝 Configuration Required

Pour que le jeu fonctionne, il faut :
1. Créer les prefabs de fruits (ou utiliser FruitPrefabCreator)
2. Configurer la scène avec les GameObjects requis
3. Assigner les références dans les Inspectors
4. Ajouter le tag "TopBoundary"
5. Importer TextMeshPro

Voir README.md pour les détails complets.

### 🐛 Known Issues

- Aucun à ce stade (première implémentation)
- Les fruits utilisent des cercles simples (sprites à ajouter)
- Pas d'audio clips (à ajouter manuellement)
- Effets visuels basiques (particules à améliorer)

### 🔜 Next Steps (Phase 2 - Multiplayer)

1. Choisir la solution de networking
2. Implémenter le système de lobby
3. Créer le mode versus
4. Synchronisation réseau des fruits
5. UI multijoueur
6. Tests et optimisations

---

## [Unreleased]

### Planned Features
- [ ] Menu principal
- [ ] Sprites de fruits personnalisés
- [ ] Effets de particules élaborés
- [ ] Sons et musique
- [ ] Animations de transition
- [ ] Pause menu
- [ ] Settings menu (volume, contrôles)
- [ ] Leaderboard local
- [ ] Achievements

### Multiplayer (Phase 2)
- [ ] Network Manager
- [ ] Lobby System
- [ ] Room creation/joining
- [ ] Player synchronization
- [ ] Split-screen versus mode
- [ ] Win/loss conditions
- [ ] Matchmaking
- [ ] Chat system (optionnel)

---

## Version History

- **v0.1.0** (2025-09-29) : Initial implementation - Single player complete
