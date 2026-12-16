using QuizApp.Domain.Exceptions;
using QuizApp.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuizApp.Domain.Entities
{
    public class QuizAttempt
    {
        /*
         Represents a user's attempt at taking a Quiz.
         */

        // Private setter properties :
        public int Id { get; private set; }
        public string PublicCode { get; private set; } = string.Empty;
        public int QuizId { get; private set; }
        public string UserId { get; private set; } = string.Empty;
        public DateTime StartedAt { get; private set; }
        public DateTime ExpiresAt { get; private set; }
        public DateTime? CompletedAt { get; private set; }
        public int Score { get; private set; }
        public int MaxScore { get; private set; }
        public Quiz Quiz { get; private set; } = null!;
        public ICollection<AttemptAnswer> Answers { get; private set; } = new List<AttemptAnswer>();

        //  -------------------------------------------------------------------------------------------------------

        // Constructors: 
        private QuizAttempt()
        {
        }

        public QuizAttempt(int quizId,string userId,DateTime startedAt,DateTime expiresAt,int maxScore)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(userId);

            if (quizId <= 0)
                throw new ArgumentOutOfRangeException(nameof(quizId));

            if (expiresAt <= startedAt)
                throw new ArgumentException("The expiration time must be after the start time.",
                    nameof(expiresAt));

            if (maxScore < 0)
                throw new ArgumentOutOfRangeException(nameof(maxScore));

            PublicCode = CodeGenerator.Generate();
            QuizId = quizId;
            UserId = userId.Trim();
            StartedAt = startedAt;
            ExpiresAt = expiresAt;
            MaxScore = maxScore;
        }

        //  -------------------------------------------------------------------------------------------------------

        // Domain methods
        public bool IsCompleted => CompletedAt.HasValue;

        public void Expire(DateTime now)
        {
            if (IsCompleted)
                return;

            if (now < ExpiresAt)
                throw new AttemptNotExpiredException();

            CompletedAt = now;
        }

        public void Complete(int score, IEnumerable<AttemptAnswer> answers)
        {
            ArgumentNullException.ThrowIfNull(answers);

            if (IsCompleted)
                throw new AttemptAlreadyCompletedException();

            var now = DateTime.UtcNow;
            if (now >= ExpiresAt)
                throw new AttemptExpiredException();

            if (score < 0 || score > MaxScore)
                throw new ArgumentOutOfRangeException(nameof(score));

            var answerList = answers.ToList();


            if (MaxScore > 0 && answerList.Count == 0)
                throw new EmptySubmissionException();

            Answers.Clear();
            foreach (var answer in answerList)
            {
                ArgumentNullException.ThrowIfNull(answer);
                Answers.Add(answer);
            }

            Score = score;
            CompletedAt = DateTime.UtcNow;
        }


    }
}


