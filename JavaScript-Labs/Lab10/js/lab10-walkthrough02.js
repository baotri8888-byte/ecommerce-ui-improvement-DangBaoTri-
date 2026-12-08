/* try the different selection calls here */
/* ---- Exercise 10.2, bước 2 ---- */
var msg = $('#msgArea');
msg.val("here is some new text");

/* ---- Bước 3 ---- */
// Bản của PDF: thay TOÀN BỘ nội dung khối #first (kể cả ô textarea)
// $('#first').html("new Title");
// Bản dùng tiếp cho các bước sau: chỉ đổi tiêu đề
$('#pageTitle').html("new Title");

/* ---- Bước 4 ---- */
$('#msgArea').val("My class is " + $('#msgArea').attr("class"));

/* ---- Bước 5 ---- */
var buttons = $('button');
buttons.css('background-color', 'red');

/* ---- Bước 6 ---- */
var temp = $('body');
temp.css("background-color", "ivory");

/* ---- Bước 7 ---- */
$('.center-icons').addClass('selected');
