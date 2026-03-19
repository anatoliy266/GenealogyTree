using GenealogyTree.DTO;
using GenealogyTree.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GenealogyTree.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class GenealogyController : ControllerBase
    {
        private readonly GenealogyDBRepositoryService _service;
        public GenealogyController(GenealogyDBRepositoryService service)
        {
            _service = service;
        }

        [HttpGet]
        public int AddPerson([FromQuery] PersonDTO person)
        {
            return _service.CreatePersonData(person);
        }

        [HttpDelete]
        public void DeletePerson([FromQuery] int id)
        {
            _service.DeletePersonData(id);
        }

        [HttpGet]
        public List<PersonDTO> GetAllPersons()
        {
            return _service.ReadAllPersonData();
        }

        [HttpGet]
        public int UpdatePerson([FromQuery]int id, [FromQuery] PersonDTO person)
        {
            return _service.UpdatePersonData(person, id);
        }
    }
}
