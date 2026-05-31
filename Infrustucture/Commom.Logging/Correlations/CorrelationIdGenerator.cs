using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace Commom.Logging.Correlations;
public class CorrelationIdGenerator (IHttpContextAccessor accessor): ICorrelationIdGenerator
{
    private static readonly string HeaderName = CorrelationCommon.CorrelationIdHeader;
    private string? _cashedCorrelationId;
  
    public void Set(string correlationId)
    {
        _cashedCorrelationId = correlationId;
        if (accessor.HttpContext!=null)
        {
            accessor.HttpContext.Request.Headers[HeaderName] = _cashedCorrelationId;
        }
    }
    public string Get()
    {
       //Exist
       if(_cashedCorrelationId!=null)
            return _cashedCorrelationId;
        var context = accessor.HttpContext;
        if(context!=null && context.Request.Headers.TryGetValue(HeaderName,out var correlationId))
        {
            _cashedCorrelationId=correlationId;
            return _cashedCorrelationId;
        }

        //NEW
        _cashedCorrelationId=Guid.NewGuid().ToString();
        if (context != null)
            context.Request.Headers[HeaderName] = _cashedCorrelationId;
        return _cashedCorrelationId;
    }

}
