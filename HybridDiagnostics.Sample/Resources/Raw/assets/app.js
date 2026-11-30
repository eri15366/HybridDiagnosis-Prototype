function showMessage(message) {
    const output = document.getElementById("nativeMessage");
    output.textContent = message;
}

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