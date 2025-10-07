using Microsoft.AspNetCore.Mvc;
using MotorcycleManagementApi.Application.DTOs;
using MotorcycleManagementApi.Application.DTOs.Couriers;
using MotorcycleManagementApi.Application.UseCases;
using MotorcycleManagementApi.Domain.Entities;

namespace MotorcycleManagementApi.Controllers;

[ApiController]
[Route("entregadores")]
public class CourierController : ControllerBase
{
    private readonly RegisterCourier _registerCourier;
    private readonly UpdateCourierCnhImage _updateCourierCnhImage;

    public CourierController(
        RegisterCourier registerCourier,
        UpdateCourierCnhImage updateCourierCnhImage)
    {
        _registerCourier = registerCourier;
        _updateCourierCnhImage = updateCourierCnhImage;
    }

    /// <summary>
    /// Cadastrar entregador
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> CreateCourier([FromBody] CreateCourierRequest request)
    {
        try
        {
            // Map tipo_cnh string to enum
            var cnhType = request.tipo_cnh?.ToUpperInvariant() switch
            {
                "A" => CnhType.A,
                "B" => CnhType.B,
                "A+B" or "AB" => CnhType.AandB,
                _ => throw new ArgumentException("Invalid CNH type")
            };

            var registerRequest = new RegisterCourierRequest(
                request.identificador,
                request.nome,
                request.cnpj,
                request.data_nascimento,
                request.numero_cnh,
                cnhType);

            var courierId = await _registerCourier.HandleAsync(registerRequest);

            // Handle imagem_cnh if provided as base64 string
            if (!string.IsNullOrWhiteSpace(request.imagem_cnh))
            {
                try
                {
                    var imageBytes = Convert.FromBase64String(request.imagem_cnh);
                    using var imageStream = new MemoryStream(imageBytes);
                    await _updateCourierCnhImage.HandleAsync(courierId, "cnh_image.png", imageStream);
                }
                catch (FormatException)
                {
                    // Invalid base64, but don't fail the registration
                }
            }

            var response = new CreateCourierResponse
            {
                identificador = courierId,
                nome = request.nome,
                cnpj = request.cnpj,
                data_nascimento = request.data_nascimento,
                numero_cnh = request.numero_cnh,
                tipo_cnh = request.tipo_cnh
            };

            return StatusCode(201, response);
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
    /// Enviar foto da CNH
    /// </summary>
    [HttpPost("{id}/cnh")]
    public async Task<IActionResult> UploadCnhImage(string id, [FromBody] UpdateCnhImageApiRequest request)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.imagem_cnh))
                return BadRequest(new { mensagem = "Imagem é obrigatória" });

            // Validate base64 format and convert to stream
            byte[] imageBytes;
            try
            {
                imageBytes = Convert.FromBase64String(request.imagem_cnh);
            }
            catch (FormatException)
            {
                return BadRequest(new { mensagem = "Formato de imagem inválido. Use base64." });
            }

            // Validate image format by checking magic bytes (basic validation)
            if (!IsValidImageFormat(imageBytes))
                return BadRequest(new { mensagem = "Formato de imagem inválido. Use PNG ou BMP." });

            using var imageStream = new MemoryStream(imageBytes);
            var fileName = $"cnh_image_{DateTime.UtcNow:yyyyMMdd_HHmmss}.png";
            await _updateCourierCnhImage.HandleAsync(id, fileName, imageStream);

            return Ok(new { mensagem = "Imagem da CNH enviada com sucesso" });
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("not found"))
        {
            return NotFound(new { mensagem = "Entregador não encontrado" });
        }
        catch (Exception)
        {
            return BadRequest(new { mensagem = "Dados inválidos" });
        }
    }

    private static bool IsValidImageFormat(byte[] imageBytes)
    {
        if (imageBytes.Length < 8) return false;

        // Check for PNG signature (89 50 4E 47 0D 0A 1A 0A)
        if (imageBytes.Length >= 8 && 
            imageBytes[0] == 0x89 && imageBytes[1] == 0x50 && 
            imageBytes[2] == 0x4E && imageBytes[3] == 0x47 &&
            imageBytes[4] == 0x0D && imageBytes[5] == 0x0A && 
            imageBytes[6] == 0x1A && imageBytes[7] == 0x0A)
        {
            return true;
        }

        // Check for BMP signature (42 4D)
        if (imageBytes.Length >= 2 && 
            imageBytes[0] == 0x42 && imageBytes[1] == 0x4D)
        {
            return true;
        }

        return false;
    }
}