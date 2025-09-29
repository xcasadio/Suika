# Plan Multijoueur - Suika Game

Ce document détaille la planification pour la phase 2 du projet : l'ajout du multijoueur en ligne.

## 🎯 Objectif

Créer un système de lobby permettant à deux joueurs de s'affronter en ligne dans une partie de Suika.

## 🛠️ Technologies Recommandées

### Option 1 : Unity Netcode for GameObjects (Recommandé)
- **Avantages** :
  - Solution officielle de Unity
  - Bien documentée
  - Support du relay Unity pour éviter le port forwarding
  - Intégration avec Unity Gaming Services (Lobby, Matchmaking)
- **Installation** : Package Manager > Unity Netcode for GameObjects

### Option 2 : Mirror Networking
- **Avantages** :
  - Open source et gratuit
  - Mature et stable
  - Grande communauté
- **Installation** : Asset Store ou GitHub

### Option 3 : Photon PUN 2
- **Avantages** :
  - Très facile à utiliser
  - Serveurs cloud gratuits (limite)
  - Excellent pour prototypes rapides

## 📋 Architecture Prévue

### 1. System de Lobby

#### A. Menu Principal
```
- Single Player (Scène actuelle)
- Multiplayer
  - Create Room
  - Join Room
  - Room List
```

#### B. Room System
- Nom de la room
- Password optionnel
- Capacité : 2 joueurs maximum
- Liste des joueurs connectés
- Bouton "Ready"
- Bouton "Start Game" (host uniquement)

### 2. Gameplay Multijoueur

#### Mode de Jeu : Split Screen Versus

```
┌─────────────────────────────┐
│  Joueur 1    │   Joueur 2   │
│              │              │
│   [Game 1]   │   [Game 2]   │
│              │              │
│  Score: 150  │  Score: 120  │
└─────────────────────────────┘
```

#### Règles
1. Chaque joueur joue sur son propre terrain
2. Les fruits de chaque joueur sont synchronisés
3. Premier à atteindre X points gagne
4. OU : Celui qui tient le plus longtemps sans game over

#### Mécaniques Additionnelles (Optionnel)
- **Attaques** : Envoyer des lignes de fruits chez l'adversaire
- **Combos** : Fusionner plusieurs fruits rapidement donne des bonus
- **Power-ups** : Items spéciaux qui apparaissent

### 3. Structure des Scripts

#### Scripts à Créer

**NetworkManager.cs**
```csharp
- Gère la connexion
- Initialise le réseau
- Gère les callbacks de connexion/déconnexion
```

**LobbyManager.cs**
```csharp
- Création de room
- Rejoindre une room
- Liste des rooms disponibles
- Gestion des joueurs dans le lobby
```

**NetworkFruit.cs**
```csharp
- Extension de Fruit.cs avec synchronisation réseau
- NetworkTransform pour la position
- NetworkVariable pour le type de fruit
- RPC pour la fusion
```

**NetworkGameManager.cs**
```csharp
- Extension de GameManager.cs
- Synchronise le score entre joueurs
- Gère la fin de partie multijoueur
- Détermine le gagnant
```

**PlayerController.cs**
```csharp
- Identifie le joueur local vs distant
- Active/désactive les contrôles selon l'ownership
- Affiche la vue appropriée (gauche/droite)
```

#### Scripts à Modifier

**Fruit.cs**
- Ajouter support pour la synchronisation réseau
- Les fusions doivent être validées par le serveur

**FruitDropper.cs**
- Ne répondre aux inputs que pour le joueur local
- Synchroniser le spawn avec le réseau

**GameManager.cs**
- Séparer la logique single/multiplayer
- Ajouter callbacks pour les événements réseau

## 🎨 UI à Créer

### Scènes
1. **MainMenu.unity** - Menu principal
2. **Lobby.unity** - Sélection et création de room
3. **GameMultiplayer.unity** - Jeu en mode versus

### Prefabs UI
1. **RoomListItem** - Item de la liste des rooms
2. **PlayerListItem** - Item de la liste des joueurs dans le lobby
3. **VictoryPanel** - Panneau de victoire/défaite
4. **ConnectionPanel** - Indicateur de connexion

## 📊 Données à Synchroniser

### NetworkVariables
```csharp
- PlayerScore (int)
- PlayerReady (bool)
- GameState (enum: Waiting, Playing, GameOver)
- CurrentFruitType (FruitType)
- TimeElapsed (float)
```

### RPCs (Remote Procedure Calls)
```csharp
- SpawnFruitRpc(position, fruitType)
- MergeFruitsRpc(fruit1Id, fruit2Id, position)
- GameOverRpc(playerId)
- SendAttackRpc(attackType) // Pour mode avec attaques
```

## 🔄 Flow du Jeu Multijoueur

### 1. Connexion
```
Joueur démarre le jeu
  ↓
Menu Principal
  ↓
Choix Multiplayer
  ↓
Connexion aux serveurs Unity
  ↓
Lobby
```

### 2. Matchmaking
```
Créer Room OU Rejoindre Room
  ↓
Attendre l'autre joueur
  ↓
Tous les joueurs "Ready"
  ↓
Host démarre la partie
  ↓
Transition vers GameMultiplayer
```

### 3. Gameplay
```
Spawn initial pour chaque joueur
  ↓
Loop:
  - Joueur 1 drop fruit
  - Synchronisation
  - Joueur 2 drop fruit
  - Synchronisation
  - Vérifier game over
  ↓
Un joueur perd OU atteint le score
  ↓
Afficher Victoire/Défaite
  ↓
Retour au Lobby
```

## 🐛 Points d'Attention

### Latence
- Prédiction côté client pour les mouvements
- Interpolation pour les fruits distants
- Buffer pour compenser le lag

### Synchronisation
- Les collisions de fruits doivent être déterministes
- Validation serveur pour éviter la triche
- Timestamps pour les événements

### Déconnexion
- Gérer la déconnexion d'un joueur
- Pause automatique ou victoire par forfait
- Système de reconnexion

## 📝 Checklist d'Implémentation

- [ ] Installer le package de networking choisi
- [ ] Créer le menu principal avec options multiplayer
- [ ] Implémenter le système de lobby
- [ ] Créer les NetworkVariables et RPCs
- [ ] Adapter les scripts existants pour le réseau
- [ ] Créer la scène de jeu multiplayer (split screen)
- [ ] Implémenter la synchronisation des fruits
- [ ] Tester avec 2 clients en local
- [ ] Tester sur réseau distant
- [ ] Ajouter UI de victoire/défaite
- [ ] Polish et optimisation
- [ ] Tests de stress et débug

## 📚 Ressources

### Documentation
- [Unity Netcode for GameObjects](https://docs-multiplayer.unity3d.com/)
- [Unity Lobby Service](https://docs.unity.com/lobby/)
- [Unity Relay Service](https://docs.unity.com/relay/)

### Tutoriels
- Unity Multiplayer Networking Tutorial (YouTube)
- Boss Room Sample (GitHub - Unity)

## 🎮 Étapes Suivantes

Une fois le jeu single-player validé et testé :
1. Choisir la solution de networking
2. Créer une branche Git pour le multijoueur
3. Commencer par un prototype simple (2 joueurs, même écran)
4. Implémenter le lobby
5. Ajouter la synchronisation réseau
6. Tests et polish
