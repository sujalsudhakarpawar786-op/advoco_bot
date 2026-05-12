using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.SessionState;
using ADVOCABOT.Helpers;
using iTextSharp.text;
using iTextSharp.text.pdf;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace ADVOCABOT
{
    public class DocumentExport : IHttpHandler, IRequiresSessionState
    {
        public void ProcessRequest(HttpContext context)
        {
            // Require login
            if (context.Session["UserID"] == null)
            {
                context.Response.Redirect("Login.aspx");
                return;
            }

            string docIdStr = context.Request.QueryString["docId"];
            string format = context.Request.QueryString["format"];

            if (string.IsNullOrEmpty(docIdStr) || string.IsNullOrEmpty(format))
            {
                context.Response.StatusCode = 400;
                context.Response.Write("Missing docId or format parameter.");
                return;
            }

            int docId;
            if (!int.TryParse(docIdStr, out docId))
            {
                context.Response.StatusCode = 400;
                context.Response.Write("Invalid docId.");
                return;
            }

            // Get document info from database
            DataTable dt = DBHelper.ExecuteQuery(
                "SELECT Title, FilePath FROM Documents WHERE DocID = @DocID",
                new SqlParameter("@DocID", docId));

            if (dt.Rows.Count == 0)
            {
                context.Response.StatusCode = 404;
                context.Response.Write("Document not found.");
                return;
            }

            string title = dt.Rows[0]["Title"].ToString();
            string filePath = dt.Rows[0]["FilePath"].ToString();
            string fullPath = context.Server.MapPath("~/" + filePath);

            if (!File.Exists(fullPath))
            {
                context.Response.StatusCode = 404;
                context.Response.Write("Document file not found on disk.");
                return;
            }

            string htmlContent = File.ReadAllText(fullPath, Encoding.UTF8);
            string safeTitle = SanitizeFileName(title);

            switch (format.ToLower())
            {
                case "pdf":
                    ExportAsPdf(context, htmlContent, safeTitle);
                    break;
                case "docx":
                    ExportAsDocx(context, htmlContent, safeTitle);
                    break;
                default:
                    context.Response.StatusCode = 400;
                    context.Response.Write("Unsupported format. Use 'pdf' or 'docx'.");
                    break;
            }
        }

        private void ExportAsPdf(HttpContext context, string htmlContent, string fileName)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                iTextSharp.text.Document doc = new iTextSharp.text.Document(iTextSharp.text.PageSize.A4, 40, 40, 40, 40);
                PdfWriter writer = PdfWriter.GetInstance(doc, ms);
                writer.CloseStream = false;
                doc.Open();

                // Define fonts
                var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16, BaseColor.BLACK);
                var headingFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12, BaseColor.BLACK);
                var bodyFont = FontFactory.GetFont(FontFactory.HELVETICA, 11, BaseColor.BLACK);
                var smallFont = FontFactory.GetFont(FontFactory.HELVETICA, 9, BaseColor.GRAY);

                // Extract title from HTML <title> or <h1>
                string docTitle = ExtractTag(htmlContent, "title") ?? ExtractTag(htmlContent, "h1") ?? fileName;
                doc.Add(new iTextSharp.text.Paragraph(docTitle, titleFont));
                doc.Add(new iTextSharp.text.Paragraph(" "));

                // Process HTML content into paragraphs
                string bodyHtml = ExtractTag(htmlContent, "body") ?? htmlContent;

                // Split on block-level tags to preserve structure
                string[] blocks = Regex.Split(bodyHtml, @"<\s*/?\s*(p|div|br|hr|h[1-6]|li|tr)[^>]*>", RegexOptions.IgnoreCase);

                foreach (string block in blocks)
                {
                    string text = StripHtmlTags(block).Trim();
                    if (string.IsNullOrEmpty(text)) continue;

                    // Detect if original block was a heading
                    bool isHeading = Regex.IsMatch(block, @"<h[1-6]", RegexOptions.IgnoreCase);
                    var font = isHeading ? headingFont : bodyFont;

                    var para = new iTextSharp.text.Paragraph(text, font);
                    para.SpacingAfter = 6f;
                    doc.Add(para);
                }

                // Add generation footer
                doc.Add(new iTextSharp.text.Paragraph(" "));
                var footer = new iTextSharp.text.Paragraph("Generated by AdvocaBot on " + DateTime.Now.ToString("MMMM dd, yyyy"), smallFont);
                footer.Alignment = Element.ALIGN_RIGHT;
                doc.Add(footer);

                doc.Close();
                byte[] bytes = ms.ToArray();

                context.Response.Clear();
                context.Response.ContentType = "application/pdf";
                context.Response.AddHeader("Content-Disposition", "attachment; filename=\"" + fileName + ".pdf\"");
                context.Response.BinaryWrite(bytes);
                context.Response.End();
            }
        }

        private void ExportAsDocx(HttpContext context, string htmlContent, string fileName)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                using (WordprocessingDocument wordDoc = WordprocessingDocument.Create(ms, WordprocessingDocumentType.Document))
                {
                    MainDocumentPart mainPart = wordDoc.AddMainDocumentPart();
                    mainPart.Document = new DocumentFormat.OpenXml.Wordprocessing.Document(new Body());

                    // Embed HTML as AltChunk
                    string altChunkId = "htmlChunk1";
                    AlternativeFormatImportPart chunk = mainPart.AddAlternativeFormatImportPart(
                        AlternativeFormatImportPartType.Html, altChunkId);

                    using (Stream chunkStream = chunk.GetStream())
                    using (StreamWriter sw = new StreamWriter(chunkStream, Encoding.UTF8))
                    {
                        sw.Write(htmlContent);
                    }

                    AltChunk altChunk = new AltChunk();
                    altChunk.Id = altChunkId;
                    mainPart.Document.Body.Append(altChunk);
                    mainPart.Document.Save();
                }

                byte[] bytes = ms.ToArray();

                context.Response.Clear();
                context.Response.ContentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                context.Response.AddHeader("Content-Disposition", "attachment; filename=\"" + fileName + ".docx\"");
                context.Response.BinaryWrite(bytes);
                context.Response.End();
            }
        }

        private string ExtractTag(string html, string tagName)
        {
            var match = Regex.Match(html, "<" + tagName + "[^>]*>(.*?)</" + tagName + ">", RegexOptions.IgnoreCase | RegexOptions.Singleline);
            return match.Success ? match.Groups[1].Value : null;
        }

        private string StripHtmlTags(string html)
        {
            // Remove HTML tags
            string text = Regex.Replace(html, @"<[^>]+>", " ");
            // Decode common HTML entities
            text = text.Replace("&amp;", "&").Replace("&lt;", "<").Replace("&gt;", ">")
                       .Replace("&quot;", "\"").Replace("&#39;", "'").Replace("&nbsp;", " ");
            // Collapse whitespace
            text = Regex.Replace(text, @"\s+", " ");
            return text;
        }

        private string SanitizeFileName(string name)
        {
            foreach (char c in Path.GetInvalidFileNameChars())
                name = name.Replace(c, '_');
            if (name.Length > 100)
                name = name.Substring(0, 100);
            return name;
        }

        public bool IsReusable
        {
            get { return false; }
        }
    }
}
