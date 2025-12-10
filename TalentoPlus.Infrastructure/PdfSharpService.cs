using PdfSharp.Drawing;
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
            var fontTitle = new XFont("Verdana", 20, XFontStyleEx.Bold);
            var fontRegular = new XFont("Verdana", 12, XFontStyleEx.Regular);

            gfx.DrawString("Hoja de Vida", fontTitle, XBrushes.Black, new XRect(0, 20, page.Width, page.Height), XStringFormats.TopCenter);

            int y = 60;
            int x = 40;
            int lineHeight = 20;

            DrawLine(gfx, fontRegular, x, ref y, $"Nombre: {employee.FirstName} {employee.LastName}");
            DrawLine(gfx, fontRegular, x, ref y, $"Documento: {employee.DocumentNumber}");
            DrawLine(gfx, fontRegular, x, ref y, $"Email: {employee.Email}");
            DrawLine(gfx, fontRegular, x, ref y, $"Cargo: {employee.JobTitle?.Name ?? "N/A"}");
            DrawLine(gfx, fontRegular, x, ref y, $"Departamento: {employee.Department?.Name ?? "N/A"}");
            DrawLine(gfx, fontRegular, x, ref y, $"Nivel Educativo: {employee.EducationLevel?.Name ?? "N/A"}");
            DrawLine(gfx, fontRegular, x, ref y, $"Salario: {employee.Salary:C}");
            DrawLine(gfx, fontRegular, x, ref y, $"Fecha Ingreso: {employee.HireDate.ToShortDateString()}");
            DrawLine(gfx, fontRegular, x, ref y, $"Estado: {employee.Status}");
            
            y += 20;
            DrawLine(gfx, fontRegular, x, ref y, "Perfil Profesional:");
            var profileRect = new XRect(x, y, page.Width - 2 * x, 100);
            // Simple text wrapping is complex in PdfSharp, just drawing string for now
            gfx.DrawString(employee.ProfessionalProfile ?? "Sin perfil", fontRegular, XBrushes.Black, profileRect, XStringFormats.TopLeft);

            document.Save(stream, false);
            return Task.FromResult(stream.ToArray());
        }
    }

    private void DrawLine(XGraphics gfx, XFont font, int x, ref int y, string text)
    {
        gfx.DrawString(text, font, XBrushes.Black, x, y);
        y += 20;
    }
}