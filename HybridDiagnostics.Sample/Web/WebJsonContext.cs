using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace HybridDiagnostics.Sample
{
    // Generate JSON conversion instructions for a C# string 
    // Partial allows compiler generated code to supply rest of code
    [JsonSerializable(typeof(string))]
    internal partial class WebJsonContext : JsonSerializerContext
    {
    }
}
