

function changePage(currentPageId, nextPageId) {
    document.getElementById(currentPageId).hidden = true;
    document.getElementById(nextPageId).hidden = false;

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



function showNativeMessage(message) {
    const output = document.getElementById("nativeMessage");
    output.textContent = message;
}

// Handler for the send message from web to .NET
document.getElementById("sendToNative").addEventListener("click", async () => {
    const message = document.getElementById("webMessage").value;
    const status = document.getElementById("sendStatus");

    try {
        await window.HybridWebView.InvokeDotNet("ReceiveMessageAsync", [message]);
        status.textContent = "Message sent successfully.";
    } catch (error) {
        status.textContent = `Failed to send message: ${String(error)}`;
    }
});