function tryParseJson(text) {
    // if (typeof text !== "string") return text;
    try {
        return JSON.parse(text);
    } catch {
        return text;
    }
}

let currentWarehouseId = null;

async function PersonalPage() {

    const token = localStorage.getItem("jwt_token");
    console.log(token);

    const url = "https://localhost:7207/api/Auth/personal-page"

    try {
        const response = await fetch(url, {
            method: "GET",
            headers: {
                "Authorization": `Bearer ${token}`
            }
        });
        console.log("status:", response.status);
        const rawText = await response.json();
        const data = rawText ? tryParseJson(rawText) : null;
        console.log("data (з лапками):", rawText);
        console.log(data.items);
        currentWarehouseId = data.warehouseId;
        
    } catch (err) {
        console.error("Помилка:", err);
    }
}

async function Logout() {
    localStorage.removeItem("jwt_token");
    window.location.href = 'login.html';
}

function ParseItem(item)
{
    if (item.itemType[0] == "E") {

        return new String(
            'ID: '+ item.itemId + '\n' +
            'Title: ' + item.itemTitle + '\n' +
            'Description: '+ item.itemDescription + '\n' +
            'Type: '+ item.itemType + '\n' +
            'Price: ' + item.itemPrice + '\n' +
            'Warranty: ' + item.itemWarranty + '\n' +
            '---------------------------------' + '\n'
        )
    }
    else if (item.itemType[0] == 'D' || item.itemType[1] == 'o') {
        return new String(
            'ID: ' + item.itemId + '\n' +
            'Title: ' + item.itemTitle + '\n' +
            'Description: ' + item.itemDescription + '\n' +
            'Type: ' + item.itemType + '\n' +
            'Price: ' + item.itemPrice + '\n' +
            'Expiration Date: ' + item.expirationDate + '\n' +
            '---------------------------------' + '\n'
        )
    }
    else if (item.itemType[1] == 'u') {
        return new String(
            'ID: ' + item.itemId + '\n' +
            'Title: ' + item.itemTitle + '\n' +
            'Description: ' + item.itemDescription + '\n' +
            'Type: ' + item.itemType + '\n' +
            'Price: ' + item.itemPrice + '\n' +
            'Width: ' + item.furnitureWidth + '\n' +
            'Height: ' + item.furnitureHeight + '\n' +
            'Depth: ' + item.furnitureDepth + '\n' +
            '---------------------------------' + '\n'
        )
    }
}
let currentPage = 1;
const pageSize = 10;
let totalPages;
async function GetPaginatedItems(page = currentPage) {

    if (page < 1) page = 1;
    currentPage = page;

    params = new URLSearchParams({
        page: page,
        pageSize: pageSize
    });

    if (currentWarehouseId !== null && currentWarehouseId !== undefined) {
        params.append("warehouseId", currentWarehouseId);
    }
    const url = "https://localhost:7207/api/Item/items?" + params.toString();
    const response = await fetch(url);
    // console.log(response.text());
    const data = await response.json();
    console.log(data);

    var itemsField = document.getElementById("items");
    itemsField.innerText = "";
    totalPages = data.totalPages;
    data.items.forEach((item) => itemsField.innerText += ParseItem(item));

    document.getElementById("prev-button").style.display = "block";
    document.getElementById("next-button").style.display = "block";

    document.getElementById("items-list").style.display = "none"

}

function PrevPage()
{
    if(currentPage > 1)
    GetPaginatedItems(currentPage - 1);
}

function NextPage()
{
    if(currentPage < totalPages)
        GetPaginatedItems(currentPage + 1);
}