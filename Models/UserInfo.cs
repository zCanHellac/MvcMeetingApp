using System.ComponentModel.DataAnnotations;

namespace MeetingApp.Models
{
    public class UserInfo
    {
        public int Id { get; set; }

        [Required(ErrorMessage ="Ad alanı boş bırakılamaz")]
        public string? Name { get; set; }

        [Required(ErrorMessage ="Telefon bilgisi boş bırakılamaz")]
        public string? Phone { get; set; }

        [Required(ErrorMessage ="E-Mail alanı boş bırakılamaz")]
        [EmailAddress(ErrorMessage="Lütfen geçerli bir E-Mail adresi giriniz")]
        public string? Email { get; set; }

        [Required(ErrorMessage ="Katılım durumunu lütfen belirtiniz")]
        public bool? WillAttend { get; set; }
    }
}
