using System;
using System.Collections.Generic;
using System.Text;

namespace QuizApp.Domain.Exceptions
{
    public sealed class QuizNotEditableException : DomainException
    {
        public QuizNotEditableException()
            : base("The Quiz is not Editable")
        {
        }
    }
}

