using System;
using System.Collections.Generic;
using System.Text;

namespace ApplicationBancaire
{
    internal class Gestion
    {
        public static void Ajouter(ref int montant)
        {
            bool verif = false;
            int ajout = 0;
            do
            {
                Display.TxtDeroulant("Quel est le montant que vous souhaitez ajouter ? ", ClearOn: false);
                verif = int.TryParse(Console.ReadLine(), out ajout);
                if (ajout < 0 || !verif) Display.TxtDeroulant("Veuillez entrer un montant valide !!");
            }
            while (ajout < 0 || !verif);

            Console.Clear();

            montant += ajout;
            Display.TxtDeroulant($"Montant après l'ajout de {ajout} Euros : {montant} Euros");
        }
        public static void Retirer(ref int montant, ref int limiteRetrait, int decouvert)
        {
            bool verif = false;
            int retrait = 0;
            int saveLimite = limiteRetrait;
            int total = montant + decouvert;
            do
            {
                Display.TxtDeroulant("Quel est le montant que vous souhaitez retirer ? ", ClearOn: false);
                verif = int.TryParse(Console.ReadLine(), out retrait);
                if (retrait < 0 || !verif) Display.TxtDeroulant("Veuillez entrer un montant valide !!");
            }
            while (retrait < 0 || !verif);

            Console.Clear();

            limiteRetrait = limiteRetrait - retrait;
            if (limiteRetrait < 0)
            {
                limiteRetrait = saveLimite;
                Display.TxtDeroulant($"""
                    Retrait impossible car la limite journalière est atteinte.

                    Montant restant disponible pour le retrait {limiteRetrait} Euros
                    """, timeClear: 4000);
            }
            else if (total < retrait) { Display.TxtDeroulant("Tu n'as pas assez d'argent", timeClear: 4000); limiteRetrait = saveLimite; }
            else { montant -= retrait; Display.TxtDeroulant($"""
                Montant après le retrait de {retrait} Euros : {montant} Euros

                Limite du retrait journalier restant : {limiteRetrait} Euros
                """); }
        }
        public static void ChangerDecouvert(ref int decouvert)
        {
            bool verif = false;
            int montantDecouvert = 0;
            do
            {

                Display.TxtDeroulant("Quelle est le montant du découvert souhaitez ? Max : 200 ", ClearOn: false);
                verif = int.TryParse(Console.ReadLine(), out montantDecouvert);
                if (montantDecouvert > 200 || montantDecouvert < 0 || !verif) Display.TxtDeroulant("Veuillez entrer un montant valide !!");
            }
            while (montantDecouvert > 200 || montantDecouvert < 0 || !verif);
            decouvert = montantDecouvert;
            Console.Clear();
            Display.TxtDeroulant($"Voici le nouveau montant de votre découvert possible : {decouvert} Euros", timeClear: 4000);


        }
        public static void ConsulterLeCredit(int montant, int decouvert, int limiteRetrait)
        {
            Display.TxtDeroulant($"""
                Voici le montant de votre compte {montant} Euros

                Montant du découvert : {decouvert} Euros

                Limite du retrait journalier : {limiteRetrait} Euros

                """, timeClear: 4000);
        }
    }
}
