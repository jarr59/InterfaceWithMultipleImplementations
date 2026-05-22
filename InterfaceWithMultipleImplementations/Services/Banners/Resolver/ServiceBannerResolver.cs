using InterfaceWithMultipleImplementations.Models.Banners;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace InterfaceWithMultipleImplementations.Services.Banners.Resolver
{
    public class ServiceBannerResolver : IServiceBannerResolver
    {
        private readonly IServiceProvider _serviceProvider;

        public ServiceBannerResolver(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public IServiceBanners<BannerBaseOutput> Resolve(string key)
        {
            // El cast funciona porque IServiceBanners<out T> es covariante:
            // IServiceBanners<BannerAccountA> es asignable a IServiceBanners<BannerBaseOutput>.
            return key switch
            {
                "ForAccountA" => (IServiceBanners<BannerBaseOutput>)_serviceProvider
                                    .GetRequiredService(typeof(IServiceBanners<BannerAccountA>)),
                "ForAccountB" => (IServiceBanners<BannerBaseOutput>)_serviceProvider
                                    .GetRequiredService(typeof(IServiceBanners<BannerAccountB>)),
                _ => throw new InvalidOperationException($"No hay banner registrado para la clave '{key}'.")
            };
        }
    }
}
