using System;
using System.Net;
using System.Net.Mail;
class MailService
{
    private string smtpServer = "smtp.gmail.com";
    private int smtpPort = 587;
    private string senderEmail = "your_email@gmail.com";
    private string senderPassword = "your_app_password";
    public void SendLoginNotification(string userEmail)
    {
        try
        {
            string subject = "Новий вхід у ваш акаунт";

            string body = $"Зафіксовано новий вхід з вашим паролем {DateTime.Now:dd.MM.yyyy HH:mm:ss}. " +
                          $"Якщо це були не ви, радимо негайно змінити пароль.";

            MailMessage message = new MailMessage();
            message.From = new MailAddress(senderEmail);
            message.To.Add(userEmail);
            message.Subject = subject;
            message.Body = body;

            SmtpClient client = new SmtpClient(smtpServer, smtpPort)
            {
                Credentials = new NetworkCredential(senderEmail, senderPassword),
                EnableSsl = true
            };

            client.Send(message);

            Console.WriteLine("📧 Лист відправлено!");
        }
        catch (Exception ex)
        {
            Console.WriteLine("❌ Помилка відправки: " + ex.Message);
        }
    }
}
class Program
{
    static void Main()
    {
        Console.Write("Email: ");
        string email = Console.ReadLine();

        Console.Write("Password: ");
        string password = Console.ReadLine();
        bool isAuthSuccess = true;

        if (isAuthSuccess)
        {
            Console.WriteLine("✅ Успішний вхід!");
            MailService mailService = new MailService();
            mailService.SendLoginNotification(email);
        }
        else
        {
            Console.WriteLine("❌ Невірні дані!");
        }
    }
}
