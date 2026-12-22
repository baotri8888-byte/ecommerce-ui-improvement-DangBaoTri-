(() => {
    const dataElement = document.getElementById("dashboard-data");
    if (!dataElement) {
        return;
    }

    let data;
    try {
        data = JSON.parse(dataElement.textContent || "{}");
    } catch {
        return;
    }

    const monthlyCanvas = document.getElementById("monthlyChart");
    const categoryCanvas = document.getElementById("categoryChart");

    if (typeof Chart === "undefined") {
        if (monthlyCanvas) {
            monthlyCanvas.classList.add("d-none");
            document.getElementById("monthlyChartFallback")?.classList.remove("d-none");
        }
        if (categoryCanvas) {
            categoryCanvas.classList.add("d-none");
            document.getElementById("categoryChartFallback")?.classList.remove("d-none");
        }
        return;
    }

    const formatNumber = (value) =>
        new Intl.NumberFormat("vi-VN", { maximumFractionDigits: 2 }).format(Number(value) || 0);

    if (monthlyCanvas && Array.isArray(data.monthlyLabels)) {
        new Chart(monthlyCanvas, {
            type: "bar",
            data: {
                labels: data.monthlyLabels,
                datasets: [
                    {
                        label: "Thu nhập",
                        data: data.monthlyIncome || [],
                        backgroundColor: "rgba(25, 135, 84, 0.8)",
                        borderColor: "rgb(25, 135, 84)",
                        borderWidth: 1,
                        borderRadius: 4
                    },
                    {
                        label: "Chi tiêu",
                        data: data.monthlyExpense || [],
                        backgroundColor: "rgba(220, 53, 69, 0.8)",
                        borderColor: "rgb(220, 53, 69)",
                        borderWidth: 1,
                        borderRadius: 4
                    }
                ]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                interaction: {
                    mode: "index",
                    intersect: false
                },
                plugins: {
                    legend: {
                        position: "top"
                    },
                    tooltip: {
                        callbacks: {
                            label: (context) => `${context.dataset.label}: ${formatNumber(context.parsed.y)}`
                        }
                    }
                },
                scales: {
                    y: {
                        beginAtZero: true,
                        ticks: {
                            callback: (value) => formatNumber(value)
                        }
                    }
                }
            }
        });
    }

    if (categoryCanvas && Array.isArray(data.expenseCategories) && data.expenseCategories.length > 0) {
        const baseColors = [
            "#dc3545",
            "#fd7e14",
            "#ffc107",
            "#0d6efd",
            "#6f42c1",
            "#20c997",
            "#0dcaf0",
            "#6c757d"
        ];

        const colors = data.expenseCategories.map((_, index) => {
            if (index < baseColors.length) {
                return baseColors[index];
            }
            const hue = (index * 47) % 360;
            return `hsl(${hue}, 65%, 55%)`;
        });

        new Chart(categoryCanvas, {
            type: "doughnut",
            data: {
                labels: data.expenseCategories,
                datasets: [
                    {
                        data: data.expenseAmounts || [],
                        backgroundColor: colors,
                        borderWidth: 1,
                        borderColor: "#ffffff"
                    }
                ]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                plugins: {
                    legend: {
                        position: "bottom"
                    },
                    tooltip: {
                        callbacks: {
                            label: (context) => {
                                const index = context.dataIndex;
                                const pct = data.expensePercentages?.[index] ?? 0;
                                return `${context.label}: ${formatNumber(context.parsed)} (${pct}%)`;
                            }
                        }
                    }
                }
            }
        });
    }
})();
