using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using DecanatApp.Repositories;

namespace DecanatApp.Views;

public partial class AnalizeWindow : Window
{
    private StudentRepository studentRepo;
    private SessionResultsRepository sessionResultsRepo;
    private DataTable studentsTable;

    public AnalizeWindow()
    {
        InitializeComponent();
        studentRepo = new StudentRepository();
        sessionResultsRepo = new SessionResultsRepository();

        // Загружаем список студентов
        LoadStudents();

        // Подписываемся на события выбора
        StudentsGrid.SelectionChanged += StudentsGrid_SelectionChanged;
        SessionResultsGrid.SelectionChanged += SessionResultsGrid_SelectionChanged;
    }

    // Загрузка всех студентов
    private void LoadStudents()
    {
        try
        {
            studentsTable = studentRepo.ReadAllStudents();
            StudentsGrid.ItemsSource = studentsTable.DefaultView;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка загрузки студентов: {ex.Message}",
                            "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    // Обработчик выбора студента в левом DataGrid
    private void StudentsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        DataRowView? selectedRow = StudentsGrid.SelectedItem as DataRowView;
        if (selectedRow == null)
        {
            SessionResultsGrid.ItemsSource = null;
            ClearStudentInfo();
            ClearStatementDetails();
            return;
        }

        // Показываем информацию о студенте в нижней левой панели
        UpdateStudentInfo(selectedRow.Row);

        // Загружаем результаты сессии для выбранного студента
        int studentId = Convert.ToInt32(selectedRow["ID"]);
        LoadSessionResults(studentId);
    }

    // Загрузка результатов сессии конкретного студента
    private void LoadSessionResults(int studentId)
    {
        try
        {
            // Предполагаем, что в SessionResultsRepository есть метод GetByStudentId
            DataTable resultsTable = sessionResultsRepo.GetSessionResultsByStudent(studentId);
            SessionResultsGrid.ItemsSource = resultsTable.DefaultView;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка загрузки результатов сессии: {ex.Message}",
                            "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    // Обработчик выбора результата сессии (строка в правом верхнем DataGrid)
    private void SessionResultsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        DataRowView? selectedRow = SessionResultsGrid.SelectedItem as DataRowView;
        if (selectedRow == null)
        {
            ClearStatementDetails();
            return;
        }

        UpdateStatementDetails(selectedRow.Row);
    }

    // Обновление информации о студенте (левая нижняя панель)
    private void UpdateStudentInfo(DataRow studentRow)
    {
        txtStudentFullName.Text = $"{studentRow["Фамилия"]} {studentRow["Имя"]} {studentRow["Отчество"]}";
        txtStudentGroup.Text = $"Группа: {studentRow["Группа"]}";
        txtStudentRecordBook.Text = $"Зачетка: {studentRow["Зачетка"]}";
    }

    // Очистка информации о студенте
    private void ClearStudentInfo()
    {
        txtStudentFullName.Text = string.Empty;
        txtStudentGroup.Text = string.Empty;
        txtStudentRecordBook.Text = string.Empty;
    }

    // Обновление деталей ведомости (правая нижняя панель)
    private void UpdateStatementDetails(DataRow sessionRow)
    {
        // В результатах сессии уже есть связанные данные (Предмет, Статус, дата ведомости и т.д.)
        // Если ваш метод ReadAllSessionResults возвращает только ID, нужно доработать запрос.
        // Предположим, что вы добавили в репозиторий метод, который возвращает все необходимые поля.
        txtStatementId.Text = sessionRow["ID_Ведомости"]?.ToString() ?? "";
        txtSubject.Text = sessionRow["Предмет"]?.ToString() ?? "";
        txtTeacher.Text = sessionRow["Сотрудник"]?.ToString() ?? "";
        txtDate.Text = sessionRow["Дата_Ведомости"] != DBNull.Value
            ? Convert.ToDateTime(sessionRow["Дата_Ведомости"]).ToShortDateString()
            : "";
        txtStudyPlan.Text = sessionRow["Учебный_план"]?.ToString() ?? "";
    }

    // Очистка деталей ведомости
    private void ClearStatementDetails()
    {
        txtStatementId.Text = "";
        txtSubject.Text = "";
        txtTeacher.Text = "";
        txtDate.Text = "";
        txtStudyPlan.Text = "";
    }
}