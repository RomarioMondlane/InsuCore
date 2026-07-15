using InsuCore.Shared.Models;
using Refit;

namespace InsuCore.Application.Interfaces
{
    public interface ISMSApi
    {
        [Post("/sms/send")]
        Task<Refit.ApiResponse<dynamic>> SendSmS(SMSRequest request);

    }
}
