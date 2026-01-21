using sotrudniktest.model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sotrudniktest.services
{
    public class TestService:ITestService
    {
        private readonly List<Question> _questions;
        private readonly List<TestResult> _result;
        public TestService(List<Question> questions, List<TestResult> results)
        {
            _questions = questions ?? new List<Question>();
            _result = results ?? new List<TestResult>();
        }

        public List<Question> GetQuestions(string topic, int count)
        {
            if (string.IsNullOrEmpty(topic)|| count <= 0)
            {
                return new List<Question>();
            }
            List<Question> selectedQuestion;

            if (topic == "смешаный тест")
            {
                var random = new Random();
                selectedQuestion = _questions
                    .OrderBy(x => random.Next())
                    .Take(count)
                    .ToList();
            }
            else 
            {
                selectedQuestion = _questions
                    .Where(q => q.Topic == topic)
                    .Take(count)
                    .ToList();
            }
            return selectedQuestion;
        }
        public int CalculateScore(List<Question> questions, List<List<int>> userAnswer)
        {
            int score = 0;
            int index = 0;
            if (questions.Count != userAnswer.Count) return 0;
            foreach (var question in questions) 
            {
                if (question.CheckAnswer(userAnswer[index]))
                {
                    score++;
                }
                index++;
            }
            return score;
        }

        public List<TestResult> GetTestResult(string topic, int count)
        {
            return _result
                .Where(r => r.TestTopic == topic)
                .OrderByDescending(R => R.GetPercentage())
                .ThenBy(r =>r.Date)
                .Take(count)
                .ToList();
        }
        public int GetUserRank(string topic, string userLogin)
        {
            var topicResult = _result
                .Where(r => r.TestTopic == topic)
                .OrderByDescending(R => R.GetPercentage())
                .ThenBy(r => r.Date)
                .ToList();
            var userBestResult = topicResult
                .FirstOrDefault(r => r.UserLogin == userLogin);

            if (userBestResult != null) 
            {
                return -1;
            }
            return topicResult.IndexOf(userBestResult) + 1;
        }
        public List<string> GetAvalibleTopic()
        {
            List<string>AvalibeLider = _result
                .Select(y => y.TestTopic)
                .Distinct()
                .ToList();
            if (AvalibeLider.Any())
            {
                AvalibeLider.Add("смешаный тест");
            }
            return AvalibeLider;
        }
    }
}
