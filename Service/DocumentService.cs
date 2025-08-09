using Microsoft.EntityFrameworkCore;
using TestProject.Data.Context;
using TestProject.Data.Entity;
using TestProject.Models.Request;
using TestProject.Models.Response;

namespace TestProject.Service
{
    public class DocumentService
    {
        private readonly DtmsContext _context;
        private readonly IWebHostEnvironment _env;

        public DocumentService(DtmsContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<DocumentResponse> CreateAsync(DocumentRequest request)
        {
            var doc = new Document
            {
                DocumentNo = request.DocumentNo,
                Title = request.Title,
                Content = request.Content,
                FromOrganization = request.FromOrganization,
                ToOrganization = request.ToOrganization,
                CreatedBy = 1,
                CreatedOn = DateTime.Now
            };

            _context.Documents.Add(doc);
            await _context.SaveChangesAsync();

            return new DocumentResponse
            {
                Id = doc.Id,
                DocumentNo = doc.DocumentNo,
                Title = doc.Title,
                CreatedOn = doc.CreatedOn
            };
        }


        public async Task<List<DocumentListResponse>> GetAllAsync()
        {
            return await _context.Documents
                .OrderByDescending(d => d.CreatedOn)
                .Select(d => new DocumentListResponse
                {
                    Id = d.Id,
                    DocumentNo = d.DocumentNo,
                    Title = d.Title,
                    FromOrganization = d.FromOrganization,
                    ToOrganization = d.ToOrganization,
                    CreatedOn = d.CreatedOn
                })
                .ToListAsync();
        }

        public async Task<DocumentResponse?> GetByIdAsync(int id)
        {
            return await _context.Documents
                .Where(d => d.Id == id)
                .Select(d => new DocumentResponse
                {
                    Id = d.Id,
                    DocumentNo = d.DocumentNo,
                    Title = d.Title,
                    Content = d.Content,
                    FromOrganization = d.FromOrganization,
                    ToOrganization = d.ToOrganization,
                    CreatedOn = d.CreatedOn,
                    CreatedBy = d.CreatedBy
                })
                .FirstOrDefaultAsync();
        }

        public async Task<bool> UpdateAsync(int id, DocumentRequest request)
        {
            var doc = await _context.Documents.FindAsync(id);
            if (doc == null)
                return false;

            doc.DocumentNo = request.DocumentNo;
            doc.Title = request.Title;
            doc.Content = request.Content;
            doc.FromOrganization = request.FromOrganization;
            doc.ToOrganization = request.ToOrganization;
            doc.ModifiedOn = DateTime.Now;
            doc.ModifiedBy = 1;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var doc = await _context.Documents.FindAsync(id);
            if (doc == null)
                return false;

            _context.Documents.Remove(doc);
            await _context.SaveChangesAsync();
            return true;
        }


    }
}
