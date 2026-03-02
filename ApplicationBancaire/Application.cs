using System;
using System.Collections.Generic;
using System.Text;

namespace ApplicationBancaire
{
    internal class Application
    {
        public static void Run()
        {
            int choix = 0;
            int montant = 917;
            int decouvert = 0;
            int limiteRetrait = 1500;
            bool verif = false;
            bool quitter = false;

            Display.TxtDeroulant("Bienvenu dans votre BankingApp !");
            do
            {
                do
                {
                    Display.TxtDeroulant("""

                        1.Ajouter de l’argent
                        2.Retirer de l’argent
                        3.Changer Montant découvert
                        4.Consulter le crédit
                        5.Quitter l’application bancaire

                        """, speed: 5, ClearOn: false);
                    verif = int.TryParse(Console.ReadLine(), out choix);
                    Console.WriteLine();
                    if (choix <= 0 || choix > 5 || !verif) Display.TxtDeroulant("Veuillez entrer un choix valide");
                }
                while (choix <= 0 || choix > 5 || !verif);

                Console.Clear();

                switch (choix)
                {
                    case 1: { Gestion.Ajouter(ref montant); break; }
                    case 2: { Gestion.Retirer(ref montant, ref limiteRetrait, decouvert); break; }
                    case 3: { Gestion.ChangerDecouvert(ref decouvert); break; }
                    case 4: { Gestion.ConsulterLeCredit(montant, decouvert, limiteRetrait); break; }
                    case 5: { quitter = true; break; }
                    default: return;
                }

                Console.Clear();
            }
            while (!quitter);

            Display.TxtDeroulant("""
                N'OUBLIEZ PAS DE REPRENDRE VOTRE CARTE !!!

                Merci et à bientôt

                """);
        }
    }
}
