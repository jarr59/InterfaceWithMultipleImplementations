using InterfaceWithMultipleImplementations.Models.Banners;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace InterfaceWithMultipleImplementations.Services.Banners
{
    public class ServiceBannersB : IServiceBanners<BannerAccountB>
    {
        public string ExecuteFor()
        {
            return "ForAccountB";
        }

        public async Task<IEnumerable<BannerBaseOutput>> GetBanners()
        {
            var list = new List<BannerAccountB>()
            {
                 new BannerAccountB() { ImageUrlWithTargetBlank = ("Exampl1", false) },
                 new BannerAccountB() { ImageUrlWithTargetBlank = ("Exampl2", true) },
            };

            return await Task.FromResult<IEnumerable<BannerBaseOutput>>(list);
        }
    }
}
