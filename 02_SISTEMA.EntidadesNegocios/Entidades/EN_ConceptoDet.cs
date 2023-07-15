using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02_SISTEMA.EntidadesNegocios.Entidades
{
    public class EN_ConceptoDet
    {
        public int CodConceptoDet { get; set; }
        public int CodPrincipal { get; set; }
        public int CodConcepto { get; set; }
        public string DscAbvConcepto { get; set; }
        public string AbvConcepto { get; set; }
        public int Estado { get; set; }
        public int Orden { get; set; }
    }



}
