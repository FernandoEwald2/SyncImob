using System.ComponentModel.DataAnnotations;

namespace backend.Models.Requests
{
    public class ImportarUrlRequest
    {
        [Required, Url] public string Url { get; set; } = string.Empty;
    }
}
