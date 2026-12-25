import { ParseItem } from "./personalPage.js"

async function showItem() {
    const link = localStorage.getItem("item-link");
    const id = localStorage.getItem(link);
    console.log(link);
    console.log(id);
    const getItemUrl = `https://localhost:7207/api/Item/item/${id}`
    const response = await fetch(getItemUrl, {
        method: "GET"
    })
    const data = await response.json();

    var span = document.createElement("span");
    span.innerText = ParseItem(data);

    var itemBox = document.getElementById("item-box");
    itemBox.appendChild(span);
}

// if (document.readyState === "loading") {
//     document.addEventListener("DOMContentLoaded", showItem);
// } else {
//     showItem();
// }

showItem();

