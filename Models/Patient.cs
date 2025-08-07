using System.ComponentModel.DataAnnotations;

namespace CareReportManager.Models
{
    public class Patient
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "名は必須項目です")]
        [Display(Name = "名")]
        public string FirstName { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "姓は必須項目です")]
        [Display(Name = "姓")]
        public string LastName { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "生年月日は必須項目です")]
        [Display(Name = "生年月日")]
        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }
        
        [Display(Name = "性別")]
        public string? Gender { get; set; }
        
        [Display(Name = "住所")]
        public string? Address { get; set; }
        
        [Display(Name = "電話番号")]
        [Phone(ErrorMessage = "正しい電話番号を入力してください")]
        public string? PhoneNumber { get; set; }
        
        [Display(Name = "緊急連絡先")]
        public string? EmergencyContact { get; set; }
        
        [Display(Name = "緊急連絡先電話番号")]
        [Phone(ErrorMessage = "正しい電話番号を入力してください")]
        public string? EmergencyContactPhone { get; set; }
        
        [Display(Name = "医療・介護特記事項")]
        public string? MedicalNotes { get; set; }
        
        [Display(Name = "登録日")]
        [DataType(DataType.Date)]
        public DateTime RegistrationDate { get; set; } = DateTime.Now;
        
        [Display(Name = "利用者名")]
        public string FullName => $"{LastName} {FirstName}";
        
        // Navigation property
        [Display(Name = "介護記録")]
        public virtual ICollection<CareReport> CareReports { get; set; } = new List<CareReport>();
    }
}
