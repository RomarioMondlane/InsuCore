using iText.Forms;
using iText.Forms.Fields;
using iText.IO.Image;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas;
using iText.Kernel.Pdf.Xobject;
using System;
using static iText.IO.Codec.TiffWriter;

namespace InsuCore.Shared.Utils
{
    public class FillFormUtil
    {



        public static void fillText(IDictionary<string, PdfFormField> fields, string fieldName, string value)
        {

            if (fields.ContainsKey(fieldName) && value!="NA")
            {
                fields[fieldName].SetValue(value);
            }
        }
        public static void fillTableField(IDictionary<string, PdfFormField> fields,
                                          IDictionary<string, string> fieldValues, int position)
        {

            foreach (var item in fieldValues)
            {
                var key = item.Key + $"_{position}";
                if (fields.ContainsKey(key))
                    fields[key].SetValue(item.Value);
            }
        }
        public static void fillImage(IDictionary<string, PdfFormField> fields, string fieldName, string base64Image, PdfDocument pdfDoc)
        {
         

            if (!fields.TryGetValue(fieldName, out var field))
            {
                Console.WriteLine("Field 'client_signature' not found.");
                return;
            }
            
                // Convert base64 to byte array
                byte[] imageBytes = Convert.FromBase64String(base64Image);

                // Create ImageData from byte array
                using var ms = new MemoryStream(imageBytes);
                var image = ImageDataFactory.Create(ms.ToArray());
                var imageXObject = new PdfImageXObject(image);

                var widget = field.GetWidgets()[0];
                var rect = widget.GetRectangle().ToRectangle();

                // Create appearance stream
                var appearance = new PdfFormXObject(rect);
                var canvas = new iText.Kernel.Pdf.Canvas.PdfCanvas(appearance, pdfDoc);

                canvas.AddXObjectFittedIntoRectangle(imageXObject, rect);

                widget.SetNormalAppearance(appearance.GetPdfObject());
            
        }

        public static void fillMultiSelect(IDictionary<string, PdfFormField> fields, string fieldName, string value)
        {

            if (fields.ContainsKey(fieldName + "_" + value))
            {
                fields[fieldName+"_"+value].SetValue("X");
            }
        }
        public static void fillMultiDateField(IDictionary<string, PdfFormField> fields, string fieldName, DateTime dateTime)
        {

            //if (fields.ContainsKey(fieldName))
            //{
                fields[fieldName + "_day"].SetValue(dateTime.Day.ToString());
                fields[fieldName + "_month"].SetValue(dateTime.Month.ToString());
                fields[fieldName + "_year"].SetValue(dateTime.Year.ToString());
            //}
        }

        public static void fillCheckBox(IDictionary<string, PdfFormField> fields, string fieldName, bool value)
        {


            if (value)
            {
                if (fields.ContainsKey(fieldName + "_" + "yes")) { 
                fields[fieldName + "_" + "yes"].SetValue("X");
                }
            }
            else
            {
                if (fields.ContainsKey(fieldName + "_" + "no"))
                {
                    fields[fieldName + "_" + "no"].SetValue("X");
                }
            }
        }
        public static void fillMultiText(IDictionary<string, PdfFormField> fields, string fieldName, string value, int numberFields)
        {
            for (int i = 0; i < value.Length; i++)
            {
                string fieldKey = $"{fieldName}_{i + 1}";
                if (fields.ContainsKey(fieldKey))
                {
                    fields[fieldKey].SetValue(value[i].ToString());
                }
            }
        }
    }
}
