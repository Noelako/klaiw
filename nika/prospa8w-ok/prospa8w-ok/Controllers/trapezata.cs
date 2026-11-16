
namespace HelpAPI.Models
{
    public class Trapezata
    {
        public string Table { get; set; } = "";

        public int TotalRows { get; set; }

        public List<Dictionary<string, object?>> Data { get; set; }
            = new();
    }
}
