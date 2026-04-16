import 'dart:io';
import 'package:flutter/material.dart';
import 'package:flutter_application_giaodien_nau/screens/admin_screens/admin_home.dart';
import 'package:flutter_application_giaodien_nau/screens/chat.dart';
import 'package:flutter_application_giaodien_nau/screens/login_screen.dart';
import 'my_http_override.dart'; // Class giúp bỏ qua SSL lỗi khi dùng VNPay sandbox

void main() {
  // Bỏ qua SSL lỗi (chỉ nên dùng trong môi trường sandbox, KHÔNG dùng khi production)
  HttpOverrides.global = MyHttpOverrides();

  WidgetsFlutterBinding.ensureInitialized();
  
  runApp(const MyApp());
}

class MyApp extends StatelessWidget {
  const MyApp({super.key});

  @override
  Widget build(BuildContext context) {
    return MaterialApp(
      debugShowCheckedModeBanner: false,
      home: const LoginPage(), // Có thể thay bằng Home nếu đã đăng nhập
      // home: const PrenyChatbotScreen(),
    );
  }
}
