using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2026Exam {
	public class TrainingSession {
		[Key]
		public int SessionId { get; set; }
		public DateTime SessionDate { get; set; }
		public string SessionType { get; set; }
		public int DurationMinutes { get; set; }
		public string CoachNotes { get; set; }
		public int MemberId { get; set; }
		public virtual Member Member { get; set; }
		public string text => ToString();
		public override string ToString() => $"{SessionDate.ToString("dd/MM/yyyy")}: {SessionType} ({DurationMinutes} mins) - {CoachNotes}";
	}
}
