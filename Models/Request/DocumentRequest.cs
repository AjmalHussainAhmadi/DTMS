namespace TestProject.Models.Request
{
    public class DocumentRequest
    {
        public int Id { get; set; }
        public string DocumentNo { get; set; } = null!;
        public string Title { get; set; } = null!;
        public string? Content { get; set; }
        public string FromOrganization { get; set; } = null!;
        public string ToOrganization { get; set; } = null!;
    }

}

