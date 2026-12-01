using System;
using System.Collections.Generic;
using System.Text;

using SQLite;

namespace HybridDiagnostics.Sample.Models
{
    public class Survey
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string Name { get; set; } = "";

        public string Description { get; set; } = "";

        //public List<Question> Questions { get; set; } = [];
    }
}
