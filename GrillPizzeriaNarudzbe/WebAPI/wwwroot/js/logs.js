$(() => {

    const token = localStorage.getItem("token");


    if (!token) {
        window.location.href = "login.html";
    }

    $("#showLogs").click(function () {

        const selectedCount = $("#countSelect").val();
        const url = `/api/log/get/${selectedCount}`;
        $.ajax({
            url: url,
            method: "GET",
            headers: {
                "Authorization": `Bearer ${token}`
            },
            success: function (response) {
                console.log("Response from server: ", response);
                fillTable(response);
            },
            error: function () {
                alert("Error fetching logs.");
            }
        });

    });

    $("#logOut").click(function () {
        localStorage.removeItem("JWT");
        window.location.href = "login.html";
    });

    function fillTable(logs) {
        const tableBody = $("#logsTable tbody");
        tableBody.empty();
        if (logs.length === 0) {
            const row = `<tr><td colspan="4">No logs available</td></tr>`;
            tableBody.append(row);
            return;
        }
        logs.forEach(log => {
            const row = `<tr>
                <td>${log.level}</td>
                <td>${log.message}</td>
                <td>${log.timestamp}</td>
            </tr>`;
            tableBody.append(row);
        });
    }


});
