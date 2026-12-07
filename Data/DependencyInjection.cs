using Data.Persistencia;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Microsoft.Extensions.DependencyInjection;
public static class DependencyInjection
{
    public static IServiceCollection AddDataService(this IServiceCollection services)
    {
        services.AddScoped<Conexion>();
        return services;
    }
}
