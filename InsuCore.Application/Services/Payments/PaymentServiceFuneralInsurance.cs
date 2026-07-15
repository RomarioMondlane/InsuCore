 
using InsuCore.Domain.Entities.PaymentConfig; 
using InsuCore.Shared.Models;
using InsuCore.Shared.Utils; 

namespace InsuCore.Application.Services.Payments
{ 
    public partial class PaymentService
    {



        //public void OnFuneralInsurancePaymentSucceeded(FuneralInsurance fInsurance, Payment payment)
        //{

            
        //         var rcCertificateTemp = _appConfigurationRepository.GetAppConfiguration("FIC");
        //    var file = Path.Combine(
        //                             rcCertificateTemp.FilePath ?? string.Empty,
        //                             $"{rcCertificateTemp.FileName}{rcCertificateTemp.FileExtension}"
        //                             );


        //    string _docMetaUrl = AppSettingsUtil.GetAppSetting("DocMetaUrl");
        //    var key = Guid.NewGuid();
        //   // var qrCodeText = $"{_docMetaUrl}{key}";
        //    var funeralCoversRules = _funeralInsuranceCoverageRuleRepository
        //                                                                    .GetFuneralInsuranceCoverageRules();

        //    var funeralPackage = _funeralInsurancePackagePremiumRepository.GetFuneralInsurancePackagePremium(fInsurance.FuneralInsurancePackageTypeId);
        //    //var qrCocde = QrCodeUtil.GenerateQrCode(qrCodeText);
        //    //fInsurance.FuneralInsurancePackageType.A
        //    var certificatePdfByteArray =  FuneralCertificateFormHelper.FillFuneralInsuranceCertificate(funeralCoversRules,fInsurance, (double)funeralPackage.InsuredCapital, file);

        //    var funeralMData = new FuneralDocumentMetadata
        //    {
        //        Data = certificatePdfByteArray,
        //        DocumentTypeId = 25,
        //        FuneralInsuranceId = fInsurance.Id,
        //        Key = key
        //    };

        //    _ = _funeralDocumentMetadataRepository.Save(funeralMData);
        //    _ = _funeralInsuranceRepository.UpdateFuneralInsuranceStatus(fInsurance.Id, InsuranceStatus.Active);
        //    Task.Run(() =>
        //    {
        //        try
        //        {
        //            var smsText =
        //                $"Prezado(a) {fInsurance.FuneralInsuranceClient.FullName}, " +
        //                $"o seu Seguro Funeral foi confirmado com sucesso. " +
        //                $"Vigencia: {fInsurance.PolicyIssueDate:dd/MM/yyyy} - {fInsurance.PolicyExpiryDate:dd/MM/yyyy}. " +
        //                $"info contacte: 855200181.";

        //            new SMSService().SendSms(new SMSRequest
        //            {
        //                Message = StringUtil.RemoveDiacritics(smsText),
        //                Phone = fInsurance.FuneralInsuranceClient.Contact
        //            });
        //        }
        //        catch (Exception ex)
        //        {
        //            _logRepository.Save(
        //                $"SMS send failure: {ex}",
        //                "PaymentService");
        //        }
        //    });
        //    Task.Run(() =>
        //    {
        //        try
        //        {
        //            List<string> recipients = new List<string>
        //{
        //    fInsurance.FuneralInsuranceClient.Email
        //};

        //            EmailUtil.Send(
        //                recipients,
        //                $@"Prezado(a),<br><br>
        //    {fInsurance.FuneralInsuranceClient.FullName},<br><br>
        //    Encontra-se em anexo o Certificado de Seguro Funeral.<br><br>
        //    Melhores cumprimentos.",
        //                "Certificado de Seguro Funeral",
        //                new List<(byte[], string, string)>
        //                {
        //        (
        //            certificatePdfByteArray,
        //            $"{fInsurance.FuneralInsuranceClient.FullName}.pdf",
        //            "application/pdf"
        //        )
        //                }
        //            );
        //        }
        //        catch (Exception ex)
        //        {
        //            _logRepository.Save($"Email send failure: {ex}", "FuneralInsuranceService");
        //        }
        //    });



        //}
    }
}
