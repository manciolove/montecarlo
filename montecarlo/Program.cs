namespace montecarlo
{
    internal class Program
    {
        //funzione rettangolo
        static int Rettangolo(int l, int lanci)
        {
            Random rnd = new Random();
            int cLanciRett = 0;
            for (int i = 0; i < lanci; i++)
            {
                int x = rnd.Next(0, l);
                int y = rnd.Next(0, l);

                if (x > l / 2)
                {
                    cLanciRett++;
                }
            }
            int A = l * l;
            int aR = (cLanciRett * A) / lanci;
            return aR;
        }

        //funzione cerchio
        static int Cerchio(int r)
        {
            double A;
            int centroX = 5;
            int centroY = 5;
            int lanci = 1000000;
            int cLanciCerchio = 0;
            A = Math.PI * r * r;
            Random rnd = new Random();

            for (int i = 0; i < lanci; i++) {
                int x = rnd.Next(0, r);
                int y = rnd.Next(0, r);

                distanza
            }

        }
        static void Main(string[] args)
        {
            int l = 0;
            int lanci = 1000000;
            int aR = Rettangolo(l, lanci);

        }
    }
}

