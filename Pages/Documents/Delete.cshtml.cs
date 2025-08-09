using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TestProject.Models.Response;
using TestProject.Service;

namespace TestProject.Pages.Documents
{
    public class DeleteModel : PageModel
    {
        private readonly DocumentService _documentService;

        public DeleteModel(DocumentService documentService)
        {
            _documentService = documentService;
        }

        public DocumentResponse Document { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var doc = await _documentService.GetByIdAsync(id);
            if (doc == null)
                return NotFound();

            Document = doc;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var deleted = await _documentService.DeleteAsync(id);
            if (!deleted)
                return NotFound();

            TempData["SuccessMessage"] = "Document deleted successfully.";
            return RedirectToPage("/Documents/Index");
        }
    }
}

