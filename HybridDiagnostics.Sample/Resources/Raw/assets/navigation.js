let currentPage = "homeScreen";

// function changePage(currentPageId, nextPageId) {
//     const currentScreen = document.getElementById(currentPageId);
//     const nextScreen = document.getElementById(nextPageId);

//     if (!currentScreen || !nextScreen) {
//         throw new Error("Navigation screen not found");
//     }

//     currentScreen.hidden = true;
//     nextScreen.hidden = false;
//     currentPage = nextPageId;
// }

function getNavigationState() {
    return {
        currentPage,
        canGoBack: currentPage === "inputScreen"
    };
}

function changePage(currentPageId, nextPageId) {
    document.getElementById(currentPageId).hidden = true;
    document.getElementById(nextPageId).hidden = false;
    currentPage = nextPageId;

}

function performHeaderAction(action) {
    switch (action) {
        case "next":
            changePage("homeScreen", "inputScreen");
            break;
        case "back":
            changePage("inputScreen", "homeScreen");
            break;
        default:
            throw new Error(`Unknown navigation action: ${action}`);
    }
}
