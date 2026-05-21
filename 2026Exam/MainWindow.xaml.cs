using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace _2026Exam
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public static ClubData clubData = new ClubData();
		public static int selectedId;

        public MainWindow()
        {
            InitializeComponent();
			// SeedDataBase();
			MemberLst.ItemsSource = clubData.members.OrderBy(m => m.Surname).ToList();
			MemberLst.SelectedIndex = 0;
        }

        private void SeedDataBase() {
			Member member1 = new Member {
				FirstName = "Niamh",
				Surname = "Kelly",
				DateOfBirth = new DateTime(1998, 3, 14),
				ContactNumber = "087 333 4455",
				MembershipType = "Senior"
			};

			Member member2 = new Member {
				FirstName = "Ciarán",
				Surname = "Murphy",
				DateOfBirth = new DateTime(2005, 7, 22),
				ContactNumber = "083 444 5566",
				MembershipType = "Junior"
			};

			Member member3 = new Member {
				FirstName = "Fiona",
				Surname = "Walsh",
				DateOfBirth = new DateTime(1975, 11, 5),
				ContactNumber = "089 555 6677",
				MembershipType = "Veteran"
			};

			#region Create Training Sessions
			TrainingSession session1 = new TrainingSession {
				SessionDate = new DateTime(2026, 3, 24, 18, 30, 0),
				SessionType = "Strength",
				DurationMinutes = 60,
				CoachNotes = "Good session – strong progress on squat depth. Monitor left knee.",
				MemberId = member1.MemberId
			};

			TrainingSession session2 = new TrainingSession {
				SessionDate = new DateTime(2026, 3, 26, 7, 0, 0),
				SessionType = "Cardio",
				DurationMinutes = 45,
				CoachNotes = "5km time trial followed by interval work. Best 5km time to date.",
				MemberId = member1.MemberId
			};


			// Sessions for Ciarán Murphy
			TrainingSession session3 = new TrainingSession {
				SessionDate = new DateTime(2026, 3, 25, 17, 0, 0),
				SessionType = "Skills",
				DurationMinutes = 75,
				CoachNotes = "First session back after injury. Took it easy – good attitude.",
				MemberId = member2.MemberId
			};

			TrainingSession session4 = new TrainingSession {
				SessionDate = new DateTime(2026, 3, 27, 17, 0, 0),
				SessionType = "Strength",
				DurationMinutes = 45,
				CoachNotes = "Light weights, focus on form. Progress from last session.",
				MemberId = member2.MemberId
			};

			// Sessions for Fiona Walsh
			TrainingSession session5 = new TrainingSession {
				SessionDate = new DateTime(2026, 3, 23, 9, 0, 0),
				SessionType = "Recovery",
				DurationMinutes = 30,
				CoachNotes = "Stretching and mobility work. Essential after Sunday's match.",
				MemberId = member3.MemberId
			};

			TrainingSession session6 = new TrainingSession {
				SessionDate = new DateTime(2026, 3, 29, 10, 0, 0),
				SessionType = "Match",
				DurationMinutes = 90,
				CoachNotes = "Strong performance throughout. Led by example in the second half.",
				MemberId = member3.MemberId
			};
			#endregion

			member1.Sessions.Add(session1);
			member1.Sessions.Add(session2);
			member2.Sessions.Add(session3);
			member2.Sessions.Add(session4);
			member3.Sessions.Add(session5);
			member3.Sessions.Add(session6);

			clubData.members.Add(member1);
			clubData.members.Add(member2);
			clubData.members.Add(member3);

			clubData.SaveChanges();
		}

		private void Button_Click(object sender, RoutedEventArgs e) {
			var session = new AddSession();
			session.Closed += OnClose;
			session.Show();
		}

		private void OnClose(object? sender, EventArgs e) {
			var i = MemberLst.SelectedIndex;
			MemberLst.SelectedIndex = -1;
			MemberLst.SelectedIndex = i;
		}


		private void MemberLst_SelectionChanged(object sender, SelectionChangedEventArgs e) {
			Member selection = (Member)(((ListBox)sender).SelectedItem);
			if (selection == null)
				return;

			selectedId = selection.MemberId;
			IdText.Text = selection.MemberId.ToString();
			FirstNameText.Text = selection.FirstName;
			LastNameText.Text = selection.Surname;
			ContactText.Text = selection.ContactNumber;
			TypeText.Text = selection.MembershipType;
			DOBText.Text = selection.DateOfBirth.ToString("dd/MM/yyyy");

			SessionLst.ItemsSource = selection.Sessions;
		}
	}
}