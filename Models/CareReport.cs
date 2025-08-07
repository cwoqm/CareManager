using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CareReportManager.Models
{
    public class CareReport
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "利用者の選択は必須です")]
        [Display(Name = "利用者")]
        public int PatientId { get; set; }
        
        [Required(ErrorMessage = "記録日は必須項目です")]
        [Display(Name = "記録日")]
        [DataType(DataType.Date)]
        public DateTime ReportDate { get; set; } = DateTime.Today;
        
        [Required(ErrorMessage = "介護者名は必須項目です")]
        [Display(Name = "介護者名")]
        public string CaregiverName { get; set; } = string.Empty;
        
        [Display(Name = "午前の介護")]
        public string? MorningCare { get; set; }
        
        [Display(Name = "午後の介護")]
        public string? AfternoonCare { get; set; }
        
        [Display(Name = "夕方・夜間の介護")]
        public string? EveningCare { get; set; }
        
        [Display(Name = "服薬状況")]
        public string? MedicationsGiven { get; set; }
        
        [Display(Name = "食事提供状況")]
        public string? MealsProvided { get; set; }
        
        [Display(Name = "身体状況")]
        public string? PhysicalCondition { get; set; }
        
        [Display(Name = "精神状態")]
        public string? MentalState { get; set; }
        
        [Display(Name = "特記事項")]
        public string? SpecialNotes { get; set; }
        
        [Display(Name = "インシデント・アクシデント")]
        public string? Incidents { get; set; }
        
        [Display(Name = "バイタルサイン")]
        public string? VitalSigns { get; set; }
        
        [Display(Name = "作成日時")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        
        [Display(Name = "更新日時")]
        public DateTime? UpdatedAt { get; set; }
        
        // Navigation property
        [ForeignKey("PatientId")]
        public virtual Patient Patient { get; set; } = null!;
    }
}
