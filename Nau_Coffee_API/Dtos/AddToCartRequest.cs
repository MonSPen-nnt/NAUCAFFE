namespace Nau_Coffee_API.Dtos
{
    public class AddToCartRequest
    {
        public int NguoiDungId { get; set; }
        public int SanPhamId { get; set; }
        public int SizeId { get; set; }
        public int LuongDuongId { get; set; }
        public List<int> ToppingIds { get; set; } = new();
        public int SoLuong { get; set; }
    }

}
