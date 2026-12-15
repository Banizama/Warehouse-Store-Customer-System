
function tryParseJson(text) {
    // if (typeof text !== "string") return text;
    try {
        return JSON.parse(text);
    } catch {
        return text;
    }
}

function resetElement(el) {
    if (!el || !el.style) return;
    el.innerText = "";
    el.style.display = "none";
}

async function LoginUser() {

    const TOKEN_KEY = "jwt_token";

    const loginUrl = "https://localhost:7207/api/Auth/login"

    var username = document.getElementById("username-data").value;
    var password = document.getElementById("password-data").value;
    var inputError = document.getElementById("login-error");
    var tokenResult = document.getElementById("token-result");
    resetElement(inputError);
    resetElement(tokenResult);

    const userJson = JSON.stringify
        ({
            username: username,
            password: password
        })

    const response = await fetch(loginUrl,
        {
            method: "POST",
            body: userJson,
            headers: {
                "Content-Type": "application/json",
            },
        });
    // (data => console.log(data));
    var rawText = await response.text();
    console.log(rawText);
    if (!response.ok) {
        inputError.innerText = rawText;
        inputError.style.display = "block";
    }
    else {

        const token = rawText;
        window.location.href = 'personalPage.html';

        localStorage.setItem(TOKEN_KEY, token);
        console.log(localStorage);
        console.log(localStorage.getItem(TOKEN_KEY));
        console.log(token);
    }

}