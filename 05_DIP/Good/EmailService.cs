namespace Solid._05_DIP.Good;

public interface IEmailService
{
    void Send();
}

public class EmailService: IEmailService
{
    public void Send()
    {
    }
}

public class FakeEmailService: IEmailService
{
    public void Send()
    {
    }
}

public class UserService(IEmailService emailService)
{
    
}