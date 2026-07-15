using iText.IO.Image;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using QRCoder;



namespace InsuCore.Shared.Utils
{
    public class QrCodeUtil
    {
        public static byte[] GenerateQrCode(string qrCodeText)
        {
            if (string.IsNullOrWhiteSpace(qrCodeText))
                throw new ArgumentException("QR code text cannot be null or empty.", nameof(qrCodeText));

            // Generate QR code bytes as PNG
            using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
            {
                QRCodeData qrCodeData = qrGenerator.CreateQrCode(qrCodeText, QRCodeGenerator.ECCLevel.Q);
                using (PngByteQRCode qrCode = new PngByteQRCode(qrCodeData))
                {
                    // 20 pixels per module (adjust size if needed)
                    return qrCode.GetGraphic(20);
                }
            }
        }

        public static byte[] AddQrCodeToPdf(byte[] pdfBytes, string qrCodeText)
        {
            // Validation
            if (pdfBytes == null || pdfBytes.Length == 0)
                throw new ArgumentException("Input PDF cannot be null or empty.", nameof(pdfBytes));
            if (string.IsNullOrWhiteSpace(qrCodeText))
                throw new ArgumentException("QR code text cannot be null or empty.", nameof(qrCodeText));

            // 1️⃣ Generate QR code bytes (Works on Linux, Windows, and Mac)
            byte[] qrBytes;
            using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
            {
                QRCodeData qrCodeData = qrGenerator.CreateQrCode(qrCodeText, QRCodeGenerator.ECCLevel.Q);

                // PngByteQRCode generates a PNG byte array WITHOUT System.Drawing
                using (PngByteQRCode qrCode = new PngByteQRCode(qrCodeData))
                {
                    // 20 is the pixel size per module (black square)
                    qrBytes = qrCode.GetGraphic(20);
                }
            }

            // 2️⃣ Process the PDF with iText
            using (MemoryStream inputStream = new MemoryStream(pdfBytes))
            using (MemoryStream outputStream = new MemoryStream())
            {
                PdfReader reader = new PdfReader(inputStream);
                PdfWriter writer = new PdfWriter(outputStream);
                PdfDocument pdfDoc = new PdfDocument(reader, writer);
                Document document = new Document(pdfDoc);

                int totalPages = pdfDoc.GetNumberOfPages();

                for (int i = 1; i <= totalPages; i++)
                {
                    var page = pdfDoc.GetPage(i);
                    var pageSize = page.GetPageSize();

                    // 3️⃣ Create iText Image from the generated PNG bytes
                    Image qrImage = new Image(ImageDataFactory.Create(qrBytes));

                    // 4️⃣ Scale QR code (50x50 pts is roughly 0.7x0.7 inches)
                    qrImage.ScaleToFit(80, 80);

                    // 5️⃣ Calculate Position: Top-Right with 10pt margin
                    float x = pageSize.GetWidth() - qrImage.GetImageScaledWidth() - 10;
                    float y = pageSize.GetHeight() - qrImage.GetImageScaledHeight() - 10;

                    qrImage.SetFixedPosition(i, x, y);

                    // 6️⃣ Add QR code to the document
                    document.Add(qrImage);
                }

                document.Close();
                return outputStream.ToArray();
            }
        }

        //public static byte[] AddQrCodeToPdf(byte[] pdfBytes, string qrCodeText)
        //{

        //        if (pdfBytes == null || pdfBytes.Length == 0)
        //            throw new ArgumentException("Input PDF cannot be null or empty.", nameof(pdfBytes));
        //        if (string.IsNullOrWhiteSpace(qrCodeText))
        //            throw new ArgumentException("QR code text cannot be null or empty.", nameof(qrCodeText));

        //        // 1️⃣ Generate QR code as Bitmap
        //        Bitmap qrBitmap;
        //        using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
        //        {
        //            QRCodeData qrCodeData = qrGenerator.CreateQrCode(qrCodeText, QRCodeGenerator.ECCLevel.Q);
        //            using (QRCode qrCode = new QRCode(qrCodeData))
        //            {
        //                qrBitmap = qrCode.GetGraphic(10); // Smaller pixel size → smaller QR code
        //            }
        //        }

        //        // 2️⃣ Convert Bitmap to byte array
        //        byte[] qrBytes;
        //        using (MemoryStream ms = new MemoryStream())
        //        {
        //            qrBitmap.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
        //            qrBytes = ms.ToArray();
        //        }

        //        // 3️⃣ Open PDF from input byte array
        //        using (MemoryStream inputStream = new MemoryStream(pdfBytes))
        //        using (MemoryStream outputStream = new MemoryStream())
        //        {
        //            PdfReader reader = new PdfReader(inputStream);
        //            PdfWriter writer = new PdfWriter(outputStream);
        //            PdfDocument pdfDoc = new PdfDocument(reader, writer);
        //            Document document = new Document(pdfDoc);

        //            int totalPages = pdfDoc.GetNumberOfPages();

        //            for (int i = 1; i <= totalPages; i++)
        //            {
        //                var page = pdfDoc.GetPage(i);

        //                // 4️⃣ Create iText Image from QR bytes
        //                var qrImage = new iText.Layout.Element.Image(ImageDataFactory.Create(qrBytes));

        //                // 5️⃣ Scale QR code to small dimensions (~50x50 pts)
        //                qrImage.ScaleToFit(50, 50);

        //                // 6️⃣ Position at top-right with small margin
        //                float x = page.GetPageSize().GetWidth() - qrImage.GetImageScaledWidth() - 10;
        //                float y = page.GetPageSize().GetHeight() - qrImage.GetImageScaledHeight() - 10;
        //                qrImage.SetFixedPosition(i, x, y);

        //                // 7️⃣ Add QR code to page
        //                document.Add(qrImage);
        //            }

        //            // 8️⃣ Close document & PDF
        //            document.Close();
        //            pdfDoc.Close();

        //            return outputStream.ToArray();
        //        }
        //    }
    }
}
