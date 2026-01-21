using sotrudniktest.model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sotrudniktest.services
{
    public interface ITestService
    {
        List<Question> GetQuestions(string topic, int count);
        int CalculateScore(List<Question> questions, List<List<int>> userAnswer);
        List<TestResult> GetTestResult(string topic, int count);
        int GetUserRank(string topic, string topicLogin);
        List<string> GetAvalibleTopic();
    }
}
