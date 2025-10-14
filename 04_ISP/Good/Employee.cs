namespace Solid._04_ISP.Good;

public interface ISalaryCalculator
{
    void CalculateSalary();
}

public interface IBenefitsCalculator
{
    void CalculateBenefits();
}

public class FullTimeEmployee : ISalaryCalculator, IBenefitsCalculator
{
    public string Name { get; set; }

    public void CalculateSalary()
    {
        Console.WriteLine("Contract salary");
    }

    public void CalculateBenefits()
    {
        Console.WriteLine("Contract benefits");
    }
}

public class ContractEmployee : ISalaryCalculator
{
    public string Name { get; set; }

    public void CalculateSalary()
    {
        Console.WriteLine("Contract salary");
    }

}