using System;
namespace BackEndProject.Models.Common
{
	public class AuditEntity:BaseEntity
	{
		public DateTime CreatedAtd { get; set; } 
		public DateTime UpdatedAt { get; set; } 

	}
}

