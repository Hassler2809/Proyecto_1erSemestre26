//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using WebAPI.Data.Repository;
//using WebAPI.Model;

//namespace WebAPI.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class AuditoriaController : ControllerBase
//    {
//        AuditoriaRepository _repository = new AuditoriaRepository();

//        [Authorize(Policy = "Admin")]
//        [HttpGet("Auditoria")]
//        public List<Auditoria> GetAuditoria()
//        {
//            var registroAuditoria = _repository.Get();
//            return registroAuditoria;
//        }
//    }
//}
