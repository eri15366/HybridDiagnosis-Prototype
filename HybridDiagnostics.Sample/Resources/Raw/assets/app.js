async function throwDiagnosticError() {
    await new Promise(resolve => setTimeout(resolve, 100));

    throw new Error("Deliberate JS failure");
}


function focusSurveyNote() {
    const input = document.getElementById("surveyNote");

    if (!input.checkVisibility()) return;

    input.focus();
    if (document.activeElement !== input) {
        throw new Error("Survey note input did not receive DOM focus");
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
        // await window.HybridWebView.InvokeDotNet("ReceiveMessageAsync", [message]);
        await invokeDotNetTracked("ReceiveMessageAsync", [message]);
        status.textContent = "Message sent successfully.";

    } catch (error) {
        status.textContent = `Failed to send message: ${String(error)}`;
    }
});