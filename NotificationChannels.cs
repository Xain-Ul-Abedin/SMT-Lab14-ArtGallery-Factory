using System;

namespace ArtGalleryLab14_Factory
{
    public class EmailNotification : INotification
    {
        public void Send(string recipient, string message)
        {
            Console.WriteLine($"  [EMAIL]    To: {recipient} | Message: {message}");
        }
    }

    public class SmsNotification : INotification
    {
        public void Send(string recipient, string message)
        {
            Console.WriteLine($"  [SMS]      To: {recipient} | Message: {message}");
        }
    }

    public class WhatsAppNotification : INotification
    {
        public void Send(string recipient, string message)
        {
            Console.WriteLine($"  [WHATSAPP] To: {recipient} | Message: {message}");
        }
    }
}
