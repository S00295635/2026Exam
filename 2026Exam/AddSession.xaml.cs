using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace _2026Exam {
	/// <summary>
	/// Interaction logic for AddSession.xaml
	/// </summary>
	public partial class AddSession : Window {
		public AddSession() {
			InitializeComponent();
		}

		private void CancelButton_Click(object sender, RoutedEventArgs e) {
			Close();
		}

		private void SaveButton_Click(object sender, RoutedEventArgs e) {
			var Session = new TrainingSession {
				SessionDate = Date.DisplayDate.AddHours(Time.SelectedTime.Value.Hour).AddMinutes(Time.SelectedTime.Value.Minute),
				DurationMinutes = Duration.Value,
				SessionType = SType.Text,
				CoachNotes = Notes.Text,
				MemberId = MainWindow.selectedId,
			};

			MainWindow.clubData.sessions.Add(Session);
			MainWindow.clubData.SaveChanges();
			Close();
		}
	}
}
