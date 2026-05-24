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
            SubjectsWindow subjectsWindow = new SubjectsWindow();
            subjectsWindow.Owner = this;
            subjectsWindow.ShowDialog();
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
            EducationalPlansWindow educationalPlansWindow = new EducationalPlansWindow();
            educationalPlansWindow.Owner = this;
            educationalPlansWindow.ShowDialog();
        }

        private void MiSessionStatuses_Click(object sender, RoutedEventArgs e)
        {
            statusLabel.Text = "Открыт справочник: Статусы сессии";
            StatusesWindow statusesWindow = new StatusesWindow();
            statusesWindow.Owner = this;
            statusesWindow.ShowDialog();
        }

        private void MiScholarshipTypes_Click(object sender, RoutedEventArgs e)
        {
            statusLabel.Text = "Открыт справочник: Типы стипендий";
            ScholarshipTypesWindow scholarshipTypesWindow = new ScholarshipTypesWindow();
            scholarshipTypesWindow.Owner = this;
            scholarshipTypesWindow.ShowDialog();
        }

        // ==================== ДОКУМЕНТЫ ====================
        private void MiStatements_Click(object sender, RoutedEventArgs e)
        {
            statusLabel.Text = "Открыт документ: Ведомости";
            StatementsWindow statementsWindow = new StatementsWindow();
            statementsWindow.Owner = this;
            statementsWindow.ShowDialog();
        }

        private void MiSessionResults_Click(object sender, RoutedEventArgs e)
        {
            statusLabel.Text = "Открыт документ: Результаты сессии";
            SessionResultsWindow sessionResultsWindow = new SessionResultsWindow();
            sessionResultsWindow.Owner = this;
            sessionResultsWindow.ShowDialog();
        }

        private void MiOrders_Click(object sender, RoutedEventArgs e)
        {
            statusLabel.Text = "Открыт документ: Приказы";
            OrdersWindow ordersWindow = new OrdersWindow();
            ordersWindow.Owner = this;
            ordersWindow.ShowDialog();
        }

        private void MiScholarships_Click(object sender, RoutedEventArgs e)
        {
            statusLabel.Text = "Открыт документ: Стипендии";
            ScholarshipsWindow scholarshipsWindow = new ScholarshipsWindow();
            scholarshipsWindow.Owner = this;
            scholarshipsWindow.ShowDialog();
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

        private void MiAnalize_Click(object sender, RoutedEventArgs e)
        {
            AnalizeWindow diagWindow = new AnalizeWindow();
            diagWindow.Owner = this;
            diagWindow.ShowDialog();
        }

        private void MiSQLQuery_Click(object sender, RoutedEventArgs e)
        {
            SqlQueriesWindow sqlQueriesWindow = new SqlQueriesWindow();
            sqlQueriesWindow.Owner = this;
            sqlQueriesWindow.ShowDialog();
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