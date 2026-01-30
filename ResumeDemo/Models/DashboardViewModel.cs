namespace ResumeDemo.Models
{
    public class DashboardViewModel
    {
        public int ProjectCount { get; set; }     // Toplam Proje Sayısı
        public int ServiceCount { get; set; }     // Toplam Hizmet Sayısı
        public int MessageCount { get; set; }     // Gelen Mesaj Sayısı
        public int TestimonialCount { get; set; } // Referans Sayısı

        // İstersen son 5 projeyi listelemek için:
        public List<ResumeDemo.Entities.Portfolio> LastProjects { get; set; }
    }
}
