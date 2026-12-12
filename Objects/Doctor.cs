using System;
using System.ComponentModel.DataAnnotations;

namespace Programa_Visual.Objects
{
    public class Doctor
    {
        public int Id { get; set; }
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;
        [MaxLength(30)]
        public string Area { get; set; } = string.Empty;
        [MaxLength(20)]
        public string Phonenumber { get; set; } = string.Empty;
        [MaxLength(20)]
        public string Document { get; set; } = string.Empty;
        [MaxLength(100)]
        public string Email { get; set; } = string.Empty;
        

        public override string ToString()
        {
            return $"{Id,-4}{Name,-30}{Area,-20}{Phonenumber,-15}{Email,-35}{Document,-15}";
        }
    }
}
