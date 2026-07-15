using iText.Kernel.Pdf;
using iText.Kernel.Utils;

namespace InsuCore.Shared.Utils
{
    public class ByteArrayUtil
    {

        public static byte[] MergePdfBytes(byte[] pdf1, byte[] pdf2)
        {
            using var ms = new MemoryStream();

            using var pdfWriter = new PdfWriter(ms);
            using var pdfDoc = new PdfDocument(pdfWriter);
            var merger = new PdfMerger(pdfDoc);

            // Add first PDF
            using var reader1 = new PdfReader(new MemoryStream(pdf1));
            using var doc1 = new PdfDocument(reader1);
            merger.Merge(doc1, 1, doc1.GetNumberOfPages());

            // Add second PDF
            using var reader2 = new PdfReader(new MemoryStream(pdf2));
            using var doc2 = new PdfDocument(reader2);
            merger.Merge(doc2, 1, doc2.GetNumberOfPages());

            pdfDoc.Close();
            return ms.ToArray();
        }
    }
}
