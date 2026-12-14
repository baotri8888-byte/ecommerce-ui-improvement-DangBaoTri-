# CSS nâng cao – Lab 07: Advanced CSS: Layout

## Thông tin sinh viên

| | |
|---|---|
| Họ và tên | Đặng Bảo Trí |
| Mã số sinh viên | 89244020115 |
| Lớp học phần | 26C3INF50902701 |
| Môn học | Phát triển ứng dụng TMĐT |
| GitHub | https://github.com/baotri8888-byte |

## Mục tiêu thực hiện Lab 07

- Điều khiển cách phần tử hiển thị trong document flow bằng `display`.
- Định vị phần tử bằng relative và absolute positioning, kiểm soát thứ tự chồng lớp bằng `z-index`.
- Dùng `float` và `clear` để bố trí phần tử và xử lý nội dung bao quanh.
- Xây dựng bố cục hai cột, ba cột bằng float và positioning.
- Thiết kế giao diện responsive bằng media queries và viewport.
- Dùng CSS transforms, transitions, filters và animations.
- Ứng dụng Bootstrap grid system và các thành phần giao diện có sẵn.

## Cấu trúc thư mục

```
CSS-NangCao/
├── index.html          # Trang chủ portfolio, liên kết đến các Exercise
├── README.md           # Tệp mô tả này
├── images/             # Tài nguyên riêng của trang chủ (ảnh đại diện avatar.jpg)
└── Lab07/
    ├── index.html      # Trang danh sách Exercise của Lab 07
    ├── README.md       # Mô tả gốc của bài lab
    ├── Lab07.pdf       # Tài liệu hướng dẫn Lab 07
    ├── bootstrap/      # Bootstrap CSS, JS, fonts
    ├── images/         # Hình ảnh dùng trong các Exercise
    ├── lab07-exercise01.html / .css
    ├── ...
    ├── lab07-exercise12.html, lab07-exercise12-desktop.css, lab07-exercise12-mobile.css
    ├── ...
    └── lab07-exercise19.html
```

Mỗi Exercise có một file HTML và file CSS riêng theo số thứ tự trong tài liệu. Exercise 7.13 được thực hiện tiếp trên bộ file của Exercise 7.12.

## Nội dung các nhóm Exercise

| Nhóm | Nội dung | Exercise |
|---|---|---|
| 7.1 – 7.4 | Document flow, positioning, z-index | Document Flow, Relative Positioning, Absolute Positioning, Stacking Using Z-Index |
| 7.5 – 7.9 | Float, clear và positioning | Floating Elements, Floating in a Container, Floating Multiple Items, Floating and Clearing, Using Positioning |
| 7.10 – 7.13 | Multi-column layout, responsive design, viewport | Two-Column Layout, Three-Column Layout, Media Queries, Setting the Viewport |
| 7.14 – 7.18 | Transforms, transitions, filters, animations | Transforms, Transitions, More Transitions, Filters, Animations |
| 7.19 | Bootstrap grid system | Using Bootstrap |

## GitHub Pages

- Trang chủ CSS-NangCao: https://baotri8888-byte.github.io/ecommerce-ui-improvement-DangBaoTri-/CSS-NangCao/
- Danh sách Exercise Lab 07: https://baotri8888-byte.github.io/ecommerce-ui-improvement-DangBaoTri-/CSS-NangCao/Lab07/

## Hướng dẫn truy cập các bài thực hành

1. Mở trang chủ CSS-NangCao theo đường dẫn GitHub Pages ở trên.
2. Chọn nhóm bài cần xem, rồi bấm vào tên Exercise để mở trang kết quả.
3. Hoặc mở trực tiếp từng file, ví dụ `Lab07/lab07-exercise11.html` cho bố cục ba cột.
4. Với các bài float, nhiều cột và responsive (7.7, 7.10, 7.11, 7.12, 7.13), thử kéo thay đổi kích thước cửa sổ trình duyệt để quan sát bố cục thay đổi.
5. Khi chạy trên máy, mở `index.html` bằng trình duyệt hoặc dùng Live Server trong VS Code.
