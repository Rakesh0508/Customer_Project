    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Pagewith_Ado.net.Models;
    using Pagewith_Ado.net.Repository;

    namespace Pagewith_Ado.net.Controllers
    {
        
        [ApiController]
        [Route("api/customer")]
    public class CustomerApiController : ControllerBase
        {
            private readonly CustomerRepository _repo;

            public CustomerApiController(CustomerRepository repo)
            {
                _repo = repo;
            }

            [HttpPost("save")]
            public IActionResult Save([FromBody] CustomerModel c)
            {
                int status = _repo.InsertCustomer(c);
                return Ok(new { success = status > 0 });
            }


        [HttpGet("get/{id}")]
        public IActionResult GetByRoute(int id)
        {
            return Ok(_repo.GetCustomer(id));
        }

        // GET: /api/customer/get?id=1
        [HttpGet("get")]
        public IActionResult GetByQuery([FromQuery] int id)
        {
            return Ok(_repo.GetCustomer(id));
        }
    }
}

