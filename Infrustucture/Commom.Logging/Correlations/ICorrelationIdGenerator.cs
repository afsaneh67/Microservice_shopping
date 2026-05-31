using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Commom.Logging.Correlations;
    public interface ICorrelationIdGenerator
    {
    string Get();
    void Set(string correlationId);
    }
