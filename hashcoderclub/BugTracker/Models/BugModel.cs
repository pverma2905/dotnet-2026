using System.ComponentModel.DataAnnotations;

namespace BugTracker.Models
{
    public class BugModel
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        public string Description { get; set; }
        [Required]
        public BugStatus Status { get; set; } = BugStatus.Open;

        [Required]
        public BugSeverity Severity { get; set; } = BugSeverity.Low;

    }


    public enum BugStatus
    {
        Open,
        InProgress,
        Resolved,
        Closed
    }
    public enum BugSeverity
    {
        Low,
        Medium,
        High,
        Critical
    }

}


