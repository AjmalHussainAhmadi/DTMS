namespace TestProject.Models.Response
{
    public class DocumentResponse
    {
        public int Id { get; set; }
        public string DocumentNo { get; set; } = null!;
        public string Title { get; set; } = null!;
        public string Content { get; set; } = null!;

        public string FromOrganization { get; set; } = null!;
        public string ToOrganization { get; set; } = null!;
        public int CreatedBy { get; set; }
        public DateTime CreateOn { get; set; }

        public DateTime CreatedOn { get; set; }
    }
}
