using Microsoft.AspNetCore.Mvc;
using AuraCast.Application.Interfaces;
using AutoMapper;
using AuraCast.Application.DTOs;

namespace AuraCast.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PrevisaoController : ControllerBase
    {
        private readonly IPrevisaoManager _manager;
        private readonly IMapper _mapper;

        public PrevisaoController(IPrevisaoManager manager, IMapper mapper)
        {
            _manager = manager;
            _mapper = mapper;
        }

        [HttpGet("{cidade}")]
        public async Task<IActionResult> Get(string cidade)
        {
            try
            {
                var previsaoBruta = await _manager.BuscarPrevisaoComCacheAsync(cidade);
                var previsaoProntaParaCliente = _mapper.Map<PrevisaoDTO>(previsaoBruta);
                
                return Ok(previsaoProntaParaCliente);
            }
            catch (Exception ex)
            {
                return BadRequest($"Erro ao buscar previsão: {ex.Message}");
            }
        }
    }
}