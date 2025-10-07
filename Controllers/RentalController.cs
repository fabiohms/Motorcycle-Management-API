using Microsoft.AspNetCore.Mvc;
using MotorcycleManagementApi.Application.DTOs.Rentals;
using MotorcycleManagementApi.Application.UseCases;
using MotorcycleManagementApi.Domain.Entities;

namespace MotorcycleManagementApi.Controllers;

[ApiController]
[Route("locacao")]
public class RentalController : ControllerBase
{
    private readonly CreateRental _createRental;
    private readonly CalculateRentalTotal _calculateRentalTotal;

    public RentalController(
        CreateRental createRental,
        CalculateRentalTotal calculateRentalTotal)
    {
        _createRental = createRental;
        _calculateRentalTotal = calculateRentalTotal;
    }

    /// <summary>
    /// Alugar uma moto
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> CreateRental([FromBody] CreateRentalRequest request)
    {
        try
        {
            // Map plano to RentalPlan enum
            var plan = request.plano switch
            {
                7 => RentalPlan.Days7,
                15 => RentalPlan.Days15,
                30 => RentalPlan.Days30,
                45 => RentalPlan.Days45,
                50 => RentalPlan.Days50,
                _ => throw new ArgumentException("Invalid rental plan")
            };

            var rentalId = await _createRental.HandleAsync(
                request.moto_id,
                request.entregador_id,
                plan,
                DateTime.UtcNow);

            var response = new CreateRentalResponse
            {
                identificador = rentalId,
                valor_diaria = RentalPricing.GetDailyPrice(plan),
                entregador_id = request.entregador_id,
                moto_id = request.moto_id,
                data_inicio = DateTime.UtcNow.AddDays(1).Date,
                data_termino = DateTime.UtcNow.AddDays(1).AddDays((int)plan).Date,
                data_previsao_termino = DateTime.UtcNow.AddDays(1).AddDays((int)plan).Date,
                plano = request.plano
            };

            return StatusCode(201, response);
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("not found"))
        {
            return NotFound(new { mensagem = "Recurso não encontrado" });
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("category A"))
        {
            return BadRequest(new { mensagem = "Entregador não habilitado na categoria A" });
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("already rented"))
        {
            return BadRequest(new { mensagem = "Moto não disponível para locação" });
        }
        catch (Exception)
        {
            return BadRequest(new { mensagem = "Dados inválidos" });
        }
    }

    /// <summary>
    /// Informar data de devolução e calcular valor
    /// </summary>
    [HttpPut("{id}/devolucao")]
    public async Task<IActionResult> ReturnRental(string id, [FromBody] ReturnRentalRequest request)
    {
        try
        {
            var total = await _calculateRentalTotal.HandleAsync(id, request.data_devolucao);

            var response = new ReturnRentalResponse
            {
                data_devolucao = request.data_devolucao,
                valor_total = total
            };

            return Ok(response);
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("not found"))
        {
            return NotFound(new { mensagem = "Locação não encontrada" });
        }
        catch (Exception)
        {
            return BadRequest(new { mensagem = "Dados inválidos" });
        }
    }
}