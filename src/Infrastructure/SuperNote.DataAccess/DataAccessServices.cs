using Microsoft.Extensions.DependencyInjection;

namespace SuperNote.DataAccess;

public static class DataAccessServices
{
    public static IServiceCollection AddDataAccessServices(
        this IServiceCollection services)
    {
        //Register domain services here

        return services;
    }
}