using Core.Models;

namespace WpfClient.DTO
{
    public class PublisherDTO
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public int ChiefEditorId { get; set; }
        public string AuthorIds { get; set; }
        public string PublishedBookIds { get; set; } 

        public PublisherDTO(Publisher publisher)
        {
            Id = publisher.Id;
            Code = publisher.Code;
            Name = publisher.Name; 
            ChiefEditorId = publisher.ChiefEditorId;
            AuthorIds = string.Join(",", publisher.AuthorIds);
            PublishedBookIds = string.Join(",", publisher.PublishedBookIds);
        }
    }
}
