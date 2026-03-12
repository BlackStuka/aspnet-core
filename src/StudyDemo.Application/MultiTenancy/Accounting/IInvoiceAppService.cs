using System.Threading.Tasks;
using Abp.Application.Services.Dto;
using StudyDemo.MultiTenancy.Accounting.Dto;

namespace StudyDemo.MultiTenancy.Accounting
{
    public interface IInvoiceAppService
    {
        Task<InvoiceDto> GetInvoiceInfo(EntityDto<long> input);

        Task CreateInvoice(CreateInvoiceDto input);
    }
}
