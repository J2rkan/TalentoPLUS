using PdfSharp.Drawing;
using PdfSharp.Drawing.Layout;
using PdfSharp.Pdf;
using TalentoPlus.Domain;
using TalentoPlus.Domain.Entities;

namespace TalentoPlus.Infrastructure;

public class PdfSharpService : IPdfService
{
    public Task<byte[]> GenerateResumePdfAsync(Employee employee)
    {
        using (var stream = new MemoryStream())
        {
            var document = new PdfDocument();
            var page = document.AddPage();
            var gfx = XGraphics.FromPdfPage(page);
            var fontTitle = new XFont("Arial", 24, XFontStyleEx.Bold);
            var fontHeader = new XFont("Arial", 14, XFontStyleEx.Bold);
            var fontRegular = new XFont("Arial", 12, XFontStyleEx.Regular);

            // Draw Border
            var pen = new XPen(XColors.Navy, 2);
            gfx.DrawRectangle(pen, 20, 20, page.Width.Point - 40, page.Height.Point - 40);

            // Title
            gfx.DrawString("Hoja de Vida", fontTitle, XBrushes.Navy, new XRect(0, 40, page.Width.Point, 40), XStringFormats.Center);

            double y = 100;
            double x = 60;
            
            // Personal Info Section
            gfx.DrawString("Información Personal", fontHeader, XBrushes.Navy, x, y);
            y += 30;
            DrawLine(gfx, fontRegular, x, ref y, $"Nombre Completo: {employee.FirstName} {employee.LastName}");
            DrawLine(gfx, fontRegular, x, ref y, $"Documento: {employee.DocumentNumber}");
            DrawLine(gfx, fontRegular, x, ref y, $"Email: {employee.Email}");
            
            y += 20;
            // Professional Info Section
            gfx.DrawString("Información Profesional", fontHeader, XBrushes.Navy, x, y);
            y += 30;
            DrawLine(gfx, fontRegular, x, ref y, $"Cargo: {employee.JobTitle?.Name ?? "N/A"}");
            DrawLine(gfx, fontRegular, x, ref y, $"Departamento: {employee.Department?.Name ?? "N/A"}");
            DrawLine(gfx, fontRegular, x, ref y, $"Nivel Educativo: {employee.EducationLevel?.Name ?? "N/A"}");
            DrawLine(gfx, fontRegular, x, ref y, $"Fecha de Ingreso: {employee.HireDate.ToShortDateString()}");
            DrawLine(gfx, fontRegular, x, ref y, $"Salario: {employee.Salary:C}");
            DrawLine(gfx, fontRegular, x, ref y, $"Estado: {employee.Status}");

            y += 20;
            // Profile Section
            gfx.DrawString("Perfil Profesional", fontHeader, XBrushes.Navy, x, y);
            y += 30;
            
            var profileRect = new XRect(x, y, page.Width.Point - 2 * x, 200);
            var tf = new XTextFormatter(gfx);
            tf.DrawString(employee.ProfessionalProfile ?? "Sin perfil profesional registrado.", fontRegular, XBrushes.Black, profileRect, XStringFormats.TopLeft);

            // Footer
            gfx.DrawString($"Generado por TalentoPlus - {DateTime.Now.ToShortDateString()}", new XFont("Verdana", 8, XFontStyleEx.Italic), XBrushes.Gray, new XRect(0, page.Height.Point - 40, page.Width.Point, 20), XStringFormats.Center);

            document.Save(stream, false);
            return Task.FromResult(stream.ToArray());
        }
    }

    private void DrawLine(XGraphics gfx, XFont font, double x, ref double y, string text)
    {
        gfx.DrawString(text, font, XBrushes.Black, x, y);
        y += 25;
    }
}