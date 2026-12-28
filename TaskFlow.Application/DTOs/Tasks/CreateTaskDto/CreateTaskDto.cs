using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskFlow.Domain.Enums;

namespace TaskFlow.Application.DTOs.Tasks.CreateTaskDto
{
    public class CreateTaskDto
    {

        [Required(ErrorMessage = "Task title is required")]
        [StringLength(
             150,
             MinimumLength = 3,
             ErrorMessage = "Title must be between 3 and 150 characters")]
        public string Title { get; set; } = string.Empty;

        [StringLength(
            1000,
            ErrorMessage = "Description cannot exceed 1000 characters")]
        public string? Description { get; set; }

        [EnumDataType(typeof(TaskItemStatus),
            ErrorMessage = "Invalid task status")]
        public TaskItemStatus Status { get; set; } = TaskItemStatus.Pending;

        [EnumDataType(typeof(TaskPriority),
            ErrorMessage = "Invalid task priority")]
        public TaskPriority Priority { get; set; } = TaskPriority.Medium;

        public DateTime? DueDate { get; set; }

        [Required(ErrorMessage = "ProjectId is required")]
        [Range(
            1,
            int.MaxValue,
            ErrorMessage = "A valid ProjectId is required")]
        public int ProjectId { get; set; }

        [Range(
            1,
            int.MaxValue,
            ErrorMessage = "CategoryId must be greater than zero")]
        public int? CategoryId { get; set; }
    }
}
