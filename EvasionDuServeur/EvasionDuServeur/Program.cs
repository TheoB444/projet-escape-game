// 1. demande le nom du joueur
Console.WriteLine("=== EVASION DU SERVEUR ===");
Console.Write("Entrez votre nom : ");
string nomJoueur = Console.ReadLine();

int dernierScore = 0;
bool quitter = false;

List<Question> listeQuestions = new List<Question>();

Question q1 = new Question();
q1.Enonce = "Qui a réalisé le film Inception sorti en 2010 ?";
q1.Choix = "1. Steven Spielberg   |   2. Christopher Nolan   |   3. Quentin Tarantino";
q1.BonneReponse = "2";
listeQuestions.Add(q1);

// 2. boucle pour le menu principal
while (quitter == false)
{
    Console.WriteLine("\n--- MENU PRINCIPAL ---");
    Console.WriteLine("Joueur : " + nomJoueur);
    Console.WriteLine("1. Jouer la Salle 1 (Culture Générale)");
    Console.WriteLine("2. Voir mon dernier score");
    Console.WriteLine("3. Quitter");
    Console.Write("Votre choix : ");
    string choix = Console.ReadLine();

    if (choix == "1")
    {
        int score = 0;
        int bonnesReponses = 0;

        // tableaux pour les 10 questions de la Salle (1 pour l'instant)
        string[] questionsSalle = {
            "Qui a réalisé le film Inception sorti en 2010 ?",
            "Quel est le nom du célèbre plombier moustachu de Nintendo ?",
            "Quel écrivain français a écrit Les Misérables ?",
            "Combien de cordes possède une guitare classique standard ?",
            "Quelle est la capitale de l'Australie ?",
            "Dans quel jeu vidéo incarne-t-on le personnage de Link ?",
            "Quel groupe britannique a chanté Bohemian Rhapsody ?",
            "Combien d'Oscars le film Titanic (1997) a-t-il remportés ?",
            "Quelle est la figure de style dans 'Cette obscure clarté' ?",
            "Quel studio d'animation a créé Le Voyage de Chihiro ?"
        };

        string[] choixSalle = {
            "1. Steven Spielberg   |   2. Christopher Nolan   |   3. Quentin Tarantino",
            "1. Mario   |   2. Sonic   |   3. Link",
            "1. Émile Zola   |   2. Molière   |   3. Victor Hugo",
            "1. 4 cordes   |   2. 6 cordes   |   3. 8 cordes",
            "1. Canberra   |   2. Sydney   |   3. Melbourne",
            "1. Final Fantasy   |   2. The Legend of Zelda   |   3. Pokémon",
            "1. The Beatles   |   2. Coldplay   |   3. Queen",
            "1. 11   |   2. 7   |   3. 14",
            "1. Une métaphore   |   2. Un oxymore   |   3. Une hyperbole",
            "1. Pixar   |   2. DreamWorks   |   3. Studio Ghibli"
        };

        string[] reponsesSalle = { "2", "1", "3", "2", "1", "2", "3", "1", "2", "3" };

        Console.WriteLine("\n=== SALLE 1 : CULTURE GÉNÉRALE ===");
        Console.WriteLine("Répondez à au moins 6 questions sur 10 pour ouvrir la porte.\n");

        // on pose les 10 questions une par une
        for (int i = 0; i < questionsSalle.Length; i++)
        {
            Console.WriteLine("Question " + (i + 1) + " : " + questionsSalle[i]);
            Console.WriteLine(choixSalle[i]);
            Console.Write("Votre réponse (1, 2 ou 3) : ");
            string rep = Console.ReadLine();

            if (rep == reponsesSalle[i])
            {
                Console.WriteLine("Bonne réponse ! (+10 points)\n");
                score = score + 10;
                bonnesReponses = bonnesReponses + 1;
            }
            else
            {
                Console.WriteLine("Mauvaise réponse !\n");
            }
        }

        // vérification du nombre de bonne réponse (6/10)
        if (bonnesReponses >= 6)
        {
            Console.WriteLine("BRAVO ! Vous avez " + bonnesReponses + "/10. La porte de la Salle 1 s'ouvre !");
        }
        else
        {
            Console.WriteLine("ÉCHEC : Vous n'avez que " + bonnesReponses + "/10. La porte reste fermée.");
        }

        dernierScore = score;
        Console.WriteLine("Score final de la partie : " + dernierScore + " points.");
    }
    else if (choix == "2")
    {
        Console.WriteLine("\nDernier score de " + nomJoueur + " : " + dernierScore + " points.");
    }
    else if (choix == "3")
    {
        quitter = true;
        Console.WriteLine("Au revoir !");
    }
    else
    {
        Console.WriteLine("Choix invalide, tapez 1, 2 ou 3.");
    }
}
