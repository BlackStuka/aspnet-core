using System.Threading.Tasks;
using Abp.Application.Services;
using StudyDemo.MultiTenancy.Payments.Dto;
using StudyDemo.MultiTenancy.Payments.Stripe.Dto;

namespace StudyDemo.MultiTenancy.Payments.Stripe
{
    public interface IStripePaymentAppService : IApplicationService
    {
        Task ConfirmPayment(StripeConfirmPaymentInput input);

        StripeConfigurationDto GetConfiguration();

        Task<SubscriptionPaymentDto> GetPaymentAsync(StripeGetPaymentInput input);

        Task<string> CreatePaymentSession(StripeCreatePaymentSessionInput input);
    }
}