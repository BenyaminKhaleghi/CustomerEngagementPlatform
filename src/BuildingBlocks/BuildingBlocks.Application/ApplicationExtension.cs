using Microsoft.Extensions.DependencyInjection;
using MediatR;

namespace BuildingBlocks.Application
{
    public static class ApplicationExtension
    {
        public static IServiceCollection AddBuildingBlockApplicationExtension(this IServiceCollection services)
        {

            return services;
        }
    }
}
