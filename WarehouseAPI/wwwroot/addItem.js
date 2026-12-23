function foodToJson(form, dropDownResult) {
    return JSON.stringify
        ({
            $type: "FoodProductItem",
            expirationDate: document.getElementById("expiration").value,
            ingredients: document.getElementById("ingredients").value,
            itemDescription: form.querySelector("[id='description']").value,
            itemPrice: parseInt(form.querySelector("[id='price']").value).toFixed(2),
            itemTitle: form.querySelector("[id='title']").value,
            itemType: dropDownResult,
            store: null,
            storeId: null,
            warehouse: null,
            warehouseId: 1
        });
}
function electronicToJson(form, dropDownResult) {
    return JSON.stringify
        ({
            $type: "ElectronicItem",
            warranty: document.getElementById("warranty").value,
            itemPrice: parseInt(form.querySelector("[id='price']").value).toFixed(2),
            itemTitle: form.querySelector("[id='title']").value,
            itemDescription: form.querySelector("[id='description']").value,
            itemType: dropDownResult,
            store: null,
            storeId: null,
            warehouse: null,
            warehouseId: 1
        })
}
function furnitureToJson(form, dropDownResult) {
    return JSON.stringify
        ({
            $type: "FurnitureItem",
            furnitureDepth: document.getElementById("depth").value,
            furnitureHeight: document.getElementById("height").value,
            furnitureWidth: document.getElementById("width").value,
            itemDescription: form.querySelector("[id='description']").value,
            itemPrice: parseInt(form.querySelector("#price").value).toFixed(2),
            itemTitle: form.querySelector("[id='title']").value,
            itemType: dropDownResult,
            store: null,
            storeId: null,
            warehouse: null,
            warehouseId: 1
        })
}

// async function fetchFood(addItemUrl, form, dropDownResult, itemDialog) {

//     var response = await fetchItem(foodJson, addItemUrl);
//     console.log(response.ok);
//     if (response.ok) {
//         itemDialog.close();
//         console.log("submited");
//     }

// }
async function addItem() {

    console.log("HUILAN");
    // var submitItem = document.getElementById("submit-item");
    var createItem = document.getElementById("add-item-button");
    var dropDown = document.getElementById("items");
    var itemDialog = document.getElementById("item-dialog");

    console.log({ createItem, dropDown, itemDialog });
    if (!createItem || !dropDown || !itemDialog) console.log(0);

    createItem.addEventListener("click", () => {
        itemDialog.showModal();
    });
        // console.log("hui" + document.elementFromPoint(x, y));
    var dropDownResult = "";
    dropDown.addEventListener("change", function (event) {
        document.querySelectorAll(".item-form.block").forEach((f) => f.classList.remove("block"));

        dropDownResult = dropDown.value;

        // console.log(dropDown.value);
        if (dropDownResult == "furniture") {
            document.getElementById("furniture-form").classList.add("block");
        }
        else if (dropDownResult == "electronic") {
            document.getElementById("electronic-form").classList.add("block");
        }
        else if (dropDownResult == "food") {
            document.getElementById("food-form").classList.add("block");
        }


    });
    var addItemUrl = "https://localhost:7207/api/Item/items";
    itemDialog.addEventListener("submit", async function (event) {
        event.preventDefault();
        var form = document.getElementsByClassName("item-form block")[0];
        var item = "";
        if (dropDownResult == "furniture") {
            item = furnitureToJson(form, dropDownResult);
        }
        else if (dropDownResult == "food") {
            item = foodToJson(form, dropDownResult);
        }
        else if (dropDownResult == "electronic") {
            item = electronicToJson(form, dropDownResult);
        }
        result = await fetch(addItemUrl,
            {
                method: "POST",
                body: item,
                headers: {
                    "Content-Type": "application/json",
                }
            });

        console.log(result.ok, result.status);
        if (result.ok) {
            console.log(11);
            itemDialog.close();
            console.log("submited");
        }
    });

    // dropDown.addEventListener("change", function () {
    // itemDialog.addEventListener("close", function (event) {
    //     console.log(itemDialog.returnValue);
    // });
}
addItem();