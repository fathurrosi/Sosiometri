using Sosiometri.Models;
using Sosiometri.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Sosiometri.UnitWork
{
    public class UnitOfWork : IDisposable
    {
        private SosiometriEntities context = new SosiometriEntities();

        private UjianRepository ujianRepository;

        public UjianRepository UjianRepository
        {
            get
            {
                if (ujianRepository == null)
                    ujianRepository = new UjianRepository(context);
                return ujianRepository;
            }

        }

        private NilaiKelompokRepository nilaiKelompokRepository;

        public NilaiKelompokRepository NilaiKelompokRepository
        {
            get
            {
                if (nilaiKelompokRepository == null) nilaiKelompokRepository = new NilaiKelompokRepository(context);
                return nilaiKelompokRepository;
            }

        }

        private NilaiUnsurRepository nilaiUnsurRepository;

        public NilaiUnsurRepository NilaiUnsurRepository
        {
            get
            {
                if (nilaiUnsurRepository == null) nilaiUnsurRepository = new NilaiUnsurRepository(context);
                return nilaiUnsurRepository;
            }

        }


        private JawabanRepository jawabanRepository;

        public JawabanRepository JawabanRepository
        {
            get
            {
                if (jawabanRepository == null) jawabanRepository = new JawabanRepository(context);
                return jawabanRepository;
            }

        }
        private MateriRepository materiRepository;

        public MateriRepository MateriRepository
        {
            get
            {
                if (materiRepository == null)
                    materiRepository = new MateriRepository(context);
                return materiRepository;
            }

        }

        private LogRepository logRepository;

        public LogRepository LogRepository
        {
            get
            {
                if (logRepository == null)
                    logRepository = new LogRepository(context);
                return logRepository;
            }

        }

        private GenericRepository<m_role> roleRepository;
        private UserRepository userRepository;




        private GenericRepository<t_blok> blokRepository;


        private KelompokRepository kelompokRepository;
        private GenericRepository<t_participant_kelompok> pesertaKelompokRepository;

        private PesertaRepository pesertaRepository;


        public GenericRepository<m_role> RoleRepository
        {
            get
            {
                if (this.roleRepository == null)
                {
                    this.roleRepository = new GenericRepository<m_role>(context);
                }

                return roleRepository;
            }
        }

        public UserRepository UserRepository
        {
            get
            {
                if (this.userRepository == null)
                {
                    this.userRepository = new UserRepository(context);
                }
                return userRepository;
            }
        }

        private GenericRepository<t_news> _newsRepository;

        public GenericRepository<t_news> NewsRepository
        {
            get
            {
                if (_newsRepository == null)
                {
                    _newsRepository = new GenericRepository<t_news>(context);
                }
                return _newsRepository;
            }

        }


        //private GenericRepository<t_news> newsRepository;
        //public GenericRepository<t_news> NewsRepository
        //{
        //    get
        //    {
        //        if (this.newsRepository == null)
        //        {
        //            this.newsRepository = new GenericRepository<t_news>(context);
        //        }

        //        return newsRepository;
        //    }
        //}

        private GenericRepository<t_angkatan> angkatanRepository;
        public GenericRepository<t_angkatan> AngkatanRepository
        {
            get
            {
                if (this.angkatanRepository == null)
                {
                    this.angkatanRepository = new GenericRepository<t_angkatan>(context);
                }

                return angkatanRepository;
            }
        }

        private PesertaAngkatanRepository _PesertaAngkatanRepository;

        public PesertaAngkatanRepository PesertaAngkatanRepository
        {
            get
            {
                if (_PesertaAngkatanRepository == null)
                    _PesertaAngkatanRepository = new PesertaAngkatanRepository(context);
                return _PesertaAngkatanRepository;
            }
            // set { _PesertaAngkatanRepository = value; }
        }


        //private PesertaAngkatanRepository pesertaAngkatanRepository;
        //public PesertaAngkatanRepository PesertaAngkatanRepository
        //{
        //    get
        //    {
        //        if (pesertaAngkatanRepository == null)
        //        {
        //            pesertaAngkatanRepository = new PesertaAngkatanRepository(context);
        //        }

        //        return pesertaAngkatanRepository;
        //    }
        //}

        public GenericRepository<t_blok> BlokRepository
        {
            get
            {
                if (this.blokRepository == null)
                {
                    this.blokRepository = new GenericRepository<t_blok>(context);
                }

                return blokRepository;
            }
        }



        public KelompokRepository KelompokRepository
        {
            get
            {
                if (this.kelompokRepository == null)
                {
                    this.kelompokRepository = new KelompokRepository(context);
                }

                return kelompokRepository;
            }
        }

        public GenericRepository<t_participant_kelompok> PesertaKelompokRepository
        {
            get
            {
                if (this.pesertaKelompokRepository == null)
                {
                    this.pesertaKelompokRepository = new GenericRepository<t_participant_kelompok>(context);
                }

                return pesertaKelompokRepository;
            }
        }

        public PesertaRepository PesertaRepository
        {
            get
            {
                if (this.pesertaRepository == null)
                {
                    this.pesertaRepository = new PesertaRepository(context);
                }

                return pesertaRepository;
            }
        }

        private UnsurRepository unsurRepository;
        public UnsurRepository UnsurRepository
        {
            get
            {
                if (this.unsurRepository == null)
                {
                    this.unsurRepository = new UnsurRepository(context);
                }

                return unsurRepository;
            }
        }

        private UserLoginRepository userLoginRepository;

        public UserLoginRepository UserLoginRepository
        {
            get
            {
                if (userLoginRepository == null)
                    userLoginRepository = new UserLoginRepository(context);
                return userLoginRepository;
            }

        }


        private GenericRepository<t_sub_unsur> subUnsurRepository;
        public GenericRepository<t_sub_unsur> SubUnsurRepository
        {
            get
            {
                if (this.subUnsurRepository == null)
                {
                    this.subUnsurRepository = new SubUnsurRepository(context);
                }

                return subUnsurRepository;
            }
        }

        private GenericRepository<t_bobot> bobotRepository;

        public GenericRepository<t_bobot> BobotRepository
        {
            get
            {
                if (bobotRepository == null)
                    bobotRepository = new GenericRepository<t_bobot>(this.context);
                return bobotRepository;
            }

        }

        private GenericRepository<t_participant_ujian> persertaUjianRepository;

        public GenericRepository<t_participant_ujian> PersertaUjianRepository
        {
            get
            {
                if (persertaUjianRepository == null) persertaUjianRepository = new GenericRepository<t_participant_ujian>(context);
                return persertaUjianRepository;
            }

        }


        public void Save()
        {
            context.SaveChanges();
        }

        private bool disposed = false;

        protected virtual void Dispose(bool disposing)
        {
            if (!this.disposed)
            {
                if (disposing)
                {
                    context.Dispose();
                }
            }
            this.disposed = true;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}