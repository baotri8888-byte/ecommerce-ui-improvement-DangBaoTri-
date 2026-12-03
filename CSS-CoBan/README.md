# CSS cơ bản – Lab 04: Introduction to CSS

Bài thực hành thuộc học phần **Phát triển ứng dụng TMĐT** – Chương 3: CSS (giảng viên: TS Nguyễn Mạnh Tuấn, UEH).

## 1. Thông tin sinh viên

| | |
|---|---|
| Họ và tên | Đặng Bảo Trí |
| MSSV | 89244020115 |
| Lớp học phần | [26C3INF50902701](https://lms.ueh.edu.vn/course/view.php?id=43862) |
| GitHub | [baotri8888-byte](https://github.com/baotri8888-byte) |
| Repository | [ecommerce-ui-improvement-DangBaoTri-](https://github.com/baotri8888-byte/ecommerce-ui-improvement-DangBaoTri-) |

## 2. Mục tiêu thực hiện Lab 04

- Dùng CSS để định dạng và trình bày tài liệu HTML.
- Phân biệt inline style, embedded style sheet và external style sheet.
- Sử dụng các bộ chọn: element, class, id, attribute, pseudo-class và contextual selectors.
- Hiểu nguyên tắc cascade, specificity và thứ tự áp dụng quy tắc CSS.
- Vận dụng CSS Box Model: content, padding, border và margin.
- Định dạng nền, ảnh nền, kích thước chữ, font chữ và đoạn văn.

## 3. Cấu trúc thư mục

```
CSS-CoBan/
├── index.html            Trang chủ: giới thiệu, danh sách Exercise, kiến thức, tự đánh giá
├── css/
│   └── style.css         CSS của trang chủ
├── images/
│   └── avatar.jpg        Ảnh đại diện
├── README.md             Tài liệu này
└── Lab04/
    ├── images/           Tài nguyên hình ảnh của bài Lab (do giảng viên cung cấp)
    ├── lab04-exercise01.html
    ├── lab04-exercise02.html
    ├── lab04-exercise03.html + lab04-exercise03.css
    ├── lab04-exercise04.html + lab04-exercise04.css
    ├── ...
    └── lab04-exercise13.html + lab04-exercise13.css
```

Mỗi Exercise có một file HTML và (từ Exercise 4.3 trở đi) một file CSS cùng số thứ tự. Exercise 4.1 dùng inline style và Exercise 4.2 dùng embedded style nên không có file CSS riêng.

## 4. Nội dung các nhóm Exercise

### Nhóm 4.1 – 4.3: Adding Styles, Embedded Style Sheets, External Style Sheets
| Exercise | Nội dung |
|---|---|
| 4.1 Adding Styles | Dùng inline style để đổi màu chữ và màu nền của thẻ `h1`. |
| 4.2 Embedded Style Sheets | Khai báo CSS trong thẻ `<style>`, tìm hiểu cascade và thứ tự ưu tiên. |
| 4.3 External Style Sheets | Tạo file CSS riêng và liên kết bằng thẻ `<link>`. |

### Nhóm 4.4 – 4.7: CSS Selectors
| Exercise | Nội dung |
|---|---|
| 4.4 Element, Class, and ID Selectors | Bộ chọn phần tử, class và id. |
| 4.5 Attribute Selectors | Chọn theo thuộc tính: `[title]`, `[title="…"]`, `[title*="…"]`, `[title^="…"]`. |
| 4.6 Pseudo Selectors and Lists | Trạng thái liên kết (`:link`, `:visited`, `:hover`) và menu điều hướng ngang. |
| 4.7 Contextual Selectors | Hậu duệ, con trực tiếp (`>`), kề sau (`+`) và cùng cấp (`~`). |

### Nhóm 4.8 – 4.10: CSS Cascade, Box Model, Background Style
| Exercise | Nội dung |
|---|---|
| 4.8 CSS Cascade | Cascade, specificity (element < class < id) và thứ tự ưu tiên. |
| 4.9 Borders, Margins, and Padding | CSS reset và Box Model: margin, border, padding. |
| 4.10 Background Style | Màu nền, ảnh nền, `background-position` và CSS sprite. |

### Nhóm 4.11 – 4.13: CSS Font Sizes, CSS Fonts, CSS Paragraphs
| Exercise | Nội dung |
|---|---|
| 4.11 CSS Font Sizes | Kích thước chữ bằng `px`, `%` và `rem`. |
| 4.12 CSS Fonts | Google Fonts: Lobster cho tiêu đề, Lato cho nội dung. |
| 4.13 CSS Paragraphs | `text-align`, `text-indent`, `line-height`, `text-transform`, `letter-spacing`, `text-shadow`. |

## 5. Đường dẫn GitHub Pages

- Trang chủ CSS-CoBan: https://baotri8888-byte.github.io/ecommerce-ui-improvement-DangBaoTri-/CSS-CoBan/
- Các Exercise của Lab 04: https://baotri8888-byte.github.io/ecommerce-ui-improvement-DangBaoTri-/CSS-CoBan/Lab04/

## 6. Hướng dẫn truy cập các bài thực hành

1. Mở trang chủ CSS-CoBan ở đường dẫn phía trên.
2. Kéo đến mục **Danh sách Exercise**, bấm vào từng dòng để mở bài tương ứng.
3. Muốn xem mã nguồn, mở thư mục `CSS-CoBan/Lab04` trong repository và chọn file `.html` hoặc `.css` cùng số thứ tự với Exercise.

Địa chỉ trực tiếp của một Exercise có dạng:

```
https://baotri8888-byte.github.io/ecommerce-ui-improvement-DangBaoTri-/CSS-CoBan/Lab04/lab04-exercise06.html
```

(thay `06` bằng số Exercise cần xem).

## 7. Ghi chú

- Bộ tài liệu của giảng viên không có file `lab04-exercise02.html`, nên file này được tạo từ Exercise 4.1.
- Exercise 4.10: các bước dùng `images/share.png` bị bỏ qua vì file ảnh này không có trong bộ tài liệu; thay bằng cách dùng sprite `glyphicons-halflings.png`.
- Exercise 4.12: link Google Fonts dùng `https://` để không bị chặn khi chạy trên GitHub Pages.
