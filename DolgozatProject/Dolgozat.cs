namespace DolgozatProject
{
    public class Dolgozat
    {
        private List<int> pontok;

        internal List<int> Pontok { get => pontok;}

        public Dolgozat()
        {
            pontok = new List<int>();
        }

        public void PontFelvesz(int x)
        {
            if (x < -1 || x > 100)
            {
                throw new ArgumentException("A pontnak -1 és 100 között kell lenie");
            }
            else
            {
                pontok.Add(x);
            }
        }
        public bool MindenkiMegirta()
        {
            if (pontok.Count() > 0 && !pontok.Contains(-1))
            {
                return true;
            }
            else if(pontok.Count() == 0) 
            {
                throw new ArgumentException("A listában nincs adat");

            }
            else
            {
                return false;
            }
        }
        public int Bukas()
        {
            int bukott = 0;
            foreach (int x in pontok)
            {
                if(x < 50 && x >= 0)
                {
                    bukott++;
                }
            }
            return bukott;
        }

        public int Elegseges()
        {
            int elegseges = 0;
            foreach (int x in pontok)
            {
                if (x >= 50 && x <= 60)
                {
                    elegseges++;
                }
            }
            return elegseges;
        }
        public int Kozepes()
        {
            int Kozepes = 0;
            foreach (int x in pontok)
            {
                if (x >= 61 && x <= 70)
                {
                    Kozepes++;
                }
            }
            return Kozepes;
        }

        public int Jo()
        {
            int jo = 0;
            foreach (int x in pontok)
            {
                if (x >= 71 && x <= 80)
                {
                    jo++;
                }
            }
            return jo;
        }

        public int Jeles()
        {
            int jeles = 0;
            foreach (int x in pontok)
            {
                if (x >= 81)
                {
                    jeles++;
                }
            }
            return jeles;
        }

        public bool Gyanus(int kivalok)
        {
            if (kivalok < 0)
            {
                throw new ArgumentException("Kiválok száma nem lehet negatív");
            }
            if (kivalok > Jeles())
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool Ervenytelen()
        {
            int nemirt = 0;
            foreach(int x in pontok)
            {
                if(x == -1)
                {
                    nemirt++;
                }
            }
            if ( nemirt > pontok.Count() / 2)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
