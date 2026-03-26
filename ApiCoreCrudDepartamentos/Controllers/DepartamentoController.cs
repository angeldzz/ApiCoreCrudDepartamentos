using ApiCoreCrudDepartamentos.Models;
using ApiCoreCrudDepartamentos.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiCoreCrudDepartamentos.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartamentoController : ControllerBase
    {
        private RepositoryDepartamentos repo;
        public DepartamentoController(RepositoryDepartamentos repo)
        {
            this.repo = repo;
        }
        [HttpGet]
        public async Task<ActionResult<List<Departamento>>> GetDepartamentos()
        {
            return await this.repo.GetDepartamentosAsync();
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<Departamento>> FindDepartamento(int id)
        {
            return await this.repo.FindDepartamentosAsync(id);
        }
        //LOS METODOS POR DEFECTO POR EJEMPLO POST, RECIBEN UN OBJETO,
        //SI NECESITAMOS PERSONALIZARLOS NECESITAMOS ROUTING
        //AL IGUAL QUE SOLO PODEMOS TENER UN GET, SOLO PODEMOS TENER UN POST
        [HttpPost]
        public async Task<ActionResult> Post(Departamento departamento)
        {
            await this.repo.CreateDepartamentoAsync
                (departamento.IdDepartamento, departamento.Nombre, departamento.Localidad);
            return Ok();
        }
        [HttpPost]
        [Route("[action]/{id}/{nom}/{loc}")]
        public async Task<ActionResult> CreatePorRuta(int id, string nom, string loc)
        {
            await this.repo.CreateDepartamentoAsync(id, nom, loc);
            return Ok();
        }
        [HttpPut]
        public async Task<ActionResult> Put(Departamento departamento)
        {
            await this.repo.UpdateDepartamentosAsync
                (departamento.IdDepartamento, departamento.Nombre, departamento.Localidad);
            return Ok();
        }
        [HttpPut]
        [Route("[action]/{id}")]
        public async Task<ActionResult> UpdatePorRuta(int id, Departamento departamento)
        {
            await this.repo.UpdateDepartamentosAsync
                (id, departamento.Nombre, departamento.Localidad);
            return Ok();
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            await this.repo.DeleteDepartamentoAsync(id);
            return Ok();
        }
    }
}
