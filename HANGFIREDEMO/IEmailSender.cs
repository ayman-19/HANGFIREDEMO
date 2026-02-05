namespace HANGFIREDEMO;

public interface IEmailSender
{
    Task Send(string email);
}
