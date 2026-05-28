using Domain.Dtos.Requests;
using Domain.Helpers;
using Domain.Services;
using Microsoft.AspNetCore.Mvc;

namespace Service.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class DocumentsController : ControllerBase
{
    private readonly IDocumentService _documentService;
    private readonly ILogger<DocumentsController> _logger;

    public DocumentsController(IDocumentService documentService, ILogger<DocumentsController> logger)
    {
        _documentService = documentService;
        _logger = logger;
    }

    [HttpGet("list")]
    public async Task<ApiResponse> GetList()
    {
        var data = await _documentService.ListAsync();
        return new ApiResponse(true, StatusCodes.Status200OK, data);
    }

    [HttpPut("approve")]
    public async Task<ApiResponse> Approve(ApproveDocumentRequestDto request)
    {
        try
        {
            var result = await _documentService.ApproveAsync(request);
            return new ApiResponse(true, StatusCodes.Status200OK, result);
        }
        catch (Exception ex)
        {
            return new ApiResponse(false, StatusCodes.Status400BadRequest, ex.Message);
        }
    }

    [HttpPut("reject")]
    public async Task<ApiResponse> Reject(RejectDocumentRequestDto request)
    {
        try
        {
            var result = await _documentService.RejectAsync(request);
            return new ApiResponse(true, StatusCodes.Status200OK, result);
        }
        catch (Exception ex)
        {
            return new ApiResponse(false, StatusCodes.Status400BadRequest, ex.Message);
        }
    }
}

