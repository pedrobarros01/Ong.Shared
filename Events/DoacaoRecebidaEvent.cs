using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ong.Shared.Events
{
    public class DoacaoRecebidaEvent
    {
        public Guid CampanhaId { get; set; }
        public decimal ValorDoacao { get; set; }
        public Guid IdUsuario { get; set; }
    }
}