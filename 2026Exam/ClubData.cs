using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2026Exam {
	public class ClubData : DbContext {
		public ClubData() : base("OODExam_ThomasBobee") { }

		public DbSet<Member> members { get; set; }
		public DbSet<TrainingSession> sessions { get; set; }
	}
}
