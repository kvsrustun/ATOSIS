using System;
using System.ComponentModel.DataAnnotations;

namespace ATOSIS.Models
{
    public class SurecTakvimi
    {
        [Key]
        public int Id { get; set; }

        public int DonemId { get; set; }

        [Display(Name = "Başvuru Başlangıç")]
        public DateTime BasvuruBaslangic { get; set; }

        [Display(Name = "Başvuru Bitiş")]
        public DateTime BasvuruBitis { get; set; }

        [Display(Name = "Birim İnceleme Başlangıç")]
        public DateTime BirimIncelemeBaslangic { get; set; }

        [Display(Name = "Birim İnceleme Bitiş")]
        public DateTime BirimIncelemeBitis { get; set; }

        [Display(Name = "Birim Evrak Teslim Başlangıç")]
        public DateTime BirimEvrakTeslimBaslangic { get; set; }

        [Display(Name = "Birim Evrak Teslim Bitiş")]
        public DateTime BirimEvrakTeslimBitis { get; set; }

        [Display(Name = "Birim Evrak Teslim Son Gün")]
        public DateTime BirimEvrakTeslimSon { get; set; }

        [Display(Name = "ATDDİK İlk İnceleme Başlangıç")]
        public DateTime AtddikIlkIncelemeBaslangic { get; set; }

        [Display(Name = "ATDDİK İlk İnceleme Bitiş")]
        public DateTime AtddikIlkIncelemeBitis { get; set; }

        [Display(Name = "Ön Sonuç İlan Başlangıç")]
        public DateTime OnSonucIlanBaslangic { get; set; }

        [Display(Name = "Ön Sonuç İlan Bitiş")]
        public DateTime OnSonucIlanBitis { get; set; }

        [Display(Name = "Ön Sonuç İlan Tarihi")]
        public DateTime OnSonucIlanTarihi { get; set; }
     
        [Display(Name = "İtiraz Başvuru Başlangıç")]
        public DateTime ItirazBaslangic { get; set; }

        [Display(Name = "İtiraz Başvuru Bitiş")]
        public DateTime ItirazBitis { get; set; }

        [Display(Name = "İtiraz Değerlendirme Başlangıç")]
        public DateTime ItirazDegerlendirmeBaslangic { get; set; }

        [Display(Name = "İtiraz Değerlendirme Bitiş")]
        public DateTime ItirazDegerlendirmeBitis { get; set; }

        [Display(Name = "Kesin Sonuç İlan Tarihi")]
        public DateTime KesinSonucIlanTarihi { get; set; }
    }
}