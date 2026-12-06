
using System.ComponentModel.DataAnnotations;

namespace PersonalDashboard.Models
{
    public class TimerSetting
    {
        [Key]
        public int TimerSettingID { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Range(1, 180)]
        public int WorkDurationMinutes { get; set; }

        [Required]
        [Range(1, 60)]
        public int ShortBreakMinutes { get; set; }

        [Required]
        [Range(1, 120)]
        public int LongBreakMinutes { get; set; }

        public bool IsPreset { get; set; }
    }
}