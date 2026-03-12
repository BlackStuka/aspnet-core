using System.Threading.Tasks;
using Abp.Dependency;

namespace StudyDemo.MultiTenancy.Accounting
{
    public interface IInvoiceNumberGenerator : ITransientDependency
    {
        Task<string> GetNewInvoiceNumber();
    }
}