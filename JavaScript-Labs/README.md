# JavaScript Labs – Chương 4: JavaScript

Bài thực hành học phần **Phát triển ứng dụng TMĐT** (UEH), gồm 3 bài Lab: Language Foundations, DOM and Events và jQuery.

## 1. Thông tin sinh viên

| | |
|---|---|
| **Họ và tên** | Đặng Bảo Trí |
| **Mã số sinh viên** | 89244020115 |
| **Lớp học phần** | 26C3INF50902701 |
| **GitHub Repository** | https://github.com/baotri8888-byte/ecommerce-ui-improvement-DangBaoTri- |
| **GitHub Pages** | https://baotri8888-byte.github.io/ecommerce-ui-improvement-DangBaoTri-/JavaScript-Labs/ |

## 2. Mục tiêu thực hiện

- Làm quen với cú pháp JavaScript, cách nhúng JavaScript vào trang HTML, biến, hàm, mảng và đối tượng.
- Dùng DOM để chọn, đọc, thay đổi, tạo và xóa phần tử HTML; xử lý sự kiện người dùng; kiểm tra dữ liệu form.
- Dùng thư viện jQuery để chọn phần tử, xử lý sự kiện, tạo hiệu ứng và gửi GET request (jqXHR).
- Hiểu cách áp dụng các kỹ thuật trên vào website thương mại điện tử (kiểm tra form đăng ký, giỏ hàng, hiệu ứng xem sản phẩm).

## 3. Cấu trúc thư mục

```
ecommerce-ui-improvement-DangBaoTri-/
├── BT-JS/                      (bài thực hành trước đó)
├── CSS-CoBan/                  (bài thực hành trước đó)
└── JavaScript-Labs/
    ├── index.html              Trang chủ giới thiệu và liên kết 3 Lab
    ├── README.md
    ├── css/                    CSS của trang chủ
    ├── js/                     JavaScript của trang chủ
    ├── Lab08/                  JavaScript 1: Language Foundations
    │   ├── css/  flags/  images/travel/  js/
    │   ├── lab08-js-test.html
    │   ├── lab08-walkthrough02.html … lab08-walkthrough11.html
    │   ├── exercise.html
    │   └── Lab08.pdf
    ├── Lab09/                  JavaScript 2: DOM and Events
    │   ├── css/  flags/  images/  js/
    │   ├── lab09-walkthrough01.html … lab09-walkthrough08.html
    │   └── Lab09.pdf
    └── Lab10/                  JavaScript 3: jQuery
        ├── css/  images/  js/ (có jquery-3.1.1.min.js dự phòng)
        ├── lab10-walkthrough01.html … lab10-walkthrough10.html
        └── Lab10.pdf
```

## 4. Nội dung từng Lab

### Lab 08 – JavaScript 1: Language Foundations

| Exercise | Nội dung | File |
|---|---|---|
| 8.1 | Bật/tắt JavaScript | `lab08-js-test.html` |
| 8.2 – 8.5 | JavaScript nhúng, file ngoài `js/hello.js`, `<noscript>`, Browser Console | `lab08-walkthrough02.html` |
| 8.6 | Đối tượng có sẵn: String, Date, Math | `lab08-walkthrough06.html` |
| 8.7 | Mảng, vòng lặp, bảng lịch tháng | `lab08-walkthrough07.html` |
| 8.8 | Hàm, tham số, giá trị trả về, phạm vi biến | `lab08-walkthrough08.html` |
| 8.9 | Hàm là đối tượng, tính thuế và tổng tiền | `lab08-walkthrough09.html` |
| 8.10 | Tạo đối tượng, constructor function | `lab08-walkthrough10.html` |
| 8.11 | Mảng các đối tượng, `for…in` | `lab08-walkthrough11.html` |

### Lab 09 – JavaScript 2: DOM and Events

| Exercise | Nội dung | File |
|---|---|---|
| 9.1 | Chọn phần tử DOM | `lab09-walkthrough01.html` |
| 9.2 | Quan hệ cha – con – anh em trong DOM | `lab09-walkthrough02.html` |
| 9.3 | Tạo và xóa phần tử | `lab09-walkthrough03.html` |
| 9.4 | Xử lý sự kiện click, mouseover, mouseout | `lab09-walkthrough04.html` |
| 9.5 – 9.6 | Sự kiện load, gỡ lỗi bằng breakpoint | `lab09-walkthrough05.html` |
| 9.7 | Làm việc với Form (focus, blur) | `lab09-walkthrough07.html` |
| 9.8 | Kiểm tra dữ liệu form | `lab09-walkthrough08.html` |

### Lab 10 – JavaScript 3: jQuery

| Exercise | Nội dung | File |
|---|---|---|
| 10.1 – 10.2 | Cài đặt jQuery, bộ chọn cơ bản | `lab10-walkthrough01.html` |
| 10.3 | Bộ chọn nâng cao | `lab10-walkthrough03.html` |
| 10.4 | Xử lý sự kiện bằng jQuery | `lab10-walkthrough04.html` |
| 10.5 | Chèn phần tử DOM | `lab10-walkthrough05.html` |
| 10.6 | Hiệu ứng fade, slide | `lab10-walkthrough06.html` |
| 10.7 | Hiệu ứng xem trước ảnh | `lab10-walkthrough07.html` |
| 10.8 | Hiệu ứng `animate()` | `lab10-walkthrough08.html` |
| 10.9 | GET request với `$.get` | `lab10-walkthrough09.html` |
| 10.10 | Xử lý lỗi với jqXHR (`done`, `fail`, `always`) | `lab10-walkthrough10.html` |

## 5. Hướng dẫn truy cập

**Trên GitHub Pages:**

1. Mở trang chủ: https://baotri8888-byte.github.io/ecommerce-ui-improvement-DangBaoTri-/JavaScript-Labs/
2. Chọn Lab 08, Lab 09 hoặc Lab 10 để vào danh sách bài, hoặc mở trực tiếp:
   - Lab 08: `.../JavaScript-Labs/Lab08/`
   - Lab 09: `.../JavaScript-Labs/Lab09/`
   - Lab 10: `.../JavaScript-Labs/Lab10/`
3. Mở từng file HTML trong bảng ở mục 4 để xem kết quả. Mở thêm Console (F12) để xem các thông báo `console.log`.

**Chạy trên máy:**

1. Tải (clone) repository về máy.
2. Mở thư mục `JavaScript-Labs` bằng VS Code và chạy bằng Live Server, hoặc mở trực tiếp file `index.html`.

## 6. Ghi chú

- Lab 10 nạp jQuery từ CDN, có dự phòng bằng file `js/jquery-3.1.1.min.js` trong repository.
- Báo cáo kèm ảnh minh chứng: `89244020115_DangBaoTri_JavaScript_Labs.docx`.

