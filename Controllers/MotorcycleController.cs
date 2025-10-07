using Microsoft.AspNetCore.Mvc;
using MotorcycleManagementApi.Application.DTOs;
using MotorcycleManagementApi.Application.DTOs.Motorcycles;
using MotorcycleManagementApi.Application.UseCases;

namespace MotorcycleManagementApi.Controllers;

[ApiController]
[Route("motos")]
public class MotorcycleController : ControllerBase
{
    private readonly RegisterMotorcycle _registerMotorcycle;
    private readonly QueryMotorcycles _queryMotorcycles;
    private readonly ChangeMotorcyclePlate _changeMotorcyclePlate;
    private readonly RemoveMotorcycle _removeMotorcycle;

    public MotorcycleController(
        RegisterMotorcycle registerMotorcycle,
        QueryMotorcycles queryMotorcycles,
        ChangeMotorcyclePlate changeMotorcyclePlate,
        RemoveMotorcycle removeMotorcycle)
    {
        _registerMotorcycle = registerMotorcycle;
        _queryMotorcycles = queryMotorcycles;
        _changeMotorcyclePlate = changeMotorcyclePlate;
        _removeMotorcycle = removeMotorcycle;
    }

    /// <summary>
    /// Cadastrar uma nova moto
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> CreateMotorcycle([FromBody] CreateMotorcycleRequest request)
    {
        try
        {
            var registerRequest = new RegisterMotorcycleRequest(
                request.identificador,
                request.ano,
                request.modelo,
                request.placa);

            var response = await _registerMotorcycle.HandleAsync(registerRequest);
            
            var result = new CreateMotorcycleResponse
            {
                identificador = response.Id,
                ano = response.Year,
                modelo = response.Model,
                placa = response.Plate
            };

            return StatusCode(201, result);
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("already exists"))
        {
            return BadRequest(new { mensagem = "Dados inválidos" });
        }
        catch (Exception)
        {
            return BadRequest(new { mensagem = "Dados inválidos" });
        }
    }

    /// <summary>
    /// Consultar motos existentes
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetMotorcycles([FromQuery] string? placa)
    {
        try
        {
            var motorcycles = await _queryMotorcycles.HandleAsync(placa);
            var response = motorcycles.Select(m => new MotorcycleDto
            {
                identificador = m.Id,
                ano = m.Year,
                modelo = m.Model,
                placa = m.Plate
            }).ToList();

            return Ok(response);
        }
        catch (Exception)
        {
            return StatusCode(500, new { mensagem = "Erro interno" });
        }
    }

    /// <summary>
    /// Modificar a placa de uma moto
    /// </summary>
    [HttpPut("{id}/placa")]
    public async Task<IActionResult> UpdateMotorcyclePlate(string id, [FromBody] UpdatePlateRequest request)
    {
        try
        {
            await _changeMotorcyclePlate.HandleAsync(id, request.placa);
            return Ok(new { mensagem = "Placa modificada com sucesso" });
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("not found"))
        {
            return NotFound(new { mensagem = "Moto não encontrada" });
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("already exists"))
        {
            return BadRequest(new { mensagem = "Dados inválidos" });
        }
        catch (Exception)
        {
            return BadRequest(new { mensagem = "Dados inválidos" });
        }
    }

    /// <summary>
    /// Remover uma moto
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMotorcycle(string id)
    {
        try
        {
            await _removeMotorcycle.HandleAsync(id);
            return Ok(new { mensagem = "Moto removida com sucesso" });
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("rentals"))
        {
            return BadRequest(new { mensagem = "Moto possui locações" });
        }
        catch (Exception)
        {
            return BadRequest(new { mensagem = "Dados inválidos" });
        }
    }
}