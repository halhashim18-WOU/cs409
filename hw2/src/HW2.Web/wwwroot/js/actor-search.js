const searchForm = document.querySelector("#actor-search-form");
const nameInput = document.querySelector("#actor-name");
const searchStatus = document.querySelector("#actor-search-status");
const searchResults = document.querySelector("#actor-search-results");
const searchPagination = document.querySelector("#actor-search-pagination");
const showsSection = document.querySelector("#actor-shows-section");
const showsHeading = document.querySelector("#actor-shows-heading");
const showsStatus = document.querySelector("#actor-shows-status");
const showsContainer = document.querySelector("#actor-shows");
const actorPageSize = 20;

// Start each submitted name on page one without reloading the Home page.
searchForm.addEventListener("submit", async (event) => {
    event.preventDefault();

    const name = nameInput.value.trim();
    if (!name) {
        searchStatus.textContent = "Enter an actor's name.";
        return;
    }

    await loadActorPage(name, 1);
});

async function loadActorPage(name, page) {
    clearActorSelection();
    searchResults.replaceChildren();
    searchPagination.replaceChildren();
    searchStatus.textContent = "Searching...";

    const parameters = new URLSearchParams({
        name,
        page: page.toString(),
        pageSize: actorPageSize.toString()
    });

    try {
        const response = await fetch(`/api/search/actor?${parameters}`);
        if (!response.ok) {
            throw new Error("The actor search request failed.");
        }

        const result = await response.json();
        if (result.items.length === 0) {
            searchStatus.textContent = "No matching actors were found.";
            return;
        }

        searchStatus.textContent = `${result.totalCount} matching actor${result.totalCount === 1 ? "" : "s"} found.`;
        result.items.forEach(addActorButton);
        addPaginationControls(name, result);
    } catch (error) {
        searchStatus.textContent = "The actor search could not be completed. Please try again.";
        console.error(error);
    }
}

function addActorButton(actor) {
    const button = document.createElement("button");
    button.type = "button";
    button.className = "list-group-item list-group-item-action py-1 px-2 small";
    button.textContent = actor.fullName;
    button.addEventListener("click", () => loadActorShows(actor));
    searchResults.append(button);
}

function addPaginationControls(name, result) {
    if (result.totalPages <= 1) {
        return;
    }

    const previousButton = createPageButton("Previous", !result.hasPreviousPage);
    previousButton.addEventListener("click", () => loadActorPage(name, result.page - 1));

    const pageLabel = document.createElement("span");
    pageLabel.textContent = `Page ${result.page} of ${result.totalPages}`;

    const nextButton = createPageButton("Next", !result.hasNextPage);
    nextButton.addEventListener("click", () => loadActorPage(name, result.page + 1));

    searchPagination.append(previousButton, pageLabel, nextButton);
}

function createPageButton(label, disabled) {
    const button = document.createElement("button");
    button.type = "button";
    button.className = "btn btn-sm btn-outline-secondary";
    button.textContent = label;
    button.disabled = disabled;
    return button;
}

// Use the selected database ID to retrieve the actor's shows without a page reload.
async function loadActorShows(actor) {
    showsSection.classList.remove("d-none");
    showsHeading.textContent = `Shows featuring ${actor.fullName}`;
    showsStatus.textContent = "Loading shows...";
    showsContainer.replaceChildren();

    try {
        const response = await fetch(`/api/actor/shows?personId=${actor.id}`);
        if (!response.ok) {
            throw new Error("The actor shows request failed.");
        }

        const shows = await response.json();
        if (shows.length === 0) {
            showsStatus.textContent = "No shows were found for this actor.";
            return;
        }

        showsStatus.textContent = "";
        shows.forEach(addShowCard);
    } catch (error) {
        showsStatus.textContent = "The shows could not be loaded. Please try again.";
        console.error(error);
    }
}

function addShowCard(show) {
    const card = document.createElement("article");
    card.className = "border-top py-2";

    const body = document.createElement("div");

    const title = document.createElement("h3");
    title.className = "h6 mb-1";
    title.textContent = `${show.title} (${show.releaseYear})`;

    const details = document.createElement("p");
    details.className = "small mb-1 text-body-secondary";
    const displayType = show.showType === "SHOW" ? "TV SHOW" : show.showType;
    details.textContent = [
        displayType,
        show.ageCertification || "Not rated",
        `${show.runtime} minutes`
    ].join(" · ");

    const description = document.createElement("p");
    description.className = "small mb-1";
    description.textContent = show.description || "No description available.";

    const directors = document.createElement("p");
    directors.className = "small mb-0";
    directors.textContent = `Director${show.directors.length === 1 ? "" : "s"}: ${show.directors.length ? show.directors.join(", ") : "Not listed"}`;

    const ratings = document.createElement("p");
    ratings.className = "small mb-0";
    ratings.textContent = `IMDb: ${formatRating(show.imdbScore)} · TMDB: ${formatRating(show.tmdbScore)}`;

    body.append(title, details, description, directors, ratings);
    card.append(body);
    showsContainer.append(card);
}

function formatRating(rating) {
    return rating === null ? "Not available" : rating.toFixed(1);
}

function clearActorSelection() {
    showsSection.classList.add("d-none");
    showsHeading.textContent = "";
    showsStatus.textContent = "";
    showsContainer.replaceChildren();
}
