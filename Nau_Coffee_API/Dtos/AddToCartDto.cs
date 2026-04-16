namespace Nau_Coffee_API.Dtos
{
    public class AddToCartDto
    {
        public int NguoiDungId { get; set; }
        public int SanPhamId { get; set; }
        public int SizeId { get; set; }
        public int LuongDuongId { get; set; }
        public int? ToppingId { get; set; }
        public int SoLuong { get; set; }
        public int Gia { get; set; }
    }

}
