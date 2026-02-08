using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore; 
using backendtest.Models;

namespace backendtest.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class PokemonController : ControllerBase{
        private readonly belajarDbContext _context;
        
        public PokemonController(belajarDbContext context){
            _context = context;
        }

        [HttpGet("GetPokemon")]
        public async Task<IActionResult> GetPokemon()
        {
            var result = await _context.Pokemon.Select(options => new Pokemon{
                Id = options.Id,
                Name = options.Name,
                Type = options.Type,
                
            }). ToListAsync();

            return Ok(result);
        }

        [HttpPost("CreatePokemon")]
        public async Task<IActionResult> CreatePokemon([FromBody] Pokemon pokemon)
        {
            _context.Pokemon.Add(pokemon);
            await _context.SaveChangesAsync();

            return Ok(pokemon);
        }

        [HttpPut("EditPokemon")]
        public async Task<IActionResult> EditPokemon([FromBody] Pokemon pokemon){
            var rows = await _context.Pokemon.Where(options => options.Id == pokemon.Id)
                .ExecuteUpdateAsync(setters => setters
                .SetProperty(p => p.Name, pokemon.Name)
                .SetProperty(p => p.Type, pokemon.Type));

            return Ok(pokemon);
        }

        [HttpDelete("DeletePokemon")]
        public async Task<IActionResult> DeletePokemon(int pokemonId){
            await _context.Pokemon.Where(options => options.Id == pokemonId).ExecuteDeleteAsync();

            return Ok(true);
        }
    }

    
}