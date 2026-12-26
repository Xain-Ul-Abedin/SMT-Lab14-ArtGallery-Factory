using System;

namespace ArtGalleryLab14_Factory
{
    // Factory Pattern: centralizes object creation based on notification channel
    public static class NotificationFactory
    {
        public static INotification CreateNotification(string channel)
        {
            return channel.Trim().ToUpperInvariant() switch
            {
                "EMAIL" => new EmailNotification(),
                "SMS" => new SmsNotification(),
                "WHATSAPP" => new WhatsAppNotification(),
                _ => throw new ArgumentException($"Unsupported notification channel: '{channel}'")
            };
        }
    }
}
