using System;

namespace ArtGalleryLab14_Factory
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=====================================================================");
            Console.WriteLine("  ONLINE ART GALLERY - FACTORY DESIGN PATTERN (LAB 14)");
            Console.WriteLine("=====================================================================\n");

            INotification email = NotificationFactory.CreateNotification("EMAIL");
            email.Send("collector@artgallery.pk", "Your order #9001 has been confirmed.");

            INotification sms = NotificationFactory.CreateNotification("SMS");
            sms.Send("+92-300-1234567", "Artwork 'Monsoon Horizon' has been shipped.");

            INotification whatsapp = NotificationFactory.CreateNotification("WHATSAPP");
            whatsapp.Send("+92-321-7654321", "Artist submission 'Lahore Dusk' is APPROVED.");

            Console.WriteLine("\n[Unsupported Channel Guard Test]");
            try
            {
                INotification invalid = NotificationFactory.CreateNotification("FAX");
                invalid.Send("test", "hello");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"  Caught expected exception: {ex.Message}");
            }
        }
    }
}
