import 'package:flutter/material.dart';
import 'package:flutter_application_giaodien_nau/screens/cart.dart';
import 'package:flutter_application_giaodien_nau/screens/homescreen.dart';
import 'package:flutter_application_giaodien_nau/screens/lich_su_don_hang_screen.dart';
import 'package:flutter_application_giaodien_nau/screens/store.dart';


class Info extends StatefulWidget {
  const Info({super.key});

  @override
  State<Info> createState() => _InfoState();
}

class _InfoState extends State<Info> {
      int _selectedIndex = 4; // Biến theo dõi tab đang chọn

  @override
void _onItemTapped(int index) {
    if (index == _selectedIndex) return; // Đang ở tab đó thì không làm gì

    setState(() {
      _selectedIndex = index;
    });

  switch (index) {
  case 0:
    Navigator.pushReplacement(
      context,
      MaterialPageRoute(builder: (context) => MyHomePage(userData: {},)),
    );
    break;
  case 1:
    Navigator.pushReplacement(
      context,
      MaterialPageRoute(builder: (context) => CartScreen()),
    );
    break;
  case 2:
    // TODO: Thêm màn hình QR Code nếu có
    break;
  case 3:
  Navigator.pushReplacement(
      context,
      MaterialPageRoute(builder: (context) => StoreScreen()),
    );    break;
  case 4:
    // Đã ở Info rồi, không cần điều hướng
    break;
}

  }
// Hàm xử lý sự kiện khi bấm vào từng mục

  Widget build(BuildContext context) {
    return  Scaffold(
        appBar: AppBar(
           centerTitle: true,
    
           title: Column(
           mainAxisSize: MainAxisSize.min, 
           children: [
          Text(
           'NÂU COFFEE',
           style: TextStyle(
           color: Colors.white,
           fontSize: 24,
           fontWeight: FontWeight.bold,
            ),
           ),
           Text(
           'Coffee and Tea', 
            style: TextStyle(
            color: Colors.white70,  
            fontSize: 14,
            fontWeight: FontWeight.normal,
            ),
          ),
       ],
      ),
          backgroundColor: Color(0xFF00425A),

    ),
   
     body: SingleChildScrollView(
        child: Column(
          children: [
            // PHẦN TRÊN - THÔNG TIN NGƯỜI DÙNG + THẺ THÀNH VIÊN
            Container(
              padding: const EdgeInsets.all(16),
              color: Colors.grey[100],
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                 Row(
                    children: const [
                    CircleAvatar(
                    radius: 30,
                      backgroundColor: Colors.grey,
                      child: Icon(Icons.person, size: 30, color: Colors.white),
                      ),
                     SizedBox(width: 12),
                    Text(
                    'Nguyễn Huỳnh Đông Triều',
                   style: TextStyle(fontSize: 18, fontWeight: FontWeight.bold),
                     ),
                     ], 
                    ),

                  const SizedBox(height: 16),
                  Container(
                    width: double.infinity,
                    padding: const EdgeInsets.all(16),
                    decoration: BoxDecoration(
                      color: Color(0xfff1f0fb),
                      borderRadius: BorderRadius.circular(12),
                    ),
                    child: Column(
                      crossAxisAlignment: CrossAxisAlignment.start,
                      children: const [
                        Text('NEW MEMBER',
                            style: TextStyle(
                                fontSize: 16,
                                fontWeight: FontWeight.bold,
                                color: Colors.indigo)),
                        SizedBox(height: 8),
                        Text('0 KAT (KAT khả dụng)',
                            style: TextStyle(color: Colors.black54)),
                      ],
                    ),
                  ),
                ],
              ),
            ),

            const SizedBox(height: 16),

            // PHẦN DƯỚI - LƯỚI TÙY CHỌN
          Padding(
  padding: const EdgeInsets.symmetric(horizontal: 16),
  child: GridView.count(
    physics: const NeverScrollableScrollPhysics(),
    shrinkWrap: true,
    crossAxisCount: 4,
    crossAxisSpacing: 16,
    mainAxisSpacing: 16,
    children: [
      const AccountItem(icon: Icons.edit, label: 'Chỉnh sửa'),
      const AccountItem(icon: Icons.local_cafe, label: 'Sở thích'),
      const AccountItem(icon: Icons.favorite_border, label: 'Yêu thích'),
      const AccountItem(icon: Icons.emoji_events, label: 'Đặc quyền'),
      const AccountItem(icon: Icons.discount, label: 'Ưu đãi'),

      /// 👇 Sửa ở đây: Lịch sử có onTap
      GestureDetector(
        onTap: () {
          Navigator.push(
            context,
            MaterialPageRoute(
              builder: (context) => const LichSuDonHangScreen(),
            ),
          );
        },
        child: const AccountItem(icon: Icons.history, label: 'Lịch sử'),
      ),

      const AccountItem(icon: Icons.reviews, label: 'Đánh giá'),
      const AccountItem(icon: Icons.group_add, label: 'Giới thiệu'),
    ],
  ),
),

            const SizedBox(height: 16),

            // THÔNG TIN ĐIỂM
            // Padding(
            //   padding: const EdgeInsets.symmetric(horizontal: 16),
            //   child: Column(
            //     crossAxisAlignment: CrossAxisAlignment.start,
            //     children: const [
            //       Text(
            //         '0 KAT',
            //         style: TextStyle(fontSize: 18, fontWeight: FontWeight.bold),
            //       ),
            //       Text(
            //         'Cần thêm 100 KAT để lên hạng SILVER',
            //         style: TextStyle(color: Colors.black54),
            //       ),
            //     ],
            //   ),
            // ),



            ////////////////////
                 // DANH SÁCH CHỨC NĂNG
            Padding(
              padding: const EdgeInsets.symmetric(horizontal: 16),
              child: Column(
                children: const [
                  AccountOption(icon: Icons.card_giftcard, label: 'Đổi KAT'),
                  AccountOption(icon: Icons.credit_card, label: 'Quản lý thẻ ATM/Credit Card'),
                  AccountOption(icon: Icons.history, label: 'Lịch sử điểm'),
                  AccountOption(icon: Icons.location_on, label: 'Địa chỉ đã lưu'),
                  AccountOption(icon: Icons.store, label: 'Về chúng tôi'),
                  AccountOption(icon: Icons.settings, label: 'Cài đặt'),
                  AccountOption(icon: Icons.help_outline, label: 'Trợ giúp & Liên hệ'),
                  AccountOption(icon: Icons.description, label: 'Điều khoản & Chính sách'),
                ],
              ),
            ),

            const SizedBox(height: 16),

            // PHIÊN BẢN APP
            const Text(
              'Phiên bản: 1.0.38',
              style: TextStyle(color: Colors.grey),
            ),

            const SizedBox(height: 32),

            const SizedBox(height: 16),


          ],
        ),
      ),



      

      bottomNavigationBar: BottomNavigationBar(
  currentIndex: _selectedIndex,
  selectedItemColor: primaryColor,
  unselectedItemColor: Colors.grey,
  onTap: _onItemTapped, // ✅ THÊM DÒNG NÀY
  items: const [
    BottomNavigationBarItem(icon: Icon(Icons.home), label: 'Trang chủ'),
    BottomNavigationBarItem(icon: Icon(Icons.local_drink), label: 'Đặt nước'),
    BottomNavigationBarItem(icon: Icon(Icons.qr_code), label: 'QR Code'),
    BottomNavigationBarItem(icon: Icon(Icons.store), label: 'Cửa hàng'),
    BottomNavigationBarItem(icon: Icon(Icons.person), label: 'Tài khoản'),
  ],
),

    );
  }
}

////////////////////////////////////////////////////
class AccountItem extends StatelessWidget {
  final IconData icon;
  final String label;

  const AccountItem({super.key, required this.icon, required this.label});

  @override
  Widget build(BuildContext context) {
    return Column(
      children: [
        Icon(icon, color: Colors.indigo, size: 28),
        const SizedBox(height: 4),
        Text(
          label,
          style: const TextStyle(fontSize: 12),
          textAlign: TextAlign.center,
        ),
      ],
    );
  }
}
////////////////////////////////////////////////////
class AccountOption extends StatelessWidget {
  final IconData icon;
  final String label;

  const AccountOption({super.key, required this.icon, required this.label});

  @override
  Widget build(BuildContext context) {
    return Column(
      children: [
        ListTile(
          contentPadding: const EdgeInsets.symmetric(vertical: 4),
          leading: Icon(icon, color: Colors.indigo),
          title: Text(label, style: const TextStyle(fontSize: 15)),
          trailing: const Icon(Icons.arrow_forward_ios, size: 16, color: Colors.grey),
          onTap: () {
            // Xử lý điều hướng khi bấm vào từng mục
          },
        ),
        const Divider(height: 1),
      ],
    );
  }
}
