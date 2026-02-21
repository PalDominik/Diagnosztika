namespace Diagnosztika
{
    internal class Program
    {
        static int X = 10;
        static int Y = 7;

        static double[,] paciens = new double[X, Y];
        static double[,] tartomany = { { 13.5, 17.5 }, { 4000, 11000 }, { 70, 100 }, { 80, 210 },{0.7,1.3},{10,40 }};
        static int[] problemas = new int[X];
        
        static Random random = new Random();


        static void feltolt()
        {
            for (int i = 0; i < paciens.GetLength(0); i++)
            {
                            paciens[i, 0] = Math.Truncate((random.NextDouble() * 19) * 100) / 100;
							//Console.Write($"{paciens[i,j], 6} ||  ");
                         
                            paciens[i, 1] = random.Next(3000,14000);
                           
							paciens[i, 2] = random.Next(50,120);

                            paciens[i, 3] = random.Next(150, 260);

							paciens[i, 4] = Math.Truncate((random.NextDouble() * 3) * 100) / 100;

							paciens[i, 5] = random.Next(1, 55);
                            //Console.Write($"{paciens[i, j],6} ||  ");

                            paciens[i, 6] = random.Next(4,20);
            }
        }

        
        static void Vizsgalat()
        {
			for (int i = 0; i < paciens.GetLength(0); i++)
			{
				if(paciens[i, 0] < tartomany[0,0] || paciens[i, 0] > tartomany[0, 1])
                    problemas[i] += 1;

                if (paciens[i, 1] < tartomany[1, 0] || paciens[i, 1] > tartomany[1, 1])
                    problemas[i] += 1;

				if(paciens[i, 2] < tartomany[2, 0] || paciens[i, 2] > tartomany[2, 1])
                problemas[i] += 1;

                if (paciens[i, 3] < tartomany[3, 0] || paciens[i, 3] > tartomany[3, 1])
                    problemas[i] += 1;

				if(paciens[i, 4] < tartomany[4, 0] || paciens[i, 4] > tartomany[4, 1])
                    problemas[i] += 1;

				if(paciens[i, 5] < tartomany[5, 0] || paciens[i,5] > tartomany[5, 1])
                    problemas[i] += 1;

                if (paciens[i, 6] > 10)
                    problemas[i] += 1;

                Console.WriteLine($"{i+1}. pácines: {problemas[i]} problémás érték");

			}
            int legrosszabb = 0;


            for(int i = 1; i < problemas.Length; i++)
            {
                if (problemas[i] > problemas[legrosszabb])
                    legrosszabb = i;
            }

			Console.WriteLine($"A legrosszabb pácines: {legrosszabb+1}");

		}


        static void Main(string[] args)
        {
            feltolt();
            Vizsgalat();
        }
    }
}
