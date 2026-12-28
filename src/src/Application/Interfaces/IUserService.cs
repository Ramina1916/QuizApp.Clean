using System;
using System.Collections.Generic;
using System.Text;

namespace QuizApp.Application.Interfaces
{
    public interface IUserService
    {
        Task<Dictionary<string, string>> GetNamesByIdsAsync(IEnumerable<string> userIds);
    }
}
