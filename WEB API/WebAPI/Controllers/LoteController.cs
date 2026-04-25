//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using WebAPI.Data.Repository;
//using WebAPI.Model;

//namespace WebAPI.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class LoteController : ControllerBase
//    {
//        LoteRepository repository = new LoteRepository();


//        [Authorize(Roles = "Admin,Vendedor")]
//        [HttpGet("Get")]
//        public List<Lote> GetLote()
//        {
//            var Lote = repository.GetAllLote();
//            return Lote;
//        }


//        [Authorize(Policy = "Admin")]
//        [HttpPost("Insert")]
//        public bool InsertLote(Lote lote)
//        {
//            var result = repository.Insert(lote);
//            return result;

//        }


//        [Authorize(Policy = "Admin")]
//        [HttpDelete("DeleteById")]
//        public bool DeleteById(int id)
//        {
//            var result = repository.DeleteById(id);
//            return result;
//        }
//    }
//}
