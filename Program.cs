namespace ControlloAbbigliamento
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<double> prezzo = new List<double>();

            string[] file = File.ReadAllLines("prodotti_abbigliamento.csv");

            for (int i = 1; i < file.Length; i++)
            {
                string[] riga = file[i].Split(",");
                riga[3] = riga[3].Replace(".", ",");
                prezzo.Add(Convert.ToDouble(riga[3]));

            }

            double media = 0, somma = 0;

            foreach(double i  in prezzo)
            {
                somma = somma + i;
                Console.WriteLine(i);
            }

            media = somma / prezzo.Count;
            Console.WriteLine(media);





            List<string> disponibilità = new List<string>();

            for (int i = 1; i < file.Length; i++)
            {
                string[] riga = file[i].Split(",");
                disponibilità.Add(riga[4]);
            }

            int nonDisponibili = 0;

            foreach(string i in disponibilità)
            {
                if(i == "Non disponibile")
                {
                    nonDisponibili++;
                }
            }

            Console.WriteLine("Prodotti non disponibili: " + nonDisponibili);





            List<string> categorie = new List<string>();
            bool trovato = false;

            
            for (int i = 1; i < file.Length; i++)
            {
                string[] riga = file[i].Split(",");
                trovato = false;

                for(int j = 0; j < categorie.Count; j++)
                {
                    if (riga[2] == categorie[j])
                    {
                        trovato = true;
                    }
                }

                if(trovato == false)
                {
                    categorie.Add(riga[2]);
                }
            }

            
            Console.WriteLine("Ci sono " + categorie.Count + " categorie");
        }
    }
}
