# ✅ Setup Checklist - Suika Game

Utilisez cette checklist pour configurer votre jeu Suika étape par étape.

## 📋 Pre-Setup

- [ ] Unity 2022.3 ou supérieur installé
- [ ] Projet ouvert dans Unity
- [ ] Visual Studio Code / Visual Studio configuré

## 🔧 Configuration Unity

### Étape 1 : Packages & Resources

- [ ] TextMeshPro importé
  - `Window > TextMeshPro > Import TMP Essential Resources`
- [ ] Unity Input System installé (devrait être déjà présent)
- [ ] Universal RP configuré (optionnel mais recommandé)

### Étape 2 : Tags & Layers

- [ ] Tag créé : `TopBoundary`
  - `Edit > Project Settings > Tags and Layers > Tags > +`
- [ ] (Optionnel) Layer créé : `Fruits`
- [ ] (Optionnel) Layer créé : `Walls`

### Étape 3 : Input Actions

- [ ] Fichier `InputSystem_Actions.inputactions` vérifié
- [ ] Action **Move** existe
  - Type : Value
  - Control Type : Vector2
  - Bindings : Keyboard A/D, Arrow Left/Right
- [ ] Action **Drop** existe
  - Type : Button
  - Bindings : Keyboard Space, Mouse Left Click

### Étape 4 : Physics Material 2D

- [ ] Créer Physics Material 2D
  - `Assets > Create > 2D > Physics Material 2D`
  - Nom : `FruitPhysics`
  - Bounciness : 0.3
  - Friction : 0.4
- [ ] Material sauvegardé dans `Assets/Objects/Fruits/Physic Materials 2d/`

## 🎮 Création de la Scène

### Étape 5 : GameObjects Système

- [ ] **GameManager** (Empty GameObject)
  - Position : (0, 0, 0)
  - Script : `GameManager.cs`
  - ⚠️ Ne pas assigner les références maintenant

- [ ] **UIManager** (Empty GameObject)
  - Position : (0, 0, 0)
  - Script : `UIManager.cs`
  - ⚠️ Ne pas assigner les références maintenant

- [ ] **AudioManager** (Empty GameObject)
  - Position : (0, 0, 0)
  - Script : `AudioManager.cs`
  - (Optionnel) Audio Source x2 ajoutés automatiquement

### Étape 6 : Gameplay Objects

- [ ] **Container** (Empty GameObject)
  - Position : (0, -3, 0)
  - Pas de scripts

- [ ] **FruitDropper** (Empty GameObject)
  - Position : (0, 4, 0)
  - Components :
    - [ ] Script : `FruitDropper.cs`
    - [ ] Component : `Player Input`
      - Actions : `InputSystem_Actions`
      - Default Map : Coché
  - Child GameObject : **SpawnPoint**
    - [ ] Position locale : (0, 0, 0)

- [ ] **TopBoundary** (Empty GameObject)
  - Position : (0, 3, 0)
  - Components :
    - [ ] `BoxCollider2D`
      - Is Trigger : ✅ COCHÉ
      - Size : (5, 0.1)
    - [ ] Script : `TopBoundary.cs`
  - Tag : `TopBoundary`
  - (Optionnel) Ajouter un Line Renderer pour visualiser

### Étape 7 : Walls (Murs)

- [ ] **LeftWall** (Sprite Square ou Empty + BoxCollider2D)
  - Position : (-3, 0, 0)
  - Scale : (0.2, 10, 1)
  - Component : `BoxCollider2D`
  - (Optionnel) Sprite Renderer avec couleur

- [ ] **RightWall**
  - Position : (3, 0, 0)
  - Scale : (0.2, 10, 1)
  - Component : `BoxCollider2D`

- [ ] **BottomWall**
  - Position : (0, -5, 0)
  - Scale : (6, 0.2, 1)
  - Component : `BoxCollider2D`

## 🎨 UI Setup

### Étape 8 : Canvas & Score

- [ ] **Canvas** (UI > Canvas)
  - Canvas Scaler configuré (Scale With Screen Size)
  - Reference Resolution : 1920x1080

- [ ] **ScoreText** (Child du Canvas)
  - Type : TextMeshPro - Text (UI)
  - Position : Top-Left (ex: -800, 450, 0)
  - Text : "Score: 0"
  - Font Size : 48
  - Color : Blanc ou noir selon fond
  - Alignment : Left

- [ ] **HighScoreText** (Child du Canvas)
  - Position : Top-Right (ex: 800, 450, 0)
  - Text : "Best: 0"
  - Font Size : 36

### Étape 9 : Game Over Panel

- [ ] **GameOverPanel** (UI > Panel, Child du Canvas)
  - Anchors : Stretch Stretch
  - Color : Semi-transparent noir (0, 0, 0, 200)
  - ⚠️ **Désactiver par défaut** (décocher le GameObject)

- [ ] **GameOverText** (Child du GameOverPanel)
  - Type : TextMeshPro
  - Position : Centre, légèrement haut
  - Text : "GAME OVER"
  - Font Size : 72
  - Color : Blanc
  - Alignment : Center

- [ ] **FinalScoreText** (Child du GameOverPanel)
  - Position : Centre
  - Text : "Final Score: 0\nHigh Score: 0"
  - Font Size : 36
  - Alignment : Center

- [ ] **RestartButton** (UI > Button - TextMeshPro)
  - Position : Centre, légèrement bas
  - Text : "RESTART"
  - Dimensions : 200x60

- [ ] **QuitButton**
  - Position : Sous RestartButton
  - Text : "QUIT"
  - Dimensions : 200x60

## 🍎 Prefabs de Fruits

### Étape 10 : Création Automatique (Recommandé)

- [ ] Ouvrir l'outil : `Suika > Fruit Prefab Creator`
- [ ] Assigner Physics Material dans le champ
- [ ] Cliquer "Create All Fruit Prefabs"
- [ ] Vérifier que 9 prefabs sont créés dans `Assets/Objects/Fruits/Prefabs/`
- [ ] ✅ PASSEZ à l'Étape 12

### Étape 11 : Création Manuelle (Alternative)

Pour chaque fruit (Cherry, Strawberry, Raspberry, Orange, Apple, Apricot, Grapefruit, HoneydewMelon, WaterMelon) :

- [ ] Créer Sprite Circle
- [ ] Configurer :
  - Scale selon type (0.3 à 1.2)
  - Couleur selon type
- [ ] Ajouter Components :
  - [ ] Rigidbody2D
    - Body Type : Dynamic
    - Gravity Scale : 1
    - Mass : selon taille (0.5 à 1.5)
    - Collision Detection : Continuous
  - [ ] CircleCollider2D
    - Radius : 0.5
    - Material : FruitPhysics
  - [ ] Script Fruit.cs
    - Type : Sélectionner le bon FruitType
    - Merge Delay : 0.1
- [ ] Créer Prefab
- [ ] Supprimer de la scène

**Répéter pour les 9 fruits**

## 🔗 Assigner les Références

### Étape 12 : GameManager References

Ouvrir GameManager dans l'Inspector :

- [ ] **Fruit Prefabs** : Array Size = 9
  - [ ] Element 0 : Cherry prefab
  - [ ] Element 1 : Strawberry prefab
  - [ ] Element 2 : Raspberry prefab
  - [ ] Element 3 : Orange prefab
  - [ ] Element 4 : Apple prefab
  - [ ] Element 5 : Apricot prefab
  - [ ] Element 6 : Grapefruit prefab
  - [ ] Element 7 : HoneydewMelon prefab
  - [ ] Element 8 : WaterMelon prefab

- [ ] **Container** : Glisser l'objet Container
- [ ] **Top Boundary** : Glisser l'objet TopBoundary
- [ ] **Score Text** : Glisser le ScoreText (UI)
- [ ] **Game Over Panel** : Glisser le GameOverPanel

- [ ] **Spawn Delay** : 1 (défaut)
- [ ] **Game Over Delay** : 2 (défaut)

### Étape 13 : FruitDropper References

Ouvrir FruitDropper dans l'Inspector :

- [ ] **Move Speed** : 5
- [ ] **Left Boundary** : -2.5
- [ ] **Right Boundary** : 2.5

- [ ] **Spawnable Fruit Prefabs** : Array Size = 5
  - [ ] Element 0 : Cherry prefab
  - [ ] Element 1 : Strawberry prefab
  - [ ] Element 2 : Raspberry prefab
  - [ ] Element 3 : Orange prefab
  - [ ] Element 4 : Apple prefab

- [ ] **Spawn Point** : Glisser le SpawnPoint (child)
- [ ] **Spawn Delay** : 0.5

### Étape 14 : UIManager References

Ouvrir UIManager dans l'Inspector :

- [ ] **Score Text** : Glisser ScoreText
- [ ] **High Score Text** : Glisser HighScoreText
- [ ] **Game Over Panel** : Glisser GameOverPanel
- [ ] **Final Score Text** : Glisser FinalScoreText
- [ ] **Restart Button** : Glisser RestartButton
- [ ] **Quit Button** : Glisser QuitButton
- [ ] **Gameplay Panel** : (Optionnel)

### Étape 15 : AudioManager (Optionnel)

Si vous avez des audio clips :

- [ ] **Background Music** : Glisser le clip audio
- [ ] **Drop Sound** : Glisser le clip
- [ ] **Merge Sound** : Glisser le clip
- [ ] **Game Over Sound** : Glisser le clip
- [ ] **Music Volume** : 0.5
- [ ] **SFX Volume** : 0.7

### Étape 16 : UI Button Events

- [ ] **RestartButton** :
  - OnClick() : UIManager > OnRestartClicked

- [ ] **QuitButton** :
  - OnClick() : UIManager > OnQuitClicked

## ✅ Tests & Validation

### Étape 17 : Tests Fonctionnels

- [ ] **Test 1 : Lancer le jeu**
  - Le jeu démarre sans erreurs de console
  - Un fruit apparaît au spawn point

- [ ] **Test 2 : Mouvement**
  - Touche A : Le dropper se déplace à gauche
  - Touche D : Le dropper se déplace à droite
  - Le dropper s'arrête aux limites (-2.5 et 2.5)

- [ ] **Test 3 : Drop**
  - Touche Espace : Le fruit tombe
  - Physique activée (le fruit tombe avec gravité)
  - Nouveau fruit apparaît après le délai

- [ ] **Test 4 : Collisions**
  - Le fruit rebondit légèrement sur les murs
  - Le fruit s'arrête sur le sol
  - Le fruit ne traverse pas les colliders

- [ ] **Test 5 : Fusion**
  - Drop 2 Cherry au même endroit
  - Ils fusionnent en Strawberry
  - Score augmente (+1)
  - Son de fusion (si audio configuré)

- [ ] **Test 6 : Score**
  - Le score s'affiche en haut
  - Le score augmente à chaque fusion
  - Valeurs : Cherry=1, Strawberry=3, etc.

- [ ] **Test 7 : Game Over**
  - Empiler des fruits jusqu'à la ligne rouge
  - Attendre 2 secondes
  - Le panneau Game Over s'affiche
  - Le score final est correct

- [ ] **Test 8 : Restart**
  - Cliquer sur Restart
  - La scène se recharge
  - Le jeu recommence à zéro

- [ ] **Test 9 : High Score**
  - Jouer une partie et obtenir un score
  - Game Over
  - Restart
  - Le high score est sauvegardé

### Étape 18 : Debug Console

Vérifier qu'il n'y a pas d'erreurs :

- [ ] Pas de NullReferenceException
- [ ] Pas de "Prefab not assigned"
- [ ] Pas de "Action not found"
- [ ] Logs normaux apparaissent (optionnel)

## 🎉 Finalisation

### Étape 19 : Polish (Optionnel)

- [ ] Ajouter un fond (Sprite ou couleur de Camera)
- [ ] Améliorer les couleurs des fruits
- [ ] Ajouter des sprites personnalisés
- [ ] Configurer l'éclairage 2D
- [ ] Ajouter des particules pour la fusion
- [ ] Ajouter des sons et musique

### Étape 20 : Sauvegarde & Build

- [ ] Sauvegarder la scène : `Ctrl/Cmd + S`
- [ ] Commit Git des changements
- [ ] (Optionnel) Build pour tester en standalone
  - `File > Build Settings`
  - Ajouter la scène
  - Sélectionner la plateforme
  - Build

## 📊 Configuration Résumée

**Version Unity** : 2022.3+  
**Packages** : Input System, TextMeshPro, URP (optionnel)  
**Scripts** : 9 au total  
**Prefabs** : 9 fruits  
**Scène** : 1 (one-player-scene)  
**Temps estimé** : 30-45 minutes

## ❓ Support

En cas de problème, consultez :
1. **QUICKSTART.md** - Guide rapide
2. **README.md** - Documentation complète
3. **TECHNICAL_SUMMARY.md** - Détails techniques
4. Console Unity pour les erreurs

---

**✨ Bon développement ! Profitez de votre jeu Suika !**
