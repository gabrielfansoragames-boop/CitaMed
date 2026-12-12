using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Programa_Visual.Objects
{
    public class Appoint
    {
        public int Id { get; set; }
        public DateTime Dateandtime { get; set; }
        [MaxLength(20)]
        public string State { get; set; } = string.Empty;

        public int DoctorId { get; set; }
        [ForeignKey(nameof(DoctorId))]
        public Doctor RelatedDoctor { get; set; } = null!;

        public int PatientId { get; set; }
        [ForeignKey(nameof(PatientId))]
        public Patient RelatedPatient { get; set; } = null!;

        public override string ToString()
        {
            return $"{Id,-4}{RelatedPatient?.Name,-30}{RelatedDoctor?.Name,-30}{Dateandtime,-30}{State,-15}";
        }
    }
}