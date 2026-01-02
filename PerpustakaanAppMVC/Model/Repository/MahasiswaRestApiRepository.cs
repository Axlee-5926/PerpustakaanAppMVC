using PerpustakaanAppMVC.Model.Entity;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace PerpustakaanAppMVC.Model.Repository
{
    public class MahasiswaRestApiRepository
    {
        private readonly string _baseUrl = "http://latihan.coding4ever.net:5555/";
        private RestClient _client;
        string endpoint = "api/mahasiswa";

        public MahasiswaRestApiRepository()
        {
            _client = new RestClient(_baseUrl);
        }

        // ============================
        // READ ALL
        // GET: api/mahasiswa
        // ============================
        public List<Mahasiswa> ReadAll()
        {
            var request = new RestRequest("api/mahasiswa", Method.GET);
            var response = _client.Execute<List<Mahasiswa>>(request);

            if (response.StatusCode == System.Net.HttpStatusCode.OK)
                return response.Data;

            return new List<Mahasiswa>();
        }

        // ============================
        // READ BY NAMA
        // GET: api/mahasiswa?nama=...
        // ============================
        public List<Mahasiswa> ReadByNama(string nama)
        {
            var request = new RestRequest("api/mahasiswa", Method.GET);
            request.AddParameter("nama", nama);

            var response = _client.Execute<List<Mahasiswa>>(request);

            if (response.StatusCode == System.Net.HttpStatusCode.OK)
                return response.Data;

            return new List<Mahasiswa>();
        }

        // ============================
        // CREATE
        // POST: api/mahasiswa
        // Body: Mahasiswa (JSON)
        // ============================
        public bool Create(Mahasiswa mhs)
        {
            var request = new RestRequest("api/mahasiswa", Method.POST);
            request.AddJsonBody(mhs);

            var response = _client.Execute(request);
            return response.StatusCode == System.Net.HttpStatusCode.Created;
        }

        // ============================
        // UPDATE
        // PUT: api/mahasiswa/{npm}
        // Body: Mahasiswa (JSON)
        // ============================
        public bool Update(Mahasiswa mhs)
        {
            var request = new RestRequest($"api/mahasiswa/{mhs.Npm}", Method.PUT);
            request.AddJsonBody(mhs);

            var response = _client.Execute(request);
            return response.StatusCode == System.Net.HttpStatusCode.OK;
        }

        // ============================
        // DELETE
        // DELETE: api/mahasiswa/{npm}
        // ============================
        public bool Delete(string npm)
        {
            var request = new RestRequest($"api/mahasiswa/{npm}", Method.DELETE);
            var response = _client.Execute(request);

            return response.StatusCode == System.Net.HttpStatusCode.OK;
        }
    }
}