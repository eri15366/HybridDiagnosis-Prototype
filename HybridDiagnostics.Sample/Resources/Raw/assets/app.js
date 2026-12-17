async function invokeNETErrorTest() {
    const status = document.getElementById("sendStatus");

    try {
        await invokeDotNetTracked("ThrowTestNETErrorAsync", []);
        status.textContent = "Unexpected: test returned without an error.";

    } catch (error) {
        status.textContent = "The .NET test threw as intended. See Diagnostics for details.";
    }
    
}

async function TestJSLongFunction() {
    await new Promise(resolve => setTimeout(resolve, 5000));
}


async function throwTestJSErrorAsync() {
    await new Promise(resolve => setTimeout(resolve, 100));

    throw new Error("Deliberate JavaScript failure");
}

function focusSurveyNote() {
    const input = document.getElementById("surveyNote");

    if (!input.checkVisibility()) return;

    input.focus();
    if (document.activeElement !== input) {
        throw new Error("Survey note input did not receive DOM focus");
    }
}


function showSurveyName(surveyName) {
    const output = document.getElementById("surveyNameOutput");
    output.textContent = surveyName;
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