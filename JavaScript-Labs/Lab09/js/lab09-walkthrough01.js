/* code goes here */
/* ---- Steps 2-4 ---- */
var msg = document.getElementById("msgArea");
msg.value = "here is some text";

/* var title = document.getElementById("pageTitle");
title.innerHTML = "New Title"; */
document.getElementById("pageTitle").innerHTML = "Even newer title";

/* ---- Steps 5-6 ---- */
// msg.value = document.getElementById("first").innerHTML;
msg.value = document.getElementById("first").innerText;

/* ---- Step 7 ---- */
msg.value = "My class is " + msg.getAttribute("class");

/* ---- Step 8 ---- */
var elem = document.getElementsByTagName("textarea");
elem[0].value = "selected by tag name";

/* ---- Step 9 ---- */
elem = document.getElementsByTagName("span");
for (i = 0; i < elem.length; i++) {
    document.getElementById("msgArea").value += "\n" + elem[i].innerText;
}

/* ---- Step 10 ---- */
document.getElementById("msgArea").value = "";
var counts = document.getElementsByClassName("count-number");
for (i = 0; i < counts.length; i++) {
    document.getElementById("msgArea").value += "\n" + counts[i].innerText;
}

/* ---- Step 11 ---- */
var ps = document.querySelector("#first p");
document.getElementById("msgArea").value = ps.innerHTML;

/* ---- Step 12 ---- */
ps = document.querySelectorAll("#first p");
for (i = 0; i < ps.length; i++) {
    document.getElementById("msgArea").value += ps[i].innerHTML + "\n";
}

/* ---- Step 13 ---- */
document.getElementById("msgArea").setAttribute("class", "hidden");

/* ---- Step 14 ---- */
document.getElementById("features").style.backgroundColor = "green";