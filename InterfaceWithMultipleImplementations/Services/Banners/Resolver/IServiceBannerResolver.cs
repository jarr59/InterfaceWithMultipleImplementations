using InterfaceWithMultipleImplementations.Models.Banners;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace InterfaceWithMultipleImplementations.Services.Banners.Resolver
{
    public interface IServiceBannerResolver
    {
        IServiceBanners<BannerBaseOutput> Resolve(string key);
    }
}
