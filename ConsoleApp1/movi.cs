using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ConsoleApp1
{
    public class movi
    {
        public string name { get; set; }
        public int price { get; set; }
        public string category { get; set; }
        public DateTime date { get; set; }
        public double rating { get; set; }

        private List<movi> movie = new List<movi>();

        public movi(string name, int price, string category, DateTime date, double rating)
        {
            this.name = name;
            this.price = price;
            this.category = category;
            this.date = date;
            this.rating = rating;
        }
        public movi() { }
        public movi(string[] line)
        {
            this.name = line[0];
            this.price = int.Parse(line[1]);
            this.category = line[2];
            this.date = DateTime.Parse(line[3]);
            this.rating = double.Parse(line[4]);
        }
        // 1. Írj függvényt, amely paraméterként kap egy kategóriát
        //    és visszaadja, hány ilyen kategóriájú film van.
        public int cucc1(string category)
        {
            return movie.Where(x => x.category == category).Count();
        }

        // 2. Írj függvényt, amely paraméterként kap egy minimum értékelést 
        //    és visszaadja, hány film éri el legalább ezt az értéket.
        public int cucc2(double rating)
        {
            return movie.Where(x => x.rating >= rating).Count();
        }

        // 3. Írj függvényt, amely paraméterként kap egy hónapot 
        //    és visszaadja, hány film jelent meg ebben a hónapban.
        public int cucc3(int month)
        {
            return movie.Where(x => x.date.Month == month).Count();

        }

        // 4. Írj függvényt, amely paraméterként kap egy kategóriát,
        //    és visszaadja az adott kategóriájú filmek átlagárát.
        public double cucc4(string category)
        {
            return movie.Where(x => x.category == category).Average(x => x.price);
        }

        // 5. Írj függvényt, amely paraméterként kap egy minimum értékelést,
        //    és visszaadja az ilyen filmek átlagárát.
        public double cucc5(double rating)
        {
            return movie.Where(x => x.rating >= rating).Average(x => x.price);
        }


        // 7. Írj függvényt, amely paraméterként kap egy kategóriát,
        //    és visszaadja az adott kategóriájú filmek árainak összegét.
        public int cucc7(string category)
        {
            return movie.Where(x => x.category == category).Sum(x => x.price);
        }


        // 8. Írj függvényt, amely paraméterként kap egy évet,
        //     és visszaadja az adott év legkorábban megjelent filmjének nevét.
        public string cucc8(int year)
        {
            return movie.Where(x => x.date.Year == year).OrderBy(x => x.date).First().name;
        }

        // 9. Írj függvényt, amely paraméterként kap egy kategóriát és egy hónapot,
        //    és visszaadja az ilyen filmek árainak összegét.
        public int cucc9(string category, int month)
        {
            return movie.Where(x => x.category == category && x.date.Month == month).Sum(x => x.price);
        }

        // 10. Írj függvényt, amely paraméterként kap egy kategóriát,
        //     és listában visszaadja az ilyen filmek neveit.
        public List<string> cucc10(string category)
        {
            return movie.Where(x => x.category == category).Select(x => x.name).ToList();
        }

        // 11. Írj függvényt, amely paraméterként kap egy keresett szót
        //     és visszaadja azoknak a filmeknek a nevét,
        //     amelyek címében szerepel ez a szó.
        public List<string> cucc11(string word)
        {
            return movie.Where(x => x.name.Contains(word)).Select(x => x.name).ToList();
        }

        // 12. Írj függvényt, amely paraméterként kap egy minimum árat,
        //     és visszaadja az ennél drágább filmek neveit.
        public List<string> cucc12(int minar)
        {
            return movie.Where(x => x.price > minar).Select(x => x.name).ToList();
        }

        // 13. Írj függvényt, amely paraméterként kap egy hónapot,
        //     és visszaadja az adott hónapban megjelent filmek neveit.
        public List<string> cucc13(int month)
        {
            return movie.Where(x => x.date.Month == month).Select(x => x.name).ToList();
        }
        // 14. Írj függvényt, amely paraméterként kap egy minimum értékelést,
        //     és visszaadja az ilyen filmek neveit.
        public List<string> cucc14(double minertek)
        {
            return movie.Where(x => x.rating == minertek).Select(x => x.name).ToList();
        }

        // 15. Írj függvényt, amely paraméterként kap két kategóriát,
        //     és visszaadja az ezek valamelyikébe tartozó filmek neveit.
        public List<string> cucc15(string categ, string categ1)
        {
            return movie.Where(x => x.category == categ || x.category == categ1).Select(x => x.name).ToList();
        }
        // 16. Írj függvényt, amely paraméterként kap egy minimum és maximum árat,
        //     és visszaadja az ebbe a tartományba eső filmek neveit.
        public List<string> cucc16(int min, int max)
        {
            return movie.Where(x => x.price == min || x.price == max).Select(x => x.name).ToList();
        }
        // 17. Írj függvényt, amely paraméterként kap egy pontos értékelést,
        //     és visszaadja az ilyen értékelésű filmek neveit.
        public List<string> cucc17(double rating)
        {
            return movie.Where(x => x.rating == rating).Select(x => x.name).ToList();
        }
        // 18. Írj függvényt, amely paraméterként kap egy évszámot,
        //     és visszaadja az adott évben megjelent filmek neveit.
        public List<string> cucc18(int ev)
        {
            return movie.Where(x => x.date.Year == ev).Select(x => x.name).ToList();
        }
        // 19. Írj függvényt, amely paraméterként kap egy kezdőszöveget,
        //     és visszaadja azokat a filmeket, amelyek neve ezzel kezdődik.
        public List<string> cucc19(string szov)
        {
            return movie.Where(x => x.name.Contains(szov)).Select(x => x.name).ToList();
        }
        // 20. Írj függvényt, amely paraméterként kap egy minimum és maximum értékelést,
        //     és visszaadja az ebbe a tartományba eső filmeket.
        public List<string> cucc20(double minrat, double maxrat)
        {
            return movie.Where(x => x.rating > minrat && x.rating < maxrat).Select(x => x.name).ToList();
        }
        // 21. Írj függvényt, amely paraméterként kap egy kategóriát,
        //     és visszaadja a legdrágább ilyen film nevét.
        public List<string> cucc21(string categri)
        {
            return movie.Where(x => x.category == category).OrderByDescending(x => x.price).Select(x => x.name).ToList();
        }
        // 22. Írj függvényt, amely visszaadja a legolcsóbb film árát.
        public int cucc22()
        {
            return movie.OrderBy(x => x.price).First().price;
        }
       

        // 24. Írj függvényt, amely visszaadja a legdrágább film árát.
        public int cucc24()
        {
            return movie.OrderByDescending(x => x.price).First().price;
        }

    }
}
