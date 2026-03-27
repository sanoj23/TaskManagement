function applyFilter() {
    const status = document.getElementById("statusFilter").value;

    const rows = document.querySelectorAll("tbody tr");

    rows.forEach(row => {
        const rowStatus = row.getAttribute("data-status");

        if (status === "" || rowStatus === status) {
            row.style.display = "";
        } else {
            row.style.display = "none";
        }
    });

    document.getElementById("filterPanel").classList.remove("active");
}