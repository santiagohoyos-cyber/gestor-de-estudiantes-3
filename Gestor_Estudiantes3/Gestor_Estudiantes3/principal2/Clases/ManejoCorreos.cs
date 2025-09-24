using System;
using System.Net.Mail;
using System.Configuration;
using DataSerializers;

namespace principal2.Clases
{
    public static class ManejoCorreos
    {
        public static void Enviar(Estudiante est, string destinatario, string asunto, string adjunto)
        {
            // Uso básico de SmtpClient para pruebas. Se recomienda smtp4dev en local para pruebas.
            var from = ConfigurationManager.AppSettings["fromEmail"] ?? "test@local.com";
            var smtp = ConfigurationManager.AppSettings["smtpServer"] ?? "localhost";
            var port = int.TryParse(ConfigurationManager.AppSettings["smtpPort"], out int p) ? p : 25;

            var mail = new MailMessage();
            mail.From = new MailAddress(from);
            mail.To.Add(destinatario);
            mail.Subject = asunto;
            mail.Body = $"Estudiante: {est.Nombre} - Promedio: {est.Promedio:F2} - Estado: {est.Estado}";
            if (!string.IsNullOrEmpty(adjunto)) mail.Attachments.Add(new Attachment(adjunto));

            using (var client = new SmtpClient(smtp, port))
            {
                client.Send(mail);
            }
        }
    }
}