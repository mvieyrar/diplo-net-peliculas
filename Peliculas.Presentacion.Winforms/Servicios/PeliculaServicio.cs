using Newtonsoft.Json;
using Peliculas.Core.Dtos;
using System.Net.Http;
using System.Windows.Forms;

namespace Peliculas.Presentacion.Winforms.Servicios
{
    internal class PeliculaServicio
    {
        string url = "https://localhost:7036/api/Peliculas/";
        private readonly HttpClient _httpClient = new HttpClient();
        public PeliculaServicio()
        {

        }

        public async Task<List<PeliculaDto>> ObtenerPeliculasAsync()
        {
            var client = new HttpClient();
            var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.Add("accept", "text/plain");
            var response = await client.SendAsync(request);
            if (response.IsSuccessStatusCode)
            {
                Console.WriteLine(await response.Content.ReadAsStringAsync());
                var xdata = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<PeliculaDto>>(await response.Content.ReadAsStringAsync());
            }
            else
                throw new Exception();
        }

        internal async Task<byte[]> ObtenerImagenAsync(int peliculaId)
        {
            string ruta = url + peliculaId + "/imagenes";
            using var httpClient = new HttpClient();

            return await httpClient.GetByteArrayAsync(url);
        }

        internal async Task<Stream> ObtenerStreamDeImagenAsync(int peliculaId)
        {
            Stream stream1;
            string imageUrl = url + peliculaId + "/imagenes";
            using (var response = await _httpClient.GetAsync(imageUrl))
            {
                response.EnsureSuccessStatusCode();
                using (var stream = await response.Content.ReadAsStreamAsync())
                {
                    stream1 = stream;
                }
            }

            return stream1;
        }

        public async Task<Image> ObtenerImageAsync(int peliculaId)
        {
            string imageUrl = url + peliculaId + "/imagenes";
            using (var response = await _httpClient.GetAsync(imageUrl))
            {
                if (response.IsSuccessStatusCode)
                    using (var stream = await response.Content.ReadAsStreamAsync())
                    {
                        return Image.FromStream(stream);
                    }
                else
                    return null;
            }
        }
    }
}
