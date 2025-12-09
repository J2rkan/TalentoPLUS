using System;
using System.IO;
using System.Threading.Tasks;
using PdfSharpCore.Drawing;
using PdfSharpCore.Pdf;
using TalentoPlus.Domain.Entities;
using TalentoPlus.Domain.Interfaces;

namespace TalentoPlus.Infrastructure.Services
{
    // Implementación del servicio de generación de PDF utilizando PdfSharpCore.
    public class PdfSharpService : IPdfService
    {
        public Task<byte[]> GenerateResumePdfAsync(Employee employee)
        {
            // Usamos Task.Run para evitar bloquear el hilo, aunque PdfSharp no es inherentemente async.
            return Task.Run(() =>
            {
                var document = new PdfDocument();
                document.Info.Title = $"Hoja de Vida - {employee.FirstName} {employee.LastName}";
                var page = document.AddPage();
                var gfx = XGraphics.FromPdfPage(page);
                var fontTitle = new XFont("Arial", 16, XFontStyle.Bold);
                var fontSection = new XFont("Arial", 12, XFontStyle.Bold);
                var fontNormal = new XFont("Arial", 10, XFontStyle.Regular);

                int y = 50;
                int leftMargin = 50;
                int lineHeight = 18;

                // --- 1. Encabezado ---
                gfx.DrawString("HOJA DE VIDA SIMPLIFICADA", fontTitle, XBrushes.DarkBlue, leftMargin, y);
                y += lineHeight * 2;
                
                // --- 2. Datos Personales ---
                gfx.DrawString("DATOS PERSONALES", fontSection, XBrushes.Black, leftMargin, y);
                y += lineHeight;

                gfx.DrawString($"Nombre Completo: {employee.FirstName} {employee.LastName}", fontNormal, XBrushes.Black, leftMargin, y);
                y += lineHeight;
                gfx.DrawString($"Documento: {employee.DocumentNumber}", fontNormal, XBrushes.Black, leftMargin, y);
                y += lineHeight;

                // --- 3. Perfil Profesional ---
                gfx.DrawString("PERFIL PROFESIONAL", fontSection, XBrushes.Black, leftMargin, y + lineHeight);
                y += lineHeight * 2;
                // Dividir el perfil en varias líneas si es largo
                var profileLines = employee.ProfessionalProfile.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var line in profileLines)
                {
                    gfx.DrawString(line, fontNormal, XBrushes.Black, leftMargin, y);
                    y += lineHeight;
                }
                y += lineHeight;

                // --- 4. Información Laboral y Académica ---
                gfx.DrawString("INFORMACIÓN LABORAL", fontSection, XBrushes.Black, leftMargin, y);
                y += lineHeight;
                gfx.DrawString($"Departamento: {employee.Department?.Name ?? "N/A"}", fontNormal, XBrushes.Black, leftMargin, y);
                y += lineHeight;
                gfx.DrawString($"Cargo: {employee.JobTitle?.Name ?? "N/A"}", fontNormal, XBrushes.Black, leftMargin, y);
                y += lineHeight;
                gfx.DrawString($"Salario: ${employee.Salary:N0}", fontNormal, XBrushes.Black, leftMargin, y);
                y += lineHeight;
                gfx.DrawString($"Fecha de Ingreso: {employee.HireDate:dd/MM/yyyy}", fontNormal, XBrushes.Black, leftMargin, y);
                y += lineHeight;
                gfx.DrawString($"Estado: {employee.Status}", fontNormal, XBrushes.Black, leftMargin, y);
                y += lineHeight;

                gfx.DrawString("NIVEL EDUCATIVO", fontSection, XBrushes.Black, leftMargin, y);
                y += lineHeight;
                gfx.DrawString($"Nivel: {employee.EducationLevel?.Name ?? "N/A"}", fontNormal, XBrushes.Black, leftMargin, y);
                y += lineHeight * 2;
                
                // --- 5. Contacto ---
                gfx.DrawString("DATOS DE CONTACTO", fontSection, XBrushes.Black, leftMargin, y);
                y += lineHeight;
                gfx.DrawString($"Email: {employee.Email}", fontNormal, XBrushes.Black, leftMargin, y);

                // --- Conversión a Byte Array ---
                using (var ms = new MemoryStream())
                {
                    document.Save(ms);
                    return ms.ToArray();
                }
            });
        }
    }
}