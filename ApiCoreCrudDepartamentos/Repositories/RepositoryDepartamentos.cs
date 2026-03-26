using ApiCoreCrudDepartamentos.Data;
using ApiCoreCrudDepartamentos.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiCoreCrudDepartamentos.Repositories
{
    public class RepositoryDepartamentos
    {
        private HospitalContext context;
        public RepositoryDepartamentos(HospitalContext context)
        {
            this.context = context;
        }
        public async Task<List<Departamento>> GetDepartamentosAsync()
        {
            return await context.Departamentos.ToListAsync();
        }
        public async Task<Departamento> FindDepartamentosAsync(int idDepartamento)
        {
            return await this.context.Departamentos.FirstOrDefaultAsync(x => x.IdDepartamento == idDepartamento);
        }
        public async Task CreateDepartamentoAsync(int id, string nombre, string loc)
        {
            Departamento departamento = new Departamento();
            departamento.IdDepartamento = id;
            departamento.Nombre = nombre;
            departamento.Localidad = loc;
            await this.context.Departamentos.AddAsync(departamento);
            await this.context.SaveChangesAsync();
        }
        public async Task UpdateDepartamentosAsync(int id, string nombre, string loc)
        {
            Departamento departamento = await this.FindDepartamentosAsync(id);
            departamento.Nombre = nombre;
            departamento.Localidad = loc;
            await this.context.SaveChangesAsync();
        }
        public async Task DeleteDepartamentoAsync(int id)
        {
            Departamento departamento = await this.FindDepartamentosAsync(id);
            this.context.Departamentos.Remove(departamento);
            await this.context.SaveChangesAsync();
        }
    }
}
