using Microsoft.AspNetCore.Mvc;
using TheRisingEstate.Repository_Pattern.Interface;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace TheRisingEstate.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Property_TypesController : ControllerBase
    {
        private readonly IProperty_types _propertyTypeRepo;

        public Property_TypesController(IProperty_types propertyTypeRepo)
        {
            _propertyTypeRepo = propertyTypeRepo;
        }
        // GET: api/<Property_TypesController>
        [HttpGet]
        public ApiResponse GetPropertyTypes()
        {
            return _propertyTypeRepo.GetPropertyTypes();
        }

        // GET api/<Property_TypesController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<Property_TypesController>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<Property_TypesController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<Property_TypesController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
