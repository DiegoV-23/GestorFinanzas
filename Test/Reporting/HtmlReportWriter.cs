using System.Net;
using System.Text;

namespace test.Reporting
{
    public static class HtmlReportWriter
    {
        public static void Generate(string outputPath, string baseUrl, List<ScenarioResult> results)
        {
            int passed = results.Count(r => r.Passed);
            int failed = results.Count(r => !r.Passed);

            var report = new StringBuilder();
            report.AppendLine("<!DOCTYPE html>");
            report.AppendLine("<html lang=\"es\">");
            report.AppendLine("<head>");
            report.AppendLine("  <meta charset=\"utf-8\" />");
            report.AppendLine("  <title>Reporte QA - GestorFinanzas</title>");
            report.AppendLine("  <style>");
            report.AppendLine("    *{box-sizing:border-box}");
            report.AppendLine("    body{max-width:1120px;margin:0 auto;padding:36px 22px;font-family:'Segoe UI',system-ui,sans-serif;background:#0f172a;color:#e2e8f0}");
            report.AppendLine("    h1{margin:0 0 8px;font-size:28px;color:#ffffff;letter-spacing:-.02em}");
            report.AppendLine("    .muted{color:#94a3b8;font-size:14px}");
            report.AppendLine("    .summary{display:flex;gap:16px;flex-wrap:wrap;margin:24px 0}");
            report.AppendLine("    .metric{min-width:170px;padding:18px 22px;border:1px solid #334155;border-radius:12px;background:#1e293b}");
            report.AppendLine("    .metric strong{display:block;font-size:26px;color:#38bdf8}");
            report.AppendLine("    .metric span{color:#94a3b8;font-size:13px}");
            report.AppendLine("    .metric.passed strong{color:#4ade80}");
            report.AppendLine("    .metric.failed strong{color:#f87171}");
            report.AppendLine("    .scenario{display:grid;grid-template-columns:minmax(0,1.4fr) minmax(260px,38%);gap:20px;margin:16px 0;padding:20px;border:1px solid #334155;border-radius:12px;background:#1e293b}");
            report.AppendLine("    .scenario h2{margin:8px 0;font-size:17px;color:#f8fafc}");
            report.AppendLine("    .scenario p{color:#cbd5e1;font-size:14px;line-height:1.5}");
            report.AppendLine("    .badge{display:inline-block;padding:5px 10px;border-radius:20px;background:rgba(74,222,128,0.15);color:#4ade80;border:1px solid rgba(74,222,128,0.3);font-size:11px;font-weight:700;text-transform:uppercase;letter-spacing:.07em}");
            report.AppendLine("    .badge.fail{background:rgba(248,113,113,0.15);color:#f87171;border:1px solid rgba(248,113,113,0.3)}");
            report.AppendLine("    details{margin:10px 0;color:#94a3b8;font-size:13px;overflow-wrap:anywhere}");
            report.AppendLine("    .duration{color:#64748b;font-size:12px}");
            report.AppendLine("    img{display:block;width:100%;height:auto;border:1px solid #475569;border-radius:8px}");
            report.AppendLine("    @media(max-width:800px){body{padding:24px 14px}.scenario{grid-template-columns:1fr}.scenario img{max-width:560px}}");
            report.AppendLine("  </style>");
            report.AppendLine("</head>");
            report.AppendLine("<body>");
            report.AppendLine("  <h1>Reporte de Pruebas Automatizadas · GestorFinanzas</h1>");
            report.AppendLine($"  <p class=\"muted\">Selenium WebDriver · NUnit · {WebUtility.HtmlEncode(baseUrl)} · Ejecutado {DateTime.Now:yyyy-MM-dd HH:mm:ss}</p>");
            report.AppendLine("  <section class=\"summary\" aria-label=\"Resumen\">");
            report.AppendLine($"    <div class=\"metric\"><strong>{results.Count}</strong><span>Escenarios ejecutados</span></div>");
            report.AppendLine($"    <div class=\"metric passed\"><strong>{passed}</strong><span>Correctos</span></div>");
            report.AppendLine($"    <div class=\"metric failed\"><strong>{failed}</strong><span>Fallidos</span></div>");
            report.AppendLine("  </section>");

            foreach (var result in results)
            {
                var status = result.Passed ? "Correcto" : "Fallido";
                var badgeClass = result.Passed ? "badge" : "badge fail";

                report.AppendLine("  <article class=\"scenario\">");
                report.AppendLine("    <div>");
                report.AppendLine($"      <span class=\"{badgeClass}\">{status}</span>");
                report.AppendLine($"      <h2>{WebUtility.HtmlEncode(result.Name)}</h2>");
                report.AppendLine($"      <p>{WebUtility.HtmlEncode(result.Description)}</p>");
                report.AppendLine($"      <details><summary>Detalle técnico</summary><p>{WebUtility.HtmlEncode(result.Message)}</p></details>");
                report.AppendLine($"      <span class=\"duration\">Hora: {result.ExecutedAt:HH:mm:ss}</span>");
                report.AppendLine("    </div>");
                if (!string.IsNullOrEmpty(result.ScreenshotRelativePath))
                {
                    report.AppendLine($"    <div><img src=\"{result.ScreenshotRelativePath}\" alt=\"Captura {WebUtility.HtmlEncode(result.Name)}\" /></div>");
                }
                report.AppendLine("  </article>");
            }

            report.AppendLine("</body>");
            report.AppendLine("</html>");

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);
            File.WriteAllText(outputPath, report.ToString(), Encoding.UTF8);
        }
    }
}

