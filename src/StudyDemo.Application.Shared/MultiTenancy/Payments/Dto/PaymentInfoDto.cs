using StudyDemo.Editions.Dto;

namespace StudyDemo.MultiTenancy.Payments.Dto
{
    public class PaymentInfoDto
    {
        public EditionSelectDto Edition { get; set; }

        public decimal AdditionalPrice { get; set; }

        public bool IsLessThanMinimumUpgradePaymentAmount()
        {
            return AdditionalPrice < StudyDemoConsts.MinimumUpgradePaymentAmount;
        }
    }
}
