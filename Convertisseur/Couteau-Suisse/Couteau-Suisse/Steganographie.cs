///ETML 
///Auteur : Juliana Mendes Baptista
///Date : 16.12.2026
///Description : Cette classe va faire la steganographie, de encoder et decoder les données des utilisateurs
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Couteau_Suisse
{
    internal class Steganographie
    {
        /// <summary>
        /// Méthode qui permet a l'utilisateur de choisir entre les deux options
        /// </summary>
        public void ChoisirType()
        {
            Console.WriteLine("=== Stéganographie ===");
            Console.WriteLine("1. Encoder (Cacher un message)");
            Console.WriteLine("2. Décoder (Extraire un message caché)");
            do
            {
                Console.Write("\nVeuillez entrer votre choix : ");
                string entreeUtilisateur = Console.ReadLine();

                if (Regex.IsMatch(entreeUtilisateur, "[^1-2]"))
                {
                    Console.WriteLine("Entrée invalide! Vous devez choisir une option entre 1 et 2.\n");
                }
                else
                {
                    switch (entreeUtilisateur)
                    {
                        case "1":
                            Console.Clear();
                            EncoderTexte();
                            break;
                        case "2":
                            Console.Clear();
                            DecoderTexte();
                            break;
                    }
                }
            }
            while (true);
        }

        /// <summary>
        /// Cette méthode va encoder le texte fourni par l'utilisateur
        /// </summary>
        public void EncoderTexte()
        {
            do
            {
                Console.Write("Texte porteur (ce que l'on verra) : ");
                string entreeUtilisateur = Console.ReadLine();

                if (entreeUtilisateur == "")
                {
                    Console.WriteLine("Entrée invalide! La valeur ne peut pas être vide.\n");
                }
                else
                {
                    do
                    {
                        Console.Write("Message secret à cacher (A-Z et espace) : ");
                        string cacherMessage = Console.ReadLine();
                        cacherMessage = cacherMessage.ToUpper();

                        if (!Regex.IsMatch(cacherMessage, "[^1-9]"))
                        {
                            Console.WriteLine("Entrée invalide! La valeur doit contenir seulement des lettres.\n");
                        }
                        else
                        {
                            Console.WriteLine("Texte  sauvegarder en fichier .txt");
                        }
                    }
                    while (true);
                }
            }
            while (true);
        }

        /// <summary>
        /// Cette méthode va decoder la donnée fourni par l'utilisateur
        /// </summary>
        public void DecoderTexte()
        {
            do
            {
                Console.Write("Texte porteur (ce que l'on verra) : ");
                string entreeUtilisateur = Console.ReadLine();

                if (entreeUtilisateur == "")
                {
                    Console.WriteLine("Entrée invalide! La valeur ne peut pas être vide.\n");
                }
                else
                {
                    Console.WriteLine("WIP");
                }
            }
            while (true);
        }

        /// <summary>
        /// Cette méthode va sauvegarder les données de l'utilisateur dans un dossier
        /// </summary>
        /// <param name="data"></param>
        /// <param name="filePath"></param>
        public void SauvegarderTexte(List<byte> data, string filePath)
        {
            string path = "D:\\ETML-INF2\\T2\\I114\\M.Hausammann\\Projet\\114-Couteau-Suisse\\TextesEncoder";
            string inputFilePath = Path.Combine(path, "test.txt");
            string outputFilePath = Path.Combine(path, "hiddentest.txt");

            File.WriteAllBytes(filePath, data.ToArray());

            /*if (!File.Exists(inputFilePath))
            {
                Console.WriteLine("Error opening input file.");
                return;
            }
            List<byte> data = new List<byte>(File.ReadAllBytes(inputFilePath));*/

            Console.WriteLine("Message embedded successfully in Base64! Encoded image saved as " + outputFilePath + ".");
        }
    }
}
