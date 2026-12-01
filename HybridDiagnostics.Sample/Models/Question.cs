using System;
using System.Collections.Generic;
using System.Text;

using SQLite;

namespace HybridDiagnostics.Sample.Models
{
    public enum QuestionType
    {
        Text,
        Rating
    }


    public class Question
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public int SurveyId { get; set; }

        public string Name { get; set; } = "";

        public string Description { get; set; } = "";

        public QuestionType Type { get; set; }
    }
}


