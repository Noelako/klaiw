namespace bakery.Models
{
    public class Columnfo
    {
        public int ColumnId { get; set; }
        public string Name { get; set; } = "";
        public string Type { get; set; } = "";
        public bool IsPrimaryKey { get; set; }
        public bool IsNullable { get; set; }
    }
}
