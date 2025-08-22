using System.ComponentModel.DataAnnotations;
using BackEndProject.Models.Common;

namespace BackEndProject.Models
{
	public class Slider:BaseEntity
	{
		public int Id { get; set; }
        [Required]
        public string ImageUrl  { get; set; }
        [Required]
        public string Tittle { get; set; }
        public string Description { get; set; }
        [Required]
        public string ButtonText { get; set; }
        public string ButtonLink  { get; set; }
        public DateTime UpdateAt { get; set; } = DateTime.UtcNow;

    }
}

