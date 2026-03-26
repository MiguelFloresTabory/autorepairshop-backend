namespace _02_SISTEMA.EntidadesNegocios.Entidades
{
    public class DTO_VehiculoGrabar
    {
        public int CodVehiculo { get; set; }
        public string Placa { get; set; }
        public string Chasis { get; set; }
        public int CodMarca { get; set; }
        public string NroMotor { get; set; }
        public string FechaVctoSoat { get; set; }
        public int NroFlota { get; set; }
        public int CodCliente { get; set; }
        public int CodColor { get; set; }
        public int CodTipoVehiculo { get; set; }


    }

    public class DTO_Vehiculo
    {

        public string Placa { get; set; }
        public string Chasis { get; set; }
        public int CodMarca { get; set; }
        public int CodVehiculo { get; set; }
        public string NroMotor { get; set; }
        public string FechaVctoSoat { get; set; }
        public int NroFlota { get; set; }
        public int CodCliente { get; set; }
        public int CodEstado { get; set; }
        public int CodColor { get; set; }
        public int CodTipoVehiculo { get; set; }
        public string Marca { get; set; }
        public string Tipo { get; set; }
        public string Color { get; set; }
        public string Estado { get; set; }
        public string Cliente { get; set; }
        public string Descripcion { get; set; }
        
        public string ClienteAutoComplete { get; set; }


    }

    public class DTO_VehiculoParamConsulta
    {
        public int CodEstado { get; set; }
        public int CodTipoVehiculo { get; set; }
        public string Descripcion { get; set; }
        public int CodAlmacen { get; set; }
    }

    public class DTO_VehiculoId
    {
        public int CodVehiculo { get; set; }
        public int CodEstado { get; set; }
        public int CodAlmacen { get; set; }
    }
    public class DTO_VehiculoParams
    {
      
        public string Descripcion { get; set; }
    }






}
