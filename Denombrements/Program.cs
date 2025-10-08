using System;

namespace Denombrements
{
    class Program
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        static int NbTotal()
        {
            // le nombre d'éléments à gérer
            Console.Write("nombre total d'éléments à gérer = ");
            // saisir le nombre
            int total = int.Parse(Console.ReadLine());
            return total;
        }

        /// <summary>
        /// g
        /// </summary>
        /// <returns></returns>
        static int SsEnsemble()
        {
            // le sous ensemble
            Console.Write("nombre d'éléments dans le sous ensemble = ");
            // saisir le nombre
            int nombre = int.Parse(Console.ReadLine());
            return nombre;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="total"></param>
        /// <param name="nombre"></param>
        /// <returns></returns>
        static long CalculRUn(int total, int nombre)
        {
            // calcul de r1
            long resultat = 1;
            for (int k = (total - nombre + 1); k <= total; k++)
                resultat *= k;
            return resultat;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="totalOuNombre"></param>
        /// <returns></returns>
        static long CalculRDeux(int totalOuNombre)
        {
            // calcul de r2
            long resultat = 1;
            for (int k = 1; k <= totalOuNombre; k++)
                resultat *= k;
            return resultat;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="args"></param>
        static void Main(string[] args)
        {
            int choix = 1;
            while (choix != 0)
            {
                Console.WriteLine("Permutation ...................... 1");
                Console.WriteLine("Arrangement ...................... 2");
                Console.WriteLine("Combinaison ...................... 3");
                Console.WriteLine("Quitter .......................... 0");
                Console.Write("Choix :                            ");
                choix = int.Parse(Console.ReadLine());
                if (choix == 0) 
                { 
                    Environment.Exit(0); 
                }
                else
                {
                    if (choix == 1)
                    {
                        // fonction nombre d'éléments à gérer
                        int total = NbTotal();
                        // fonction calcul de r2
                        long resultat = CalculRDeux(total);
                        Console.WriteLine(total + "! = " + resultat);
                    }
                    else
                    {
                        if (choix == 2)
                        {
                            // fonction nombre d'éléments à gérer
                            int total = NbTotal();
                            // fonction sous ensemble
                            int nombre = SsEnsemble();
                            // fonction calcul de r1
                            long resultat = CalculRUn(total, nombre);
                            //Console.WriteLine("résultat = " + (r1 / r2));
                            Console.WriteLine("A(" + total + "/" + nombre + ") = " + resultat);
                        }
                        else
                        {
                            // fonction nombre d'éléments à gérer
                            int total = NbTotal();
                            // fonction sous ensemble
                            int nombre = SsEnsemble();
                            // fonction calcul de r1
                            long resultat1 = CalculRUn(total, nombre);
                            // fonction calcul de r2
                            long resultat2 = CalculRDeux(nombre);
                            //Console.WriteLine("résultat = " + (r1 / r2));
                            Console.WriteLine("C(" + total + "/" + nombre + ") = " + (resultat1 / resultat2));
                        }
                    }
                }
            }
            Console.ReadLine();
        }
    }
}
