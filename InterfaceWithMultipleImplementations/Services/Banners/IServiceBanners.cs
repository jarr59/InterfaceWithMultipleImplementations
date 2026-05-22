using InterfaceWithMultipleImplementations.Models.Banners;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace InterfaceWithMultipleImplementations.Services.Banners
{
    // out TBannerOutput = covariante: permite tratar IServiceBanners<BannerAccountA>
    // como IServiceBanners<BannerBaseOutput>, siempre que T solo aparezca en salidas.
    public interface IServiceBanners<out TBannerOutput> where TBannerOutput : BannerBaseOutput
    {
        string ExecuteFor();

        // IEnumerable es covariante (a diferencia de List), necesario para que
        // el cast a IServiceBanners<BannerBaseOutput> funcione en el resolver.
        Task<IEnumerable<BannerBaseOutput>> GetBanners();
    }
}
