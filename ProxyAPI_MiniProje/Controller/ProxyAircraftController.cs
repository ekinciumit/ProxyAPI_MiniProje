using Microsoft.AspNetCore.Mvc;

namespace ProxyAPI_MiniProje.Controller
{

    [ApiController]
    [Route("api/[controller]")]
    public class ProxyAircraftController : ControllerBase
    {
        private readonly IHttpClientFactory _httpFactory;
        private readonly ILogger<ProxyAircraftController> _logger;

        public ProxyAircraftController(IHttpClientFactory httpFactory, ILogger<ProxyAircraftController> logger)
        {
            _httpFactory = httpFactory;
            _logger = logger;
        }

        // Uygulamanın kendi base adresini dinamik al
        private string BaseUri =>
            $"{Request.Scheme}://{Request.Host}"; // örn: https://localhost:5001

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var client = _httpFactory.CreateClient();
            _logger.LogInformation("Proxy → GET {Url}", $"{BaseUri}/api/aircraft");
            var resp = await client.GetAsync($"{BaseUri}/api/aircraft");
            var body = await resp.Content.ReadAsStringAsync();
            return Content(body, "application/json");
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var client = _httpFactory.CreateClient();
            var resp = await client.GetAsync($"{BaseUri}/api/aircraft/{id}");
            var body = await resp.Content.ReadAsStringAsync();
            return StatusCode((int)resp.StatusCode, body);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] object payload)
        {
            var client = _httpFactory.CreateClient();
            var resp = await client.PostAsJsonAsync($"{BaseUri}/api/aircraft", payload);
            var body = await resp.Content.ReadAsStringAsync();
            return StatusCode((int)resp.StatusCode, body);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] object payload)
        {
            var client = _httpFactory.CreateClient();
            var resp = await client.PutAsJsonAsync($"{BaseUri}/api/aircraft/{id}", payload);
            var body = await resp.Content.ReadAsStringAsync();
            return StatusCode((int)resp.StatusCode, body);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var client = _httpFactory.CreateClient();
            var resp = await client.DeleteAsync($"{BaseUri}/api/aircraft/{id}");
            return StatusCode((int)resp.StatusCode);
        }
    }
}
