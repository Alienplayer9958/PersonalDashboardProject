using System.ComponentModel.DataAnnotations;

namespace PersonalDashboard.Models
{
    public class TimerSetting
    {
        [Key]
        public int TimerSettingID { get; set; }

        [Required]
        public int WorkDurationMinutes { get; set; }

        [Required]
        public int ShortBreakMinutes { get; set; }

        [Required]
        public int LongBreakMinutes { get; set; }
    }
}