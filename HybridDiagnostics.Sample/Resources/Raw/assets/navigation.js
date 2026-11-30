let currentPage = "homeScreen";

function changePage(currentPageId, nextPageId) {
    const currentScreen = document.getElementById(currentPageId);
    const nextScreen = document.getElementById(nextPageId);

    if (!currentScreen || !nextScreen) {
        throw new Error("Navigation screen not found");
    }

    currentScreen.hidden = true;
    nextScreen.hidden = false;
    currentPage = nextPageId;
}

function getNavigationState() {
    return {
        currentPage,
        canGoBack: currentPage === "inputScreen"
    };
}