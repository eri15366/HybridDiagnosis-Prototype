// enums for phase and severity
const phase = { started: 0, completed: 1, failed: 2 };
const severity = { debug: 0, error: 2 };

function toTimeSpan(milliseconds) {
    const rounded = Math.round(milliseconds);
    const days = Math.floor(rounded / 86400000);
    const clock = new Date(rounded % 86400000).toISOString().slice(11, 23);

    return `${days}.${clock}`;

}

// When reporting - send the report to dot net receiver
async function report(entry) {
    try {
        await window.HybridWebView.InvokeDotNet("RecordDiagnosticAsync", [entry]);
    } catch (error) {
        console.error("Diagnostic reporting failed", error);
    }
}

// Create event, report and then perform the method invoke in dotnet
async function invokeDotNetTracked(methodName, parameters = []) {
    const callId = crypto.randomUUID();

    function createEvent(eventPhase, level, message, elapsed = null) {
        return {
            Timestamp: new Date().toISOString(),
            Source: "js -> .NET",
            Operation: methodName,
            CallId: callId,
            DiagnosticPhase: eventPhase,
            DiagnosticSeverity: level,
            Message: message,
            ElapsedTime: elapsed === null ? null : toTimeSpan(elapsed)
        };
    }

    await report(createEvent(phase.started, severity.debug, "Start from js"));

    const start = performance.now();

    let result;
    
    try {
        result = await window.HybridWebView.InvokeDotNet(methodName, parameters);

    } catch (error) {
        const elapsed = performance.now() - start;
        const details = error instanceof Error ? (error.stack ?? error.message) : String(error);

        await report(createEvent(phase.failed, severity.error, details, elapsed));

        throw error;
    }

    const duration = performance.now() - start;

    await report(createEvent(phase.completed, severity.debug, "Completed from js", duration));

    return result;
}
