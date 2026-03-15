using Odeme_Simulatoru;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ödeme_Simülatörü__abstract_class_ve_enum_
{
    public class havale:Odeme
    {
        public override string IslemiGerceklestir()
        {
            // %10 Kesinti/İndirim hesaplaması:
            decimal kesintiliTutar = Tutar - (Tutar - 0.10m);


            //Alternatif olarak, kesintili tutarı doğrudan hesaplayarak Tutar propertysi üzerinde işlem yapabiliriz:           
            //Tutar = Tutar - (Tutar * 0.10m);

            return $"Havale ile ödeme alındı. Tutar: {TutarYaz()}, Tahsil Edilen Tutar: {kesintiliTutar: 0.00}TL";
            //TutarYaz() metodu, Tutar'ı 2 ondalık basamakla ve "TL" birimiyle formatlar. Tahsil edilen tutarı da benzer şekilde formatlayarak mesajı oluşturur.
        }
    }
}
