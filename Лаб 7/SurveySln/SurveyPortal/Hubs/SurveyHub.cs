using Microsoft.AspNetCore.SignalR;
using System.Collections.Generic;

namespace SurveyPortal.Hubs
{
    public class SurveyHub : Hub
    {
        // Static storage for survey responses (in-memory for demo purposes)
        private static Dictionary<long, List<Dictionary<string, string>>> _responses = new();

        // Method called by client to submit survey responses
        public async Task SendResponse(long surveyId, Dictionary<string, string> answers)
        {
            // Store the response
            if (!_responses.ContainsKey(surveyId))
            {
                _responses[surveyId] = new List<Dictionary<string, string>>();
            }
            _responses[surveyId].Add(answers);

            // Calculate results
            var results = CalculateResults(surveyId);

            // Broadcast results to all connected clients
            await Clients.All.SendAsync("ReceiveResults", surveyId, results);
        }

        // Method called by client to get current results
        public Dictionary<string, Dictionary<string, int>> GetResults(long surveyId)
        {
            return CalculateResults(surveyId);
        }

        // Calculate results from stored responses
        public static Dictionary<string, Dictionary<string, int>> CalculateResults(long surveyId)
        {
            var results = new Dictionary<string, Dictionary<string, int>>();
            if (!_responses.ContainsKey(surveyId)) return results;

            foreach (var response in _responses[surveyId])
            {
                foreach (var kvp in response)
                {
                    var questionId = kvp.Key;
                    var answer = kvp.Value;

                    if (!results.ContainsKey(questionId))
                    {
                        results[questionId] = new Dictionary<string, int>();
                    }
                    if (!results[questionId].ContainsKey(answer))
                    {
                        results[questionId][answer] = 0;
                    }
                    results[questionId][answer]++;
                }
            }
            return results;
        }
    }
}