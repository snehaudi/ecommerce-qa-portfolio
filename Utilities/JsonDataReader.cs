using Newtonsoft.Json.Linq;

namespace ECommerceAutomation.Utilities
{
    public class JsonDataReader
    {
        // Store the loaded JSON test data
        private readonly JObject TestData;
        // Load the JSON test data file
        public JsonDataReader()
        {
            // Get the path of the JSON file in the output directory
            string filePath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "TestData",
                "TestData.json"
            );

            // Read the JSON file content
            string jsonContent = File.ReadAllText(filePath);
            // Deserialize the JSON content into a JObject
            TestData = JObject.Parse(jsonContent);
        }

        // Retrieve test data using the provided section and scenario names
        public string GetTestData(string section, string scenario, string key)
        {
            JToken? value = string.IsNullOrWhiteSpace(scenario)
                ? TestData[section]?[key]
                : TestData[section]?[scenario]?[key];

            return value?.ToString() ?? string.Empty;
        }

    }
}