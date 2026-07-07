namespace UdemyCarBook.WebUI.Dtos
{
    // GET api/Cars/GetCarWithBrand sonucuna karşılık gelir
    public class CarDto
    {
        public int CarID { get; set; }
        public int BrandID { get; set; }
        public string BrandName { get; set; }
        public string Model { get; set; }
        public string CoverImageUrl { get; set; }
        public string Transmission { get; set; }
        public string Fuel { get; set; }
        public string BigImageUrl { get; set; }
        public int Km { get; set; }
        public byte Seat { get; set; }
        public byte Luggage { get; set; }
    }
}
