using System;
using System.Collections.Generic;

using PerpustakaanAppMVC.Model.Entity;
using PerpustakaanAppMVC.Model.Repository;
using PerpustakaanAppMVC.Model.Context;

namespace PerpustakaanAppMVC.Controller
{
    public class MahasiswaController
    {
        public List<Mahasiswa> ReadByNama(string nama)
        {
            var repo = new MahasiswaRestApiRepository();
            return repo.ReadByNama(nama);
        }

        public List<Mahasiswa> ReadAll()
        {
            var repo = new MahasiswaRestApiRepository();
            return repo.ReadAll();
        }

        public int Create(Mahasiswa mhs)
        {
            if (string.IsNullOrEmpty(mhs.Npm))
                throw new ArgumentException("NPM harus diisi !!!");

            if (string.IsNullOrEmpty(mhs.Nama))
                throw new ArgumentException("Nama harus diisi !!!");

            if (string.IsNullOrEmpty(mhs.Angkatan))
                throw new ArgumentException("Angkatan harus diisi !!!");

            var repo = new MahasiswaRestApiRepository();
            return repo.Create(mhs) ? 1 : 0;
        }

        public int Update(Mahasiswa mhs)
        {
            if (string.IsNullOrEmpty(mhs.Npm))
                throw new ArgumentException("NPM harus diisi !!!");

            if (string.IsNullOrEmpty(mhs.Nama))
                throw new ArgumentException("Nama harus diisi !!!");

            if (string.IsNullOrEmpty(mhs.Angkatan))
                throw new ArgumentException("Angkatan harus diisi !!!");

            var repo = new MahasiswaRestApiRepository();
            return repo.Update(mhs) ? 1 : 0;
        }

        public int Delete(Mahasiswa mhs)
        {
            if (string.IsNullOrEmpty(mhs.Npm))
                throw new ArgumentException("NPM harus diisi !!!");

            var repo = new MahasiswaRestApiRepository();
            return repo.Delete(mhs.Npm) ? 1 : 0;
        }
    }
}