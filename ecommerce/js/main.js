$(function () {
  // Tooltip của Bootstrap
  $('[data-toggle="tooltip"]').tooltip();

  // xZoom (chỉ chạy khi trang có ảnh xzoom, tức detail.html)
  if ($('.xzoom').length) {
    $('.xzoom, .xzoom-gallery').xzoom({
      zoomWidth: 400,
      title: true,
      tint: '#333',
      Xoffset: 15
    });
  }

  // Chọn size: bấm nút nào thì nút đó sáng lên
  $('.btn-group .btn').on('click', function () {
    $(this).siblings().removeClass('active');
    $(this).addClass('active');
  });

  // Lấy giá trị sao người dùng chọn (nếu trang có ô này)
  $('#input-user-rating').on('rating:change', function (event, value) {
    console.log('Người dùng chấm: ' + value + ' sao');
  });
});