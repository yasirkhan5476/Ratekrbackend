using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ratekr.Models.Entities
{
    public class Project
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("project_id")]
        public int ProjectId { get; set; }

        [Required, StringLength(150)]
        [Column("project_name")]
        [Display(Name = "Project")]
        public string ProjectName { get; set; } = string.Empty;

        [StringLength(1000)]
        [Column("description")]
        public string? Description { get; set; }

        [Column("start_date")]
        [Display(Name = "Start Date")]
        public DateOnly? StartDate { get; set; }

        [Column("target_end_date")]
        [Display(Name = "Target End Date")]
        public DateOnly? TargetEndDate { get; set; }

        [ValidateNever]
        public ICollection<ProjectManager> Managers { get; set; } = new List<ProjectManager>();

        [ValidateNever]
        public ICollection<ProjectMember> Members { get; set; } = new List<ProjectMember>();
    }
}
