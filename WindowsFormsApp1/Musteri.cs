using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1
{
    /// <summary>
    /// Veritabanındaki bir müşteri kaydını temsil eden sınıf.
    /// </summary>
    public class Musteri
    {
        public int Id { get; set; }
        public string Ad { get; set; }
        public string Soyad { get; set; }

        /// <summary>
        /// Bu metot, Musteri nesnesinin ListBox gibi kontrollerde
        /// nasıl bir metin olarak görüneceğini belirler.
        /// </summary>
        /// <returns>Formatlanmış müşteri bilgisi</returns>
        public override string ToString()
        {
            return $"{Id}: {Ad} {Soyad}";
        }
    }
}