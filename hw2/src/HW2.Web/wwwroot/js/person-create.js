const personForm = document.querySelector("#person-create-form");
const justWatchPersonIdInput = document.querySelector("#just-watch-person-id");
const actorFullNameInput = document.querySelector("#actor-full-name");
const submitButton = document.querySelector("#person-create-submit");
const resultContainer = document.querySelector("#person-create-result");

personForm.addEventListener("submit", async (event) => {
    event.preventDefault();

    const request = {
        justWatchPersonId: Number.parseInt(justWatchPersonIdInput.value, 10),
        fullName: actorFullNameInput.value.trim()
    };

    setResult("Saving...", "text-body-secondary");
    submitButton.disabled = true;

    try {
        const response = await fetch("/api/actor", {
            method: "PUT",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(request)
        });

        const body = await response.json();

        if (!response.ok) {
            setResult(readValidationErrors(body), "text-danger");
            return;
        }

        const action = body.created ? "Created" : "Updated";
        setResult(
            `${action} ${body.fullName} (JustWatch ID ${body.justWatchPersonId}).`,
            "text-success");
    } catch {
        setResult("The actor could not be saved. Try again.", "text-danger");
    } finally {
        submitButton.disabled = false;
    }
});

function readValidationErrors(problem) {
    if (!problem.errors) {
        return problem.title ?? "Check the entered values and try again.";
    }

    return Object.values(problem.errors).flat().join(" ");
}

function setResult(message, className) {
    resultContainer.textContent = message;
    resultContainer.className = `mt-3 ${className}`;
}
