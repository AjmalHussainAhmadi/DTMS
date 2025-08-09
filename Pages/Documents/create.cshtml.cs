using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TestProject.Data.Entity;
using TestProject.Models.Request;
using TestProject.Service;

namespace TestProject.Pages.Documents
{
    public class createModel : PageModel
    {
        private readonly DocumentService _documentService;

        public createModel(DocumentService documentService)
        {
            _documentService = documentService;
        }

        [BindProperty]
        public DocumentRequest Document { get; set; } = new();


        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var result = await _documentService.CreateAsync(Document);

            TempData["SuccessMessage"] = $"Document '{result.DocumentNo}' created successfully!";
            return RedirectToPage("/Documents/Index");
        }



    }
}
