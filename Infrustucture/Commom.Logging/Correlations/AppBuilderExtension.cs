using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;

namespace Commom.Logging.Correlations;
    public static class AppBuilderExtension
    {
    public static IApplicationBuilder AddCorrelationIdMiddleware
        (this IApplicationBuilder app)
    =>app.UseMiddleware<CorrelationMiddleware>();
    
    }

