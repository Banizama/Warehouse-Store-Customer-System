function tryParseJson(text) {
    if (typeof text !== "string") return text;
    try {
        return JSON.parse(text);
    } catch {
        return text;
    }
}

async function RegisterUser()
{
    var registerUrl = "https://localhost:7207/api/Auth/register";

    const username = document.getElementById("username-input").value;
    const email= document.getElementById("email-input").value;
    const password = document.getElementById("password-input").value;

    const usernameError = document.getElementById("username-error");
    const emailError = document.getElementById("email-error");
    const passwordError = document.getElementById("password-error");
    


    const userJson = JSON.stringify
    ({
        username: username,
        email: email,
        password: password
    })

    const response = await fetch(registerUrl,
        {
            method: "POST",
            body: userJson,
            headers: {
                "Content-Type": "application/json",
            }
        });

    const rawText = await response.text();
    const data = rawText ? tryParseJson(rawText) : null;

    console.log("status:", response.status);
    console.log("rawText:", rawText);
    console.log("passwordError el:", passwordError);
    let message;
    try {
        message = Array.isArray(data)
            ? data
            : (data && (data.message || data.title)) || rawText || `Помилка запиту (HTTP ${response.status})`;

        if (typeof message === "string") {
            try {
                message = JSON.parse(message);
            } catch {
                // залишаємо як рядок   
            }
        }

        console.log("AFTER PARSE -> isArray:", Array.isArray(message), "message:", message);
    } catch (e) {
        console.error("КРИТИЧНА ПОМИЛКА ВСЕРЕДИНІ БЛОКУ:", e);
    }
    if (!response.ok) {

        if (Array.isArray(message)) {
            passwordError.innerText = "";
            usernameError.innerText = "";
            emailError.innerText = "";

            const passwordErrors = [];
            for (let i = 0; i < message.length; i++) {
                if (message[i][0] == 'P') {
                    passwordErrors.push(message[i]);
                    console.log(message[i]);
                    // passwordError.innerText += message[i] + "\n";
                }
                if (message[i][0] === 'S') {
                    usernameError.innerText = message[i];
                }
                if (message[i][0] === "E") {
                    emailError.innerText = message[i];
                }
                console.log("passwordErrors array:", passwordErrors);
            }

            if (passwordErrors.length > 0) {
                passwordError.innerText = passwordErrors.join("\n");
            }
            passwordError.style.display = "block";
            emailError.style.display = "block";
            usernameError.style.display = "block";
        }
    }
    else {
        // Source - https://stackoverflow.com/a/11690095
        // Posted by Mark Pieszak - Trilon.io, modified by community. See post 'Timeline' for change history
        // Retrieved 2026-12-13, License - CC BY-SA 4.0

        window.location.href = 'login.html';

    }

    // console.log(data.username + ' ' + data.id);
    
}



// fetch("https:localhost:7207/api/user/1")
//     .then(async response => {
//         const contentType = response.headers.get("content-type");
//         const text = await response.text();

//         console.log("URL:", response.url);
//         console.log("Status:", response.status, response.statusText);
//         console.log("Content-Type:", contentType);
//         console.log("Raw body:", JSON.stringify(text));

//         if (!text) return null;
//         return JSON.parse(text);
//     })
//     .then(data => {
//         console.log("Parsed data:", data);
//     })
//     .catch(error => {
//         console.error("Fetch/parse error:", error);
    // })