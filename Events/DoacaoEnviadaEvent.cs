using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ong.Shared.Events
{
    public class DoacaoEnviadaEvent
    {
        public Guid IdCampanha { get; set; }
        public decimal ValorDoacao { get; set; }
    }
}