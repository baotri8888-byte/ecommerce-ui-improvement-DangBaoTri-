// define functions in this file
// biến này có phạm vi global
var boxClass = 'movingDiv';

function outputBox(num) {
    var box = "<div class='" + boxClass + "' id='div" + num + "'>";
    box += "This is div " + num;
    box += "</div>";
    return box;
}
