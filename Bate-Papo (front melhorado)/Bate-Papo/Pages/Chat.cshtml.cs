using Bate_Papo.Hubs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.SignalR;

namespace Bate_Papo.Pages
{
    public class ChatModel : PageModel
    {
        private readonly IHubContext<ChatHub> _hubContext;
        private readonly IWebHostEnvironment _environment;

        public string UserName { get; set; }

        public ChatModel(IHubContext<ChatHub> hubContext, IWebHostEnvironment environment)
        {
            _hubContext = hubContext;
            _environment = environment;
        }

        public void OnGet()
        {
            UserName = HttpContext.Session.GetString("UserName");
            if (string.IsNullOrEmpty(UserName))
            {
                Response.Redirect("/Login");
            }
        }
        

        [ValidateAntiForgeryToken]  // Garante validação do token
        public async Task<IActionResult> OnPostUpload(IFormFile file)
        {
            Console.WriteLine("OnPostUpload chamado");
            if (file != null && file.Length > 0)
            {
                Console.WriteLine($"Arquivo: {file.FileName}, Tamanho: {file.Length}, Tipo: {file.ContentType}");
                var validTypes = new[] { "image/jpeg", "image/png", "image/gif", "video/mp4", "video/webm" };
                if (!validTypes.Contains(file.ContentType))
                {
                    Console.WriteLine("Tipo de arquivo inválido");
                    return BadRequest("Tipo de arquivo inválido. Use JPG, PNG, GIF, MP4 ou WebM.");  // Retorna 400 com mensagem
                }

                if (file.Length > 50 * 1024 * 1024)
                {
                    Console.WriteLine("Arquivo muito grande");
                    return BadRequest("Arquivo muito grande. Máximo 50MB.");  // Retorna 400 com mensagem
                }

                var uploadsFolder = Path.Combine(_environment.WebRootPath, "Uploads");
                if (!Directory.Exists(uploadsFolder))
                {
                    Console.WriteLine("Criando pasta Uploads");
                    Directory.CreateDirectory(uploadsFolder);
                }

                var uniqueFileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);
                Console.WriteLine($"Salvando arquivo em: {filePath}");
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                var mediaUrl = $"/Uploads/{uniqueFileName}";
                Console.WriteLine($"Upload concluído: {mediaUrl}");
                return new JsonResult(new { success = true, mediaUrl });
            }

            Console.WriteLine("Nenhum arquivo recebido");
            return BadRequest("Nenhum arquivo selecionado.");  // Retorna 400 com mensagem
        } 
    }
}