using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TestProject.Data.Entity;
using TestProject.Models.Response;
using TestProject.Service;

namespace TestProject.Pages.Documents
{
    public class IndexModel : PageModel
    {
        private readonly DocumentService _documentService;
        public IndexModel(DocumentService documentService)
        {
            _documentService = documentService;
        }

        public List<DocumentListResponse> Documents { get; set; } = new();

        public async Task OnGetAsync()
        {
            Documents = await _documentService.GetAllAsync();
        }



    }
}
