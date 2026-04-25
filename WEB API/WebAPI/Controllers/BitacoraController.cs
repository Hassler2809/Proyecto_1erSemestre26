//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using WebAPI.Data.Repository;
//using WebAPI.Model;

//namespace WebAPI.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class BitacoraController : ControllerBase
//    {
//        BitacoraRepository _repository = new BitacoraRepository();

//        [Authorize(Policy = "Admin")]
//        [HttpGet("Get")]
//        public List<Bitacora> GetBitacora()
//        {
//            var Bitacora = _repository.Get();
//            return Bitacora;
//        }
//    }
//}
