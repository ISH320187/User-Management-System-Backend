using System.ComponentModel.DataAnnotations;

namespace WebAPI.Models
{
    public class Role
    {
        [Key]
        public string Code { get; set; }
        public string Name { get; set; }
        public string Id { get; set; }
    }
}
