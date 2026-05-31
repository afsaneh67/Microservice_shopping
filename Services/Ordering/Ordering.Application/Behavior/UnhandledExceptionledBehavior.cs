using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Ordering.Application.Behavior;
public class UnhandledExceptionledBehavior<TRequest, TResponse>
(ILogger<TRequest> logger) : IPipelineBehavior<TRequest, TResponse>
where TRequest : IRequest<TResponse>
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        try
        {
            return await next(cancellationToken);
        }
        catch (Exception ex) 
        {
            var requestName = typeof(TRequest).Name;
            logger.LogError(ex, $"Unhandled exception occured with trequest Name:{requestName}");
            throw;
        }

    }
}
