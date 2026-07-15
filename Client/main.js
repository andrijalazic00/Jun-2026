    import { Material } from "./Material.js";

    const local = 'http://localhost:5134';

    const host = document.body;

    const mainDiv = document.createElement("div");
    mainDiv.classList.add("main-div");
    host.appendChild(mainDiv);

    const mainHeader = document.createElement("h1");
    mainHeader.classList.add("main-header");
    mainHeader.innerHTML= "Upravljanje silosima";
    mainDiv.appendChild(mainHeader);

    const silosSelect = document.createElement("select");
    silosSelect.classList.add("silos-select");
    mainDiv.appendChild(silosSelect);

    const defaultOption = document.createElement("option");
    defaultOption.classList.add("silos-option");
    defaultOption.text = "Izaberite silos";
    defaultOption.value = "";
    silosSelect.appendChild(defaultOption);

    const silolsFetch  = await fetch(`${local}/Silos/FetchSiloses`);
    const silosRes = await silolsFetch.json();

    for( const s of silosRes)
    {
        const silosOption = document.createElement("option");
        silosOption.classList.add("silos-option");
        silosOption.text = s.name;
        silosOption.value = s.id;
        silosSelect.appendChild(silosOption);

    }

        const silosDiv = document.createElement("div");
        silosDiv.classList.add("silos-div");
        mainDiv.appendChild(silosDiv);


    // Left side of the silos div
        const silosLeftDiv = document.createElement("div");
        silosLeftDiv.classList.add("silos-left-div");
        silosDiv.appendChild(silosLeftDiv);

        const silosDisplay = document.createElement("div");
        silosDisplay.classList.add("silos-display");
        silosLeftDiv.appendChild(silosDisplay);

        silosSelect.addEventListener("change", refreshSilosDisplay);


    // Right side of the silos div
        const silosRightDiv = document.createElement("div");
        silosRightDiv.classList.add("silos-right-div");
        silosDiv.appendChild(silosRightDiv);

        const silosRightHeader = document.createElement("h4");
        silosRightHeader.classList.add("silos-right-header");
        silosRightHeader.innerHTML = "Novi materijal";
        silosRightDiv.appendChild(silosRightHeader);

        const silosRightForm = document.createElement("form");
        silosRightForm.classList.add("silos-right-form");
        silosRightDiv.appendChild(silosRightForm);

        const MaterialLabel = document.createElement("label");
        MaterialLabel.classList.add("material-label");
        MaterialLabel.innerHTML = "Materijal";
        silosRightForm.appendChild(MaterialLabel);

        const MaterialInput = document.createElement("select");
        MaterialInput.classList.add("material-input");
        silosRightForm.appendChild(MaterialInput);

        const materialFetch = await fetch(`${local}/Material/FetchMaterials`);
        const materialRes = await materialFetch.json();

        for(const m of materialRes)
        {
            const materialOption = document.createElement("option");
            materialOption.classList.add("material-option");
            materialOption.text = m.name;
            materialOption.value = m.id;
            MaterialInput.appendChild(materialOption);
        }

        const QuantityLabel = document.createElement("label");
        QuantityLabel.classList.add("material-label");
        QuantityLabel.innerHTML = "Količina";
        silosRightForm.appendChild(QuantityLabel);

        const QuantityInput = document.createElement("input");
        QuantityInput.classList.add("material-input");
        QuantityInput.type = "number";
        silosRightForm.appendChild(QuantityInput);

        const DateLabel = document.createElement("label");
        DateLabel.classList.add("material-label");
        DateLabel.innerHTML = "Datum";
        silosRightForm.appendChild(DateLabel);

        const DateInput = document.createElement("input");
        DateInput.classList.add("material-input");
        DateInput.type = "datetime-local";
        silosRightForm.appendChild(DateInput);

        const SubmitButton = document.createElement("button");
        SubmitButton.classList.add("submit-button");
        SubmitButton.type = "submit";
        SubmitButton.innerHTML = "Dodaj";
        silosRightForm.appendChild(SubmitButton);

        SubmitButton.addEventListener("click", async (event) => {
            event.preventDefault();
            const selectedSilosId = silosSelect.value;
            const selectedMaterialId = MaterialInput.value;
            const quantity = QuantityInput.value;
            const date = new Date(DateInput.value);

            const response = await fetch(`${local}/Content/AddContents/${selectedSilosId}/${selectedMaterialId}/${quantity}/${date.toISOString()}`, {
                method: "POST"
            });

            if (response.ok) {
                alert("Materijal je uspešno dodat u silos.");
                refreshSilosDisplay();
            } else {
                alert("Došlo je do greške prilikom dodavanja materijala u silos.");
            }
            });

        async function refreshSilosDisplay()
        {
        const selectedSilosId = silosSelect.value;
        const silosDetailsFetch = await fetch(`${local}/Silos/FetchContentsInSilo/${selectedSilosId}`);
        const silosDetailsRes = await silosDetailsFetch.json();
        
        
            while(silosDisplay.hasChildNodes())
            {
                const lchild = silosDisplay.lastChild;
                silosDisplay.removeChild(lchild);
            }
    
                for(const m of silosDetailsRes)
                    {
        
                        const materialDisplay = new Material(m.id, m.amount, m.DateOfPouring, m.materialPoured.name, m.materialPoured.color);
                        await materialDisplay.Displayinfo(silosDisplay);
                        
                    } 
        }