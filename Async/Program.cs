// Implementation de l’espace de nom pour le projet Async
using System;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

// Declaration du namespace pour organiser le projet et eviter les conflits de noms
namespace Async
{
    class Program
    {
        // Méthode principale asynchrone
        static async Task Main(string[] args)
        {
            // Définir l'encodage de la console en UTF8 pour afficher correctement les caractères accentués
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            bool continuer = true;

            while (continuer)
            {
                try { Console.Clear(); } catch (IOException) { }
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("=========================================================================");
                Console.WriteLine("          ATELIER PRATIQUE : PROGRAMMATION ASYNCHRONE EN C#              ");
                Console.WriteLine("=========================================================================");
                Console.ResetColor();
                Console.WriteLine("\nChoisissez une option pour exécuter et tester les exercices du TP :");
                Console.WriteLine("1. [Original] Téléchargement asynchrone de fichier");
                Console.WriteLine("2. [Question 2] Démo : Thread.Sleep (Bloquant) vs Task.Delay (Non-bloquant)");
                Console.WriteLine("3. [Question 3] Démo : Attentes Séquentielles vs Attentes en Parallèle (Task.WhenAll)");
                Console.WriteLine("4. [Question 4] Démo : .Result (Bloquant) vs await (Non-bloquant)");
                Console.WriteLine("5. Quitter");
                Console.Write("\nVotre choix (1-5) : ");

                string choix = Console.ReadLine() ?? "";
                Console.WriteLine();

                switch (choix)
                {
                    case "1":
                        await DemoTelechargementOriginal();
                        break;
                    case "2":
                        await DemoThreadSleepVsTaskDelay();
                        break;
                    case "3":
                        await DemoSequentielVsParalleler();
                        break;
                    case "4":
                        await DemoResultVsAwait();
                        break;
                    case "5":
                        continuer = false;
                        Console.WriteLine("Fin du programme. Bonne étude !");
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Option invalide ! Veuillez saisir un chiffre entre 1 et 5.");
                        Console.ResetColor();
                        break;
                }

                if (continuer)
                {
                    Console.WriteLine("\nAppuyez sur Entrée pour revenir au menu principal...");
                    Console.ReadLine();
                }
            }
        }

        // --- OPTION 1 : TÉLÉCHARGEMENT ORIGINAL ---
        static async Task DemoTelechargementOriginal()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("--- DÉBUT DU TÉLÉCHARGEMENT ORIGINAL ---");
            Console.ResetColor();

            Console.WriteLine("1. Début du téléchargement...");
            await DownloadFileAsync();
            Console.WriteLine("4. Téléchargement terminé !");
        }

        // Méthode asynchrone pour télécharger un fichier et le sauvegarder
        static async Task DownloadFileAsync()
        {
            Console.WriteLine("2. Connexion au serveur...");

            // Création d’un objet HttpClient pour envoyer une requête HTTP
            using HttpClient client = new HttpClient();

            // Déclaration de l’URL du fichier à télécharger
            string url = "https://fr.getsamplefiles.com/exemples-de-fichiers-de-documents/txt";

            // Création du dossier de destination (si n’existe pas)
            Directory.CreateDirectory(@"C:\Users\HP\Desktop\STUDY\2026\Semestre2\Test C#");

            // Variable qui contient le chemin où le fichier sera sauvegardé
            string cheminFichier = @"C:\Users\HP\Desktop\STUDY\2026\Semestre2\Test C#\fichier_telecharge.txt";

            try
            {
                // Télécharger le fichier sous forme de tableau de bytes
                byte[] fichierBytes = await client.GetByteArrayAsync(url);

                // Sauvegarder le fichier téléchargé dans le chemin indiqué
                await File.WriteAllBytesAsync(cheminFichier, fichierBytes);

                // Message de succès
                Console.WriteLine("3. Fichier téléchargé et sauvegardé avec succès !");
                Console.WriteLine("   Chemin : " + cheminFichier);
            }
            catch (Exception ex)
            {
                // Gestion des erreurs (problème internet, URL, etc.)
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Erreur lors du téléchargement : " + ex.Message);
                Console.ResetColor();
            }
        }

        // --- OPTION 2 : THREAD.SLEEP VS TASK.DELAY ---
        static async Task DemoThreadSleepVsTaskDelay()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("--- DEMO QUESTION 2 : BLOQUANT (Thread.Sleep) VS NON-BLOQUANT (Task.Delay) ---");
            Console.ResetColor();

            Console.WriteLine("Cette démo illustre pourquoi Thread.Sleep est fortement déconseillé dans le code asynchrone.");
            Console.WriteLine("Nous allons exécuter deux scénarios avec une tâche en arrière-plan qui tourne en parallèle.");
            Console.WriteLine("Regardez bien si la tâche d'arrière-plan est bloquée ou si elle continue à s'afficher !\n");

            // --- CAS A : Thread.Sleep (Bloquant) ---
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("[CAS A] Utilisation de Thread.Sleep(3000) (Synchrone & Bloquant) :");
            Console.ResetColor();

            Stopwatch sw = Stopwatch.StartNew();

            // On lance une tâche en tâche de fond (arrière-plan)
            Task tacheFond = Task.Run(async () =>
            {
                for (int i = 1; i <= 3; i++)
                {
                    await Task.Delay(500);
                    Console.WriteLine($"   [Tâche Fond] Message {i}/3 - Je devrais m'afficher toutes les 500ms");
                }
            });

            Console.WriteLine("   [Principal] Début du blocage avec Thread.Sleep(3000)...");
            Thread.Sleep(3000); // Bloque le thread principal de la console !
            Console.WriteLine("   [Principal] Fin du blocage.");

            // On attend que la tâche de fond se termine
            await tacheFond;
            sw.Stop();
            Console.WriteLine($"   => Temps total écoulé (Cas A) : {sw.Elapsed.TotalMilliseconds:F0} ms");
            Console.WriteLine("   => REMARQUE : La tâche de fond a été bloquée pendant le sommeil et s'est exécutée après !\n");

            // --- CAS B : Task.Delay (Non-bloquant) ---
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("[CAS B] Utilisation de await Task.Delay(3000) (Asynchrone & Non-bloquant) :");
            Console.ResetColor();

            sw.Restart();

            // On relance la tâche en tâche de fond (arrière-plan)
            tacheFond = Task.Run(async () =>
            {
                for (int i = 1; i <= 3; i++)
                {
                    await Task.Delay(500);
                    Console.WriteLine($"   [Tâche Fond] Message {i}/3 - Je m'affiche en parallèle pendant l'attente !");
                }
            });

            Console.WriteLine("   [Principal] Début de l'attente asynchrone avec await Task.Delay(3000)...");
            await Task.Delay(3000); // Libère le thread principal de la console pour faire d'autres tâches !
            Console.WriteLine("   [Principal] Fin de l'attente asynchrone.");

            // On attend que la tâche de fond se termine
            await tacheFond;
            sw.Stop();
            Console.WriteLine($"   => Temps total écoulé (Cas B) : {sw.Elapsed.TotalMilliseconds:F0} ms");
            Console.WriteLine("   => REMARQUE : La tâche de fond s'est exécutée en même temps sans être bloquée !");
        }

        // --- OPTION 3 : ATTENTES SEQUENTIELLES VS PARALLELES ---
        static async Task DemoSequentielVsParalleler()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("--- DEMO QUESTION 3 : ATTENTES SÉQUENTIELLES VS EN PARALLÈLE ---");
            Console.ResetColor();

            // --- CAS 1 : Séquentiel ---
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n[CAS 1] Exécution séquentielle (l'une après l'autre) :");
            Console.ResetColor();
            Console.WriteLine("  await Task.Delay(3000);");
            Console.WriteLine("  await Task.Delay(2000);");

            Stopwatch sw = Stopwatch.StartNew();

            Console.WriteLine("\n  [Démarrage] Première attente (3s)...");
            await Task.Delay(3000);
            Console.WriteLine("  [Info] Première attente de 3 secondes terminée.");
            
            Console.WriteLine("  [Démarrage] Deuxième attente (2s)...");
            await Task.Delay(2000);
            Console.WriteLine("  [Info] Deuxième attente de 2 secondes terminée.");

            sw.Stop();
            double tempsSequentiel = sw.Elapsed.TotalSeconds;
            Console.WriteLine($"  => Temps total séquentiel : {tempsSequentiel:F2} secondes (Devrait être d'environ 5s)");

            // --- CAS 2 : Parallèle ---
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n[CAS 2] Exécution en parallèle (concurrent) avec Task.WhenAll :");
            Console.ResetColor();
            Console.WriteLine("  Task attente3s = Task.Delay(3000);");
            Console.WriteLine("  Task attente2s = Task.Delay(2000);");
            Console.WriteLine("  await Task.WhenAll(attente3s, attente2s);");

            sw.Restart();

            Console.WriteLine("\n  [Démarrage] Lancement des deux attentes en même temps...");
            Task attente3s = Task.Delay(3000);
            Task attente2s = Task.Delay(2000);
            
            Console.WriteLine("  [En cours] Attente de la fin de TOUTES les tâches...");
            await Task.WhenAll(attente3s, attente2s);
            Console.WriteLine("  [Info] Les deux attentes en parallèle sont terminées !");

            sw.Stop();
            double tempsParallele = sw.Elapsed.TotalSeconds;
            Console.WriteLine($"  => Temps total parallèle : {tempsParallele:F2} secondes (Devrait être d'environ 3s - le maximum des deux)");

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"\n📈 GAIN DE TEMPS : En exécutant en parallèle, vous avez gagné environ {(tempsSequentiel - tempsParallele):F2} secondes !");
            Console.ResetColor();
        }

        // --- OPTION 4 : DEMO .RESULT VS AWAIT (EXCEPTION ET BLOCAGE) ---
        static async Task DemoResultVsAwait()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("--- DEMO OPTION 4 : UTILISATION DE .Result (BLOCAGE SYNCHRONE & EXCEPTION) ---");
            Console.ResetColor();

            Console.WriteLine("L'utilisation de la propriété `.Result` sur une Task bloque le thread de manière synchrone");
            Console.WriteLine("(Sync-over-Async) et encapsule les exceptions dans une `AggregateException`.\n");

            string urlInvalide = "https://url-qui-n-existe-pas-du-tout.com";
            using HttpClient client = new HttpClient();

            // --- CAS A : Avec await (Comportement correct) ---
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("[CAS A] Appel asynchrone avec 'await' (Non-bloquant) :");
            Console.ResetColor();

            try
            {
                Console.WriteLine("  Lancement de la requête avec 'await'...");
                HttpResponseMessage response = await client.GetAsync(urlInvalide);
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"  Exception attrapée : {ex.GetType().Name}");
                Console.WriteLine($"  Message : {ex.Message}");
                Console.ResetColor();
            }

            Console.WriteLine();

            // --- CAS B : Avec .Result (Comportement bloquant & AggregateException) ---
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("[CAS B] Appel synchrone bloquant avec '.Result' :");
            Console.ResetColor();

            try
            {
                Console.WriteLine("  Lancement de la tâche...");
                Task<HttpResponseMessage> task = client.GetAsync(urlInvalide);

                Console.WriteLine("  Accès à 'task.Result' (Bloque le thread principal de manière synchrone)...");
                HttpResponseMessage response = task.Result; // Bloquant !
            }
            catch (AggregateException aggEx)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"  Exception attrapée : {aggEx.GetType().Name} (Exception enveloppée !)");
                Console.WriteLine($"  Message principal : {aggEx.Message}");
                Console.WriteLine("  Exceptions internes détectées :");
                foreach (var inner in aggEx.InnerExceptions)
                {
                    Console.WriteLine($"    - {inner.GetType().Name} : {inner.Message}");
                }
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"  Autre exception : {ex.Message}");
                Console.ResetColor();
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\nCONCLUSION :");
            Console.WriteLine("- L'utilisation de '.Result' force le thread à attendre de manière synchrone.");
            Console.WriteLine("- Les exceptions ne sont pas levées directement, mais encapsulées dans une 'AggregateException',");
            Console.WriteLine("  ce qui rend le débogage et le traitement des erreurs beaucoup plus complexes.");
            Console.WriteLine("- DANGER : Dans une application UI (WPF/WinForms) ou ASP.NET classique, '.Result' peut");
            Console.WriteLine("  provoquer un DEADLOCK (blocage infini de l'application) !");
            Console.ResetColor();
        }
    }
}