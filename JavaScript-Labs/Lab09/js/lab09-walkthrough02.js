/* code goes here */
var stories = document.getElementById("stories");
for (i = 0; i < stories.childNodes.length; i++) {
    console.log("child " + i + " =" + stories.childNodes[i] +
                " nodeType=" + stories.childNodes[i].nodeType);

    // Step 7: chỉ tô màu các node KHÔNG phải text (nodeType 3 = text)
    if (stories.childNodes[i].nodeType != 3) {
        stories.childNodes[i].style.backgroundColor = "#ffe0b2";
    }
}