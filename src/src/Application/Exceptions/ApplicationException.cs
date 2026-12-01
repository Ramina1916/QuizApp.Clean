using System;
using System.Collections.Generic;
using System.Text;

namespace QuizApp.Application.Exceptions
{
    public abstract class BaseApplicationException : Exception
    {
        protected BaseApplicationException(string message) : base(message)
        {
        }
    }
}
