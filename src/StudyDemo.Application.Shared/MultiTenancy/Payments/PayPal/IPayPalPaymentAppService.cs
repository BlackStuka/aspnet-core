using System.Threading.Tasks;
using Abp.Application.Services;
using StudyDemo.MultiTenancy.Payments.PayPal.Dto;

namespace StudyDemo.MultiTenancy.Payments.PayPal
{
    public interface IPayPalPaymentAppService : IApplicationService
    {
        Task ConfirmPayment(long paymentId, string paypalOrderId);

        PayPalConfigurationDto GetConfiguration();
    }
}
