
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using AutoMapper;

namespace WebApiSistema.Controllers
{
    public class BaseSolucionController : ControllerBase
    {
        private readonly IConfiguration objConfiguration;
        private readonly IMapper objMapper;

        public BaseSolucionController(IConfiguration objConfiguration, IMapper objMapper)
        {
            this.objConfiguration = objConfiguration;
            this.objMapper = objMapper;
        }

    }
}
