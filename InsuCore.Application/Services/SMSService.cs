using InsuCore.Application.Interfaces;
using InsuCore.Shared.Models;
using InsuCore.Shared.Utils;
using Refit;

namespace InsuCore.Application.Services
{
    public class SMSService
    {
        private readonly string _smsApi = AppSettingsUtil.GetAppSetting("SMSApi");



        public void SendSms(SMSRequest request)
        {
            var api = RestService.For<ISMSApi>(_smsApi);

          var res=  api.SendSmS(request).Result;
            //Console.WriteLine(res);
        }


    }
}
