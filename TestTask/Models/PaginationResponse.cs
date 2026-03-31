namespace TestTask.Models
{
    public class PaginationResponse<T>
    {
        public int Skip { get; set; }
        public int Count { get; set; }
        public List<T> Items { get; set; }
    }
}
