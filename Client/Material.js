export class Material
{
    constructor( id, amount, dateOfPouring, name, color)
    {
        this.id = id;
        this.name = name;
        this.color = color;
        this.amount = amount;
        this.dateOfPouring = dateOfPouring;
    }

     async Displayinfo(host)
    {

        const displayContainer = document.createElement("div");
        displayContainer.classList.add("display-container");
        host.appendChild(displayContainer);

        const materialDisplay = document.createElement("label");
        materialDisplay.classList.add("mat-label");
        materialDisplay.innerHTML = "Material: " + this.name;
        displayContainer.appendChild(materialDisplay);

        const colorDisplay = document.createElement("label");
        colorDisplay.classList.add("mat-label");
        colorDisplay.innerHTML = "Color: " + this.color;
        displayContainer.appendChild(colorDisplay);

        const amountDisplay = document.createElement("label");
        amountDisplay.classList.add("mat-label");
        amountDisplay.innerHTML = "Amount: " + this.amount + " kg";
        displayContainer.appendChild(amountDisplay);
    }
}