namespace C__Homework13
{

    internal class Program
    {
        class Firm
        {
            public string name;
            public int year;
            public string type;
            public string director;
            public int workers;
            public string address;
        }
        static void Main(string[] args)
        {
            Firm[] firms =
            {
                new Firm { name = "FoodCompany", year = 2020, type = "Marketing", director = "John White", workers = 150, address = "London" },
                new Firm { name = "TechIT", year = 2024, type = "IT", director = "Mike Black", workers = 50, address = "New York" },
                new Firm { name = "SuperFood", year = 2023, type = "Marketing", director = "Anna White", workers = 250, address = "London" },
                new Firm { name = "WhiteSoft", year = 2018, type = "IT", director = "Bob Black", workers = 500, address = "Berlin" }
            };

            int currentYear = 2026;

            IEnumerable<Firm> allFirms =
                from firm in firms
                select firm;

            IEnumerable<Firm> foodFirms =
                from firm in firms
                where firm.name.Contains("Food")
                select firm;

            IEnumerable<Firm> marketingFirms =
                from firm in firms
                where firm.type == "Marketing"
                select firm;

            IEnumerable<Firm> marketingOrIT =
                from firm in firms
                where firm.type == "Marketing" || firm.type == "IT"
                select firm;

            IEnumerable<Firm> more100 =
                from firm in firms
                where firm.workers > 100
                select firm;

            IEnumerable<Firm> between100And300 =
                from firm in firms
                where firm.workers >= 100 && firm.workers <= 300
                select firm;

            IEnumerable<Firm> londonFirms =
                from firm in firms
                where firm.address == "London"
                select firm;

            IEnumerable<Firm> directorWhite =
                from firm in firms
                where firm.director.Contains("White")
                select firm;

            IEnumerable<Firm> olderThan2 =
                from firm in firms
                where currentYear - firm.year > 2
                select firm;

            IEnumerable<Firm> days123 =
                from firm in firms
                where currentYear - firm.year == 0 
                select firm;

            IEnumerable<Firm> blackAndWhite =
                from firm in firms
                where firm.director.Contains("Black") && firm.name.Contains("White")
                select firm;
        }
    }
}
