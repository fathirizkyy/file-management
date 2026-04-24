using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Backend.DTOs;
using Backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FilesController:ControllerBase
    {
        private readonly FileService _fileService;
        public FilesController(FileService fileService)
        {
            _fileService = fileService;
        }
        [HttpPost("upload")]
         public async Task<IActionResult> Upload([FromForm] FileUploadDto dto)
        {
             try
            {
                var result = await _fileService.UploadFileAsync(dto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        [HttpGet("download/{id}")]
        public async Task<IActionResult>Download(int id)
        {
            try
            {
                var result=await _fileService.DownloadFileAsync(id);
                return File(result.fileBytes, result.contentType, result.fileName);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
        try
        {
        await _fileService.DeleteFileAsync(id);
        return Ok(new { message = "File berhasil dihapus" });
        }
        catch (Exception ex)
        {
        return NotFound(new { message = ex.Message });
        }
    }
    [HttpGet]
public async Task<IActionResult> GetAll(
    [FromQuery] int page = 1,
    [FromQuery] int pageSize = 10,
    [FromQuery] string? search = null)
{
    try
    {
        var result = await _fileService.GetAllFilesAsync(page, pageSize, search);
        return Ok(result);
    }
    catch (Exception ex)
    {
        return BadRequest(new { message = ex.Message });
    }
    }
    }
            }