using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TestProject.Models.Response;
using TestProject.Service;

namespace TestProject.Pages.Documents
{
    public class DetailsModel : PageModel
    {
        private readonly DocumentService _documentService;

        public DetailsModel(DocumentService documentService)
        {
            _documentService = documentService;
        }

        public DocumentResponse Document { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
           var doc = await _documentService.GetByIdAsync(id);
            if (doc == null)
            {
                return NotFound();
            }

            Document = doc;
            return Page();
        }

    }
}
