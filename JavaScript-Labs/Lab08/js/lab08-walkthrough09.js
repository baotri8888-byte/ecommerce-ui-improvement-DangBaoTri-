/* code goes here */
var isCanadian = true;

function taxRate() {
    if (isCanadian) { return 0.05; } else { return 0.0; }
}
function calculateTax(amount) { return amount * taxRate(); }
function calculateTotal(price, quantity) {
    return (price * quantity) + calculateTax(price * quantity);
}
var isCanadian = true;

function calculateTax(amount, tax) {
    return amount * tax();
}

function calculateTotal(price, quantity) {
    var amount = price * quantity;
    return amount + calculateTax(amount, function () {
        if (isCanadian) {
            return 0.05;
        } else {
            return 0.0;
        }
    });
}