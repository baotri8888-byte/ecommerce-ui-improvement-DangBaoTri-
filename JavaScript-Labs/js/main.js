/* main.js - tương tác cho trang chủ JavaScript-Labs */
(function () {
    // 1. Chế độ sáng/tối (lưu lựa chọn bằng localStorage)
    var root = document.documentElement;
    var btn = document.getElementById("themeBtn");
    var saved = null;
    try { saved = localStorage.getItem("theme"); } catch (e) {}
    if (saved) root.setAttribute("data-theme", saved);
    if (btn) {
        btn.addEventListener("click", function () {
            var next = root.getAttribute("data-theme") === "dark" ? "light" : "dark";
            root.setAttribute("data-theme", next);
            try { localStorage.setItem("theme", next); } catch (e) {}
        });
    }

    // 2. Tab "Kiến thức đã học" theo từng Lab
    var tabs = document.querySelectorAll(".tabs button");
    var panels = document.querySelectorAll(".panel-k");
    tabs.forEach(function (t) {
        t.addEventListener("click", function () {
            tabs.forEach(function (x) { x.classList.remove("active"); });
            panels.forEach(function (p) { p.classList.remove("active"); });
            t.classList.add("active");
            document.getElementById(t.dataset.target).classList.add("active");
        });
    });

    // 3. Lời chào theo thời gian và năm ở footer
    var hello = document.getElementById("greeting");
    if (hello) {
        var h = new Date().getHours();
        hello.textContent = h < 12 ? "Chào buổi sáng" : (h < 18 ? "Chào buổi chiều" : "Chào buổi tối");
    }
    var y = document.getElementById("year");
    if (y) y.textContent = new Date().getFullYear();
})();
