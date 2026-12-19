using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BogusSeeder.Data.DTOs
{
    public class CategoriaPreviewDto
    {
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public bool Activa { get; set; }
        public int Cantidad { get; set; }
        public string Locale { get; set; }
    }
}
