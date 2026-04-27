namespace ControlloAbbigliamento
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> prezzo = new List<int>();

            string[] file = File.ReadAllLines("prodotti_abbigliamento.csv");

            for(int i = 1; i <  file.Length; i++)
            {
                string[] riga = file[i].Split(",");
                prezzo.Add(Convert.ToInt32(riga[3]));
            }

            int somma = 0, a = 0;
            double media = 0;

            foreach(int i  in prezzo)
            {
                somma = somma + i;
                a++;
                Console.WriteLine(i);
            }

            media = somma / a;
            Console.WriteLine(media);
        }
    }
}
