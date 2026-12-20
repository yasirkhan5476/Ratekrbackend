using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ratekr.Models.Entities
{
    public class ProjectManager
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("project_manager_id")]
        public int ProjectManagerId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please choose a project.")]
        [Column("project_id")]
        public int ProjectId { get; set; }

        [ValidateNever]
        [ForeignKey(nameof(ProjectId))]
        public Project? Project { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please choose an employee.")]
        [Column("employee_id")]
        public int EmployeeId { get; set; }

        [ValidateNever]
        [ForeignKey(nameof(EmployeeId))]
        public Employee? Employee { get; set; }

        [Column("assigned_at")]
        public DateTimeOffset AssignedAt { get; set; } = DateTimeOffset.UtcNow;
    }
}
