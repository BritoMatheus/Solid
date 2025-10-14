namespace SRP.Good
{
    public class Report
    {
        public void Generate()
        {
            PrintService printService = new PrintService();
            printService.Print(this);

            PrintRepository printRepository = new PrintRepository();
            printService.Save(this);
        }
        
    }
}