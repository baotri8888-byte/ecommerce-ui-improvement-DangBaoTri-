(() => {
    const typeSelect = document.getElementById("transactionTypeSelect");
    const categorySelect = document.getElementById("categorySelect");
    const dataElement = document.getElementById("transaction-category-data");

    if (!typeSelect || !categorySelect || !dataElement) {
        return;
    }

    let payload;
    try {
        payload = JSON.parse(dataElement.textContent || "{}");
    } catch {
        return;
    }

    const renderOptions = (selectedValue) => {
        const typeVal = typeSelect.value;
        let list = [];
        if (typeVal === "1") {
            list = payload.income || [];
        } else if (typeVal === "2") {
            list = payload.expense || [];
        }

        categorySelect.innerHTML = "";
        const emptyOption = document.createElement("option");
        emptyOption.value = "";
        emptyOption.textContent = list.length > 0 ? "-- Chọn danh mục --" : "-- Chọn loại giao dịch trước --";
        categorySelect.appendChild(emptyOption);

        list.forEach((name) => {
            const opt = document.createElement("option");
            opt.value = name;
            opt.textContent = name;
            if (selectedValue && name.toLowerCase() === selectedValue.toLowerCase()) {
                opt.selected = true;
            }
            categorySelect.appendChild(opt);
        });
    };

    typeSelect.addEventListener("change", () => {
        renderOptions("");
    });

    if (typeSelect.value) {
        renderOptions(payload.selected || categorySelect.value);
    }
})();
