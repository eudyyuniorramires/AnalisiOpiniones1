using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnalisiOpiniones.Domain.Entities.Db
{
    public class Encuesta
    {
        public int IdOpinion { get; set; }
        public string IdCliente { get; set; }  // ✅ string
        public string ClienteEmail { get; set; }   // ✅ string
        public string Reseña { get; set; }
        public int Rating { get; set; }
        public string ProductoId { get; set; }
        public DateTime FechaReseña { get; set; }
        public string Tipo { get; set; }
    }
}
