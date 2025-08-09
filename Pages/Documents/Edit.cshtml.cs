using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TestProject.Models.Request;
using TestProject.Service;

namespace TestProject.Pages.Documents
{
    public class EditModel : PageModel
    {
        private readonly DocumentService _documentService;

        public EditModel(DocumentService documentService)
        {
            _documentService = documentService;
        }

        [BindProperty]
        public DocumentRequest Document { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var doc = await _documentService.GetByIdAsync(id);
            if (doc == null)
                return NotFound();

            Document = new DocumentRequest
            {
                Id = doc.Id,
                DocumentNo = doc.DocumentNo,
                Title = doc.Title,
                Content = doc.Content,
                FromOrganization = doc.FromOrganization,
                ToOrganization = doc.ToOrganization
            };
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            if (!ModelState.IsValid)
                return Page();

            var updated = await _documentService.UpdateAsync(id, Document);
            if (!updated)
                return NotFound();

            TempData["SuccessMessage"] = "Document updated successfully.";
            return RedirectToPage("/Documents/Index");
        }
    }
}
