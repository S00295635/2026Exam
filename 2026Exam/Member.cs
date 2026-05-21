using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2026Exam {
	public class Member {
		[Key]
		public int MemberId { get; set; }
		public string FirstName { get; set; }
		public string Surname { get; set; }
		public DateTime DateOfBirth { get; set; }
		public string ContactNumber { get; set; }
		public string MembershipType { get; set; }

		public virtual List<TrainingSession> Sessions { get; set; } = new List<TrainingSession>();
		public override string ToString() => $"{Surname}, {FirstName} - {ContactNumber}";
	}
}
