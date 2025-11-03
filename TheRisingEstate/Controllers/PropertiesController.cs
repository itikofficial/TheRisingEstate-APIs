using Microsoft.AspNetCore.Mvc;
using TheRisingEstate.Data.BOS;
using TheRisingEstate.Repository_Pattern.Interface;
using TheRisingEstate.Repository_Pattern.Repositories;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace TheRisingEstate.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PropertiesController : ControllerBase
    {
        private readonly IProperties _properties ;
        public PropertiesController(IProperties properties)
        {
            _properties = properties;
        }
        // GET: api/<PropertiesController>
        //[HttpGet]
        //public IEnumerable<string> Get()
        //{
        //    return new string[] { "value1", "value2" };
        //}

        //// GET api/<PropertiesController>/5
        //[HttpGet("{id}")]
        //public string Get(int id)
        //{
        //    return "value";
        //}

        //// POST api/<PropertiesController>
        //[HttpPost]
        //public void Post([FromBody] string value)
        //{
        //}

        //// PUT api/<PropertiesController>/5
        //[HttpPut("{id}")]
        //public void Put(int id, [FromBody] string value)
        //{
        //}

        //// DELETE api/<PropertiesController>/5
        //[HttpDelete("{id}")]
        //public void Delete(int id)
        //{
        //}
        [HttpGet("getProperties")]

        public ApiResponse getProperties()
        {
            return _properties.getProperties();
        }
        [HttpGet("getPropertiesbyID")]

        public ApiResponse getPropertiesbyID(int id)
        {
            return _properties.getPropertiesbyID(id);
        }
        [HttpPost("manageProperties")]
        public ApiResponse manageProperties( PropertiesBO obj)
        {
            return _properties.manageProperties( obj);
        }

        [HttpPost("uploadFiles")]
        public ApiResponse uploadFiles(List<IFormFile> files, int propertyID)
        {
            return _properties.uploadFiles(files, propertyID);
        }

        [HttpDelete("DeleteProperty")]
        public ApiResponse DeleteProperty(int id)
        {
            return _properties.DeleteProperty(id);

        }
    }
}
