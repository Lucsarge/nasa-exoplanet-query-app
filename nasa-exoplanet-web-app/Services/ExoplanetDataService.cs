using nasa_exoplanet_shared;

namespace nasa_exoplanet_web_app.Services {
    public class ExoplanetDataService {
        private readonly HttpClient _httpClient;

        public ExoplanetDataService(HttpClient httpClient) {
            _httpClient = httpClient;
        }

        public async Task<IQueryable<string>> GetUniqueColumnValuesAsync(string columnName) {
            string requestString = ExoplanetTAPHelper.GetPSUniqueColumnValuesRequestString(columnName, ExoplanetTAPHelper.FORMAT_CSV);
            string response = await _httpClient.GetStringAsync(requestString);
            string[] values = response.Split('\n', StringSplitOptions.RemoveEmptyEntries);
            if (columnName != ExoplanetTAPHelper.DISC_YEAR) { // discovery year is an integer, so it doesn't have double quotes around it
                values = values.Select(s => s.Substring(1, s.Length - 2)).ToArray(); // remove the double quotes around each element
            }
            values[0] = ExoplanetTAPHelper.NOT_SPECIFIED; // replace the first element (the column name) with "N/S"
            return values.AsQueryable();
        }

        public async Task<IQueryable<ExoPlanetData>> GetDataAsync() {
            string requestString = ExoplanetTAPHelper.GetPSFilteredResultsRequestString(ExoplanetTAPHelper.NOT_SPECIFIED, ExoplanetTAPHelper.NOT_SPECIFIED, ExoplanetTAPHelper.NOT_SPECIFIED, ExoplanetTAPHelper.NOT_SPECIFIED);
                        var data = await _httpClient.GetFromJsonAsync<List<ExoPlanetData>>(requestString);
            return data.AsQueryable();
        }
    }
}
