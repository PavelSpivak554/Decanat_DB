using System.ComponentModel;
using System.Data;
using System.Windows;
using DecanatApp.Views;

namespace DecanatApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            // Установка даты в строке состояния
            dateLabel.Text = System.DateTime.Now.ToLongDateString();
        }

        // ==================== ФАЙЛ ====================
        private void MiExit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        // ==================== СПРАВОЧНИКИ ====================
        private void MiStudents_Click(object sender, RoutedEventArgs e)
        {
            statusLabel.Text = "Открыт справочник: Студенты";
            StudentsWindow studentsWindow = new StudentsWindow();
            studentsWindow.Owner = this;
            studentsWindow.ShowDialog();

        }

        private void MiEmployees_Click(object sender, RoutedEventArgs e)
        {
            statusLabel.Text = "Открыт справочник: Сотрудники";
            EmployeesWindow employeesWindow = new EmployeesWindow();
            employeesWindow.Owner = this;
            employeesWindow.ShowDialog();
        }

        private void MiPositions_Click(object sender, RoutedEventArgs e)
        {
            statusLabel.Text = "Открыт справочник: Должности";
            PositionsWindow positionsWindow = new PositionsWindow();
            positionsWindow.Owner = this;
            positionsWindow.ShowDialog();
        }

        private void MiSubjects_Click(object sender, RoutedEventArgs e)
        {
            statusLabel.Text = "Открыт справочник: Предметы";
        }

        private void MiSpecialties_Click(object sender, RoutedEventArgs e)
        {
            statusLabel.Text = "Открыт справочник: Специальности";
            SpecialtiesWindow specialtyWindow = new SpecialtiesWindow();
            specialtyWindow.Owner = this;
            specialtyWindow.ShowDialog();
        }

        private void MiStudyPlans_Click(object sender, RoutedEventArgs e)
        {
            statusLabel.Text = "Открыт справочник: Учебные планы";
        }

        private void MiSessionStatuses_Click(object sender, RoutedEventArgs e)
        {
            statusLabel.Text = "Открыт справочник: Статусы сессии";
        }

        private void MiScholarshipTypes_Click(object sender, RoutedEventArgs e)
        {
            statusLabel.Text = "Открыт справочник: Типы стипендий";
        }

        // ==================== ДОКУМЕНТЫ ====================
        private void MiStatements_Click(object sender, RoutedEventArgs e)
        {
            statusLabel.Text = "Открыт документ: Ведомости";
        }

        private void MiSessionResults_Click(object sender, RoutedEventArgs e)
        {
            statusLabel.Text = "Открыт документ: Результаты сессии";
        }

        private void MiOrders_Click(object sender, RoutedEventArgs e)
        {
            statusLabel.Text = "Открыт документ: Приказы";
        }

        private void MiScholarships_Click(object sender, RoutedEventArgs e)
        {
            statusLabel.Text = "Открыт документ: Стипендии";
        }

        private void MiReports_Click(object sender, RoutedEventArgs e)
        {
            statusLabel.Text = "Открыт документ: Отчеты";
            ReportsWindow reportsWindow = new ReportsWindow();
            reportsWindow.ShowDialog();
        }

        // ==================== СПРАВКА ====================
        private void MiAbout_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("(C)ТУСУР, ФВС, Спивак Павел Андреевич, 574-1, 2026", "О программе");
        }
        private void MiDiagnostic_Click(object sender, RoutedEventArgs e)
        {
            DiagnosticWindow diagWindow = new DiagnosticWindow();
            diagWindow.Owner = this;
            diagWindow.ShowDialog();
        }

        // ==================== ЗАКРЫТИЕ ОКНА ====================
        private void MainWindow_Closing(object sender, CancelEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show(
                "Вы уверены, что хотите выйти из программы?",
                "Подтверждение закрытия",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question,
                MessageBoxResult.No);

            if (result == MessageBoxResult.No)
            {
                e.Cancel = true;
            }
        }
    }
}