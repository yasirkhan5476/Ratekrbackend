using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ratekr.Models.Entities
{
    public class ProjectMember
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("project_member_id")]
        public int ProjectMemberId { get; set; }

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

        [Column("joined_at")]
        public DateTimeOffset JoinedAt { get; set; } = DateTimeOffset.UtcNow;
    }
}
