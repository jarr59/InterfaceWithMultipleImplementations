using InterfaceWithMultipleImplementations.Models.Banners;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace InterfaceWithMultipleImplementations.Services.Banners
{
    public class ServiceBannersA : IServiceBanners<BannerAccountA>
    {
        public string ExecuteFor()
        {
            return "ForAccountA";
        }

        public async Task<IEnumerable<BannerBaseOutput>> GetBanners()
        {
            var list = new List<BannerAccountA>()
            {
                 new BannerAccountA() { ImageUrl = "example1" },
                 new BannerAccountA() { ImageUrl = "example2" },
            };

            return await Task.FromResult<IEnumerable<BannerBaseOutput>>(list);
        }
    }
}
