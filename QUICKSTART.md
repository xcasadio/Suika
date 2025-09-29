# 🚀 Quick Start Guide - Suika Game

Ce guide vous permet de démarrer rapidement avec le jeu Suika dans Unity.

## ⚡ Configuration Rapide (15 minutes)

### 1. Ouvrir le Projet
1. Ouvrez Unity Hub
2. Ajoutez ce projet (Suika)
3. Ouvrez avec Unity 2022.3+ ou version supérieure

### 2. Importer TextMeshPro
```
Window > TextMeshPro > Import TMP Essential Resources
```

### 3. Créer les Tags
```
Edit > Project Settings > Tags and Layers
Ajouter le tag: "TopBoundary"
```

### 4. Configuration Minimale de la Scène

#### Créez ces GameObjects dans la hiérarchie :

**GameManager** (Empty GameObject)
- Script: `GameManager.cs`
- Laissez les champs vides pour l'instant

**FruitDropper** (Empty GameObject)
- Position: (0, 4, 0)
- Script: `FruitDropper.cs`
- Component: `PlayerInput`
- Child GameObject: `SpawnPoint` à position (0, 0, 0)

**Container** (Empty GameObject)
- Position: (0, -3, 0)

**TopBoundary** (Empty GameObject)
- Position: (0, 3, 0)
- Component: `BoxCollider2D` (Is Trigger = true, Size: 5x0.1)
- Tag: `TopBoundary`
- Script: `TopBoundary.cs`

**Walls** - Créez 3 objets 2D:
- Left Wall: Position (-3, 0, 0), BoxCollider2D
- Right Wall: Position (3, 0, 0), BoxCollider2D
- Bottom Wall: Position (0, -5, 0), BoxCollider2D

**Canvas** (UI)
- ScoreText (TextMeshProUGUI): "Score: 0"
- GameOverPanel (Panel): Désactivé par défaut
  - GameOverText: "GAME OVER"
  - RestartButton
  - QuitButton

### 5. Créer UN Fruit Test (Cherry)

1. **Créez un Sprite Circle** :
   - Hierarchy > 2D Object > Sprites > Circle
   - Nom: `Cherry`
   - Scale: (0.3, 0.3, 1)
   - Couleur: Rouge

2. **Ajoutez les Components** :
   - Rigidbody2D (Dynamic, Gravity Scale: 1)
   - CircleCollider2D
   - Script `Fruit.cs` (Type: Cherry)

3. **Créez le Prefab** :
   - Glissez dans `Assets/Objects/Fruits/Prefabs/`
   - Supprimez de la scène

### 6. Test Rapide

1. **GameManager** :
   - Fruit Prefabs: Array size = 1
   - Element 0: Glissez votre prefab Cherry
   - Container: Glissez l'objet Container
   - Top Boundary: Glissez l'objet TopBoundary
   - Score Text: Glissez le ScoreText

2. **FruitDropper** :
   - Spawnable Fruit Prefabs: Array size = 1
   - Element 0: Glissez le prefab Cherry
   - Spawn Point: Glissez le SpawnPoint (child)

3. **Vérifiez Input Actions** :
   - Le fichier `InputSystem_Actions.inputactions` doit avoir:
     - Action "Move" (Vector2)
     - Action "Drop" (Button)

4. **Lancez le jeu** :
   - Utilisez A/D ou Flèches pour bouger
   - Espace pour lâcher le fruit

## ✅ Checklist de Vérification

- [ ] TextMeshPro importé
- [ ] Tag "TopBoundary" créé
- [ ] GameManager avec script assigné
- [ ] FruitDropper avec PlayerInput
- [ ] SpawnPoint créé comme enfant du FruitDropper
- [ ] TopBoundary avec collider (is trigger)
- [ ] 3 murs (gauche, droite, bas)
- [ ] UI Canvas avec ScoreText
- [ ] 1 prefab de fruit créé
- [ ] Références assignées dans l'Inspector
- [ ] Input Actions configurées

## 🎮 Test du Jeu

Après avoir suivi ces étapes :
1. Appuyez sur Play
2. Le fruit devrait apparaître au spawn point
3. Déplacez avec A/D
4. Lâchez avec Espace
5. Le fruit devrait tomber avec la physique
6. Le score devrait s'afficher

## 🐛 Problèmes Courants

### "No fruit prefabs assigned"
➜ Assignez au moins un prefab dans GameManager > Fruit Prefabs

### "Move" action not found
➜ Vérifiez que InputSystem_Actions.inputactions contient l'action "Move"

### Le fruit ne tombe pas
➜ Vérifiez que le Rigidbody2D est en mode Dynamic, pas Kinematic

### Erreur avec TextMeshPro
➜ Window > TextMeshPro > Import TMP Essential Resources

### Le fruit traverse les murs
➜ Assurez-vous que les murs ont des BoxCollider2D

## 📈 Prochaines Étapes

Une fois que le test fonctionne :

1. **Créez tous les fruits** :
   - Suivez la même méthode pour créer les 9 types de fruits
   - Variez les tailles et couleurs

2. **Assignez tous les prefabs** :
   - GameManager > Fruit Prefabs : Tous les 9 fruits (dans l'ordre)
   - FruitDropper > Spawnable Fruit Prefabs : Les 5 premiers

3. **Ajoutez des Managers optionnels** :
   - UIManager pour meilleure gestion UI
   - AudioManager pour les sons

4. **Testez la fusion** :
   - Lâchez 2 fruits identiques
   - Ils devraient fusionner en un fruit supérieur

5. **Testez le game over** :
   - Empilez des fruits jusqu'à la ligne rouge
   - Le jeu devrait se terminer après 2 secondes

## 📚 Documentation Complète

Pour plus de détails, consultez `README.md` dans le dossier racine.

## 💡 Astuce

Sauvegardez fréquemment votre scène pendant la configuration !
```
Ctrl/Cmd + S
```
