using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskFlow.Domain.Enums;

namespace TaskFlow.Domain.Entities
{
    public class TaskItem
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public TaskItemStatus Status { get; set; }
            = TaskItemStatus.Pending;

        public TaskPriority Priority { get; set; }
            = TaskPriority.Medium;

        public DateTime? DueDate { get; set; }

        // Foreign Key
        public int ProjectId { get; set; }

        // Navigation Property
        public Project Project { get; set; } = null!;

        // Optional Category
        public int? CategoryId { get; set; }

        public Category? Category { get; set; }
    }
}
