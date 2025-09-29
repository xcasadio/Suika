# Suika Game - Unity Implementation

Un clone du jeu populaire Suika (Watermelon Game) développé avec Unity.

## 📋 État du Projet

### ✅ Scripts Implémentés

Les scripts suivants ont été créés et sont fonctionnels :

1. **GameManager.cs** - Gère le score, le game over et l'instanciation des fruits
2. **Fruit.cs** - Gère la physique des fruits, les collisions et la fusion
3. **FruitDropper.cs** - Gère le spawning et le drop des fruits avec les inputs
4. **TopBoundary.cs** - Détecte quand les fruits touchent la limite supérieure
5. **FruitConfig.cs** - ScriptableObject pour configurer les données des fruits

## 🎮 Mécaniques du Jeu

- **Drop des fruits** : Les fruits tombent depuis le haut et suivent la physique 2D
- **Fusion** : Deux fruits identiques qui se touchent fusionnent en un fruit plus gros
- **Score** : Chaque fusion augmente le score
- **Game Over** : Le jeu se termine quand un fruit reste 2 secondes au-dessus de la ligne rouge
- **Types de fruits** (du plus petit au plus grand) :
  1. Cherry (Cerise)
  2. Strawberry (Fraise)
  3. Raspberry (Framboise)
  4. Orange
  5. Apple (Pomme)
  6. Apricot (Abricot)
  7. Grapefruit (Pamplemousse)
  8. Honeydew Melon (Melon)
  9. Watermelon (Pastèque) - fruit final

## 🛠️ Setup dans Unity

### Étape 1 : Créer les Tags

1. Allez dans **Edit > Project Settings > Tags and Layers**
2. Ajoutez le tag : `TopBoundary`

### Étape 2 : Installer TextMeshPro

1. **Window > TextMeshPro > Import TMP Essential Resources**
2. Cliquez sur **Import** pour installer les ressources nécessaires

### Étape 3 : Configuration de la Scène

#### A. Container (Conteneur des fruits)
1. Créez un GameObject vide nommé `Container`
2. Position : (0, -3, 0)

#### B. Walls (Murs)
Créez 3 murs avec des **BoxCollider2D** :
- **Left Wall** : Position (-3, 0, 0), Scale (0.2, 10, 1)
- **Right Wall** : Position (3, 0, 0), Scale (0.2, 10, 1)
- **Bottom Wall** : Position (0, -5, 0), Scale (6, 0.2, 1)

#### C. Top Boundary (Ligne de game over)
1. Créez un GameObject nommé `TopBoundary`
2. Position : (0, 3, 0)
3. Ajoutez un **BoxCollider2D**
   - Size : (5, 0.1)
   - **Cochez "Is Trigger"**
4. Tag : `TopBoundary`
5. Ajoutez le script **TopBoundary.cs**

#### D. Game Manager
1. Créez un GameObject vide nommé `GameManager`
2. Ajoutez le script **GameManager.cs**
3. Configuration dans l'Inspector :
   - **Fruit Prefabs** : Array de 9 prefabs (à créer - voir Étape 4)
   - **Container** : Glissez le GameObject Container
   - **Top Boundary** : Glissez le GameObject TopBoundary

#### E. Fruit Dropper
1. Créez un GameObject nommé `FruitDropper`
2. Position : (0, 4, 0)
3. Ajoutez un **PlayerInput** component
4. Ajoutez le script **FruitDropper.cs**
5. Configuration :
   - **Move Speed** : 5
   - **Left Boundary** : -2.5
   - **Right Boundary** : 2.5
   - **Spawnable Fruit Prefabs** : Les 5 premiers fruits
   - **Spawn Delay** : 0.5
6. Créez un Child GameObject nommé `SpawnPoint`
   - Position locale : (0, 0, 0)
   - Glissez-le dans **Spawn Point** du FruitDropper

#### F. UI
1. Créez un **Canvas** (UI > Canvas)
2. Ajoutez un **TextMeshPro - Text** nommé `ScoreText`
   - Position : Top-left de l'écran
   - Font Size : 48
   - Text : "Score: 0"
3. Créez un **Panel** nommé `GameOverPanel`
   - Désactivez-le par défaut
   - Ajoutez un **TextMeshPro - Text** : "GAME OVER"
   - Ajoutez des boutons : "Restart" et "Quit"

### Étape 4 : Créer les Prefabs de Fruits

Pour chaque fruit (Cherry, Strawberry, etc.) :

1. **Créer le GameObject**
   - Clic droit dans la hiérarchie > 2D Object > Sprites > Circle
   - Nommez-le selon le fruit (ex: "Cherry")

2. **Configurer le Sprite**
   - Sélectionnez le SpriteRenderer
   - Changez la couleur pour correspondre au fruit
   - Tailles suggérées (scale) :
     - Cherry: 0.3
     - Strawberry: 0.4
     - Raspberry: 0.5
     - Orange: 0.6
     - Apple: 0.7
     - Apricot: 0.8
     - Grapefruit: 0.9
     - Honeydew Melon: 1.0
     - Watermelon: 1.2

3. **Ajouter les Components**
   - **Rigidbody2D**
     - Body Type : Dynamic
     - Gravity Scale : 1
     - Mass : Varie selon la taille (0.5 à 2.0)
   - **CircleCollider2D**
     - Radius : Ajusté selon la taille
   - **Script Fruit.cs**
     - Type : Sélectionnez le bon FruitType
     - Merge Delay : 0.1

4. **Créer le Prefab**
   - Glissez le GameObject dans `Assets/Objects/Fruits/Prefabs/`
   - Supprimez le GameObject de la scène

5. **Répétez pour les 9 types de fruits**

### Étape 5 : Configuration du Physics Material 2D

1. **Assets > Create > Physics Material 2D**
2. Nommez-le `FruitPhysics`
3. Paramètres :
   - Bounciness : 0.3
   - Friction : 0.4
4. Glissez ce material sur le CircleCollider2D de chaque prefab

### Étape 6 : Configurer les Input Actions

1. Ouvrez `InputSystem_Actions.inputactions`
2. Vérifiez que les actions suivantes existent :
   - **Move** : Keyboard (A/D ou Flèches)
   - **Drop** : Keyboard (Space ou Click)

### Étape 7 : Lier les References

Retournez au **GameManager** et :
1. Glissez les 9 prefabs dans **Fruit Prefabs** (dans l'ordre)
2. Glissez le **ScoreText** dans le champ Score Text
3. Glissez le **GameOverPanel** dans le champ Game Over Panel

Retournez au **FruitDropper** et :
1. Glissez les 5 premiers prefabs dans **Spawnable Fruit Prefabs**

## 🎨 Amélioration Visuelle (Optionnel)

Pour un meilleur rendu visuel :

1. **Sprites personnalisés** : Remplacez les cercles par de vrais sprites de fruits
2. **Effets de particules** : Ajoutez des particules lors de la fusion
3. **Sons** : Ajoutez des sons pour le drop et la fusion
4. **Animation** : Animez la fusion des fruits

## 🎮 Contrôles

- **A/D ou Flèches Gauche/Droite** : Déplacer le dropper
- **Espace ou Clic Souris** : Lâcher le fruit

## 📝 Prochaines Étapes

Pour la phase multijoueur :
1. Intégration de Netcode for GameObjects ou Mirror
2. Création d'un système de lobby
3. Synchronisation des fruits entre joueurs
4. Mode versus avec système de score comparatif

## 🐛 Debug

Si vous rencontrez des problèmes :

1. **Les fruits ne tombent pas** : Vérifiez que Rigidbody2D est en mode Dynamic
2. **Pas de fusion** : Vérifiez que les deux fruits ont le même FruitType
3. **Game Over ne fonctionne pas** : Vérifiez le tag "TopBoundary" et le trigger
4. **Erreurs de référence nulle** : Vérifiez que toutes les références sont assignées dans l'Inspector

## 📄 License

Ce projet est à des fins éducatives.
