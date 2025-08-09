namespace TestProject.Models.Response
{
    public class DocumentListResponse
    {
        public int Id { get; set; }
        public string DocumentNo { get; set; } = null!;
        public string Title { get; set; } = null!;
        public string FromOrganization { get; set; } = null!;
        public string ToOrganization { get; set; } = null!;
        public DateTime CreatedOn { get; set; }
    }
}
