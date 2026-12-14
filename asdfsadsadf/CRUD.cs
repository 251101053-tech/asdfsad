using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace asdfsadsadf
{
    internal class CRUD
    {
        MyDbContext db = new MyDbContext();

        public List<Student> listele()
        {
            var liste = db.Students.ToList();
            return liste;
        }

        public void Ekle(string ad, string soyad, string eposta)
        {
            Student newstd = new Student();
            newstd.name = ad;
            newstd.surname = soyad;
            newstd.email = eposta;

            db.Students.Add(newstd);
            db.SaveChanges();
        }
    }
}