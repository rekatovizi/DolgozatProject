namespace DolgozatProject
{
    public class Dolgozat
    {
        internal List<int> pontok;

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
    }
}
