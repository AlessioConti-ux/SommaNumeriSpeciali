namespace SommaNumeriSpeciali
{
    internal class Program
    {

        static bool VerificaNumeroS (int n){

            bool r;

            if (n % 2 == 0 && n % 4 != 0)
            {
                r = true;
              

            }
            else
            {

                r = false;
              

            }
            return r;
        }   

        static int somma() {

            int s = 0;

            for (int i = 1; i <= 50 ; i++) {

                if (VerificaNumeroS(i)) {

                    s = s + i;

                }

            }
            
            return s;
        }

        static void Main(string[] args) {

            int r = somma();

            Console.WriteLine(r);

        }
    }
}
