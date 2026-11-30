using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace HybridDiagnostics.Sample
{
    [JsonSerializable(typeof(string))]
    internal partial class WebJsonContext : JsonSerializerContext
    {
    }
}
