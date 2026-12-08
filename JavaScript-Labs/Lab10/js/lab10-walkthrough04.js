/* put your event code here */
// Bước 2: dùng hàm tắt click()
// $(".panel").click(function () {
//     $("#message").html("You clicked in the panel");
// });

// Bước 3: dùng on("click", ...)
// $(".panel").on("click", function () {
//     $("#message").html("You clicked in the panel");
// });

// Bước 4: bọc trong document ready
// $(function () {
//     $(".panel").on("click", function () {
//         $("#message").html("You clicked in the panel");
//     });
// });
$(function () {
    // chaining handlers
    $(".panel")
        .on("mousemove", function (e) {
            $("#message").html("x=" + e.pageX + " y=" + e.pageY);
        })
        .on("mouseleave", function (e) {
            $("#message").html("goodbye!");
        })
        .on("click", function () {
            $("#message").html("stopped move reporting");
            $(".panel").off("mousemove");
        });
});
