using System;
using System.Collections.Generic;
using System.Text;

namespace QuizApp.Application.DTOs.Auth
{
    public record AuthResult(
        bool Succeeded,
        string? Token = null,
        bool IsLockedOut = false,
        IReadOnlyList<string>? Errors = null)
    {
        public static AuthResult Success(string token) => new(true, token);
        public static AuthResult LockedOut() => new(false, IsLockedOut: true);
        public static AuthResult Failed(params string[] errors) => new(false, Errors: errors);
    }
}
