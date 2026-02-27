
$(() => {
    const endPoint = "/api/auth/login";

    $("#logIn-Form").submit(function (event) {
        event.preventDefault();

        const form = $("#logIn-Form");
        const errorMessage = $("#errorMessage");
        const username = $("#UserName").val().trim();
        const password = $("#UserPassword").val().trim();

        const payload = {
            korisnickoIme: username,
            lozinka: password
        };

        $.ajax({
            url: endPoint,
            method: "POST",
            contentType: "application/json",
            data: JSON.stringify(payload),
            success: function (response) {
                console.log("Odgovor servera: ", response);

                if (response.success) {
                    localStorage.setItem("token", response.token);
                    window.location.href = "logs.html";
                } else {
                    showError("Pogresno korisnicko ime ili lozinka.");
                }
            },
            error: function () {
                showError("Pogresno korisnicko ime ili lozinka.");
            }
        });
    });

});

function showError(message) {
    const errorMessage = $("#errorMessage");
    errorMessage.text(message);
    errorMessage.css("visibility", "visible");
    setTimeout(() => {
        errorMessage.css("visibility", "hidden");
    }, 2000);
}

