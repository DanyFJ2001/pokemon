namespace WebApplication1.Models
{
    public class Product
    {
        private int _id;

        public int Id
        {
            get
            {
                if (_id > 0) return _id;

                if (string.IsNullOrEmpty(Url)) return 0;
                var segments = Url.TrimEnd('/').Split('/');
                return int.TryParse(segments.LastOrDefault(), out var id) ? id : 0;
            }
            set { _id = value; }
        }

        public string Name { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public int Height { get; set; }
        public int Weight { get; set; }
    }

    public class PokemonResponse
    {
        public int Count { get; set; }
        public string Next { get; set; } = string.Empty;
        public string Previous { get; set; } = string.Empty;
        public List<Product> Results { get; set; } = new List<Product>();
    }
}