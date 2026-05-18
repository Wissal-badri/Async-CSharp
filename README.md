# 📑 Atelier Pratique : Programmation Asynchrone en C# .NET

Ce dépôt contient le projet d'**Atelier Pratique C# sur la Programmation Asynchrone** (.NET), réalisé dans le cadre de vos études de Semestre 2.

## 🚀 Fonctionnalités du Projet

L'application console a été transformée en une **démo interactive complète** avec les options suivantes :
1. **[Original]** Téléchargement asynchrone de fichier sur disque.
2. **[Question 2]** Démo comparative de **`Thread.Sleep` (Synchrone bloquant)** vs **`Task.Delay` (Asynchrone non-bloquant)**. Elle montre comment un thread d'arrière-plan continue sa tâche ou se fait geler en fonction de la méthode choisie.
3. **[Question 3]** Démo comparative de temps mesuré entre les **attentes séquentielles** (~5 secondes) et les **attentes parallèles** avec **`Task.WhenAll`** (~3 secondes).
4. **[Question 4]** Démo comparative de comportement en cas d'exception entre **`await`** (remontée propre de l'exception) et **`.Result`** (synchrone bloquant, enveloppant l'erreur dans une `AggregateException`).

---

## 📖 Rapport de Cours et Exercices
Toutes les réponses détaillées aux questions de votre cours (explications des threads, deadlocks, blocages de l'interface, etc.) sont disponibles dans le rapport complet :
👉 **[rapport_tp_async.md](rapport_tp_async.md)**

---

## 🛠️ Comment Exécuter l'Application ?

### Prérequis
* [.NET SDK 8.0+](https://dotnet.microsoft.com/download) installé sur votre machine.

### Lancer le Projet
1. Ouvrez votre terminal à la racine de ce dossier.
2. Exécutez la commande suivante :
   ```powershell
   dotnet run --project Async
   ```
3. L'interface interactive s'affichera directement dans la console !

---
*Fait par Wissal Badri.* 🎓
