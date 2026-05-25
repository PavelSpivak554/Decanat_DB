using CommunityToolkit.Mvvm.ComponentModel;
using DecanatApp.Repositories;
using System;
using System.ComponentModel;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace DecanatApp.Views;

[ObservableObject]
public partial class AnalizeWindow : Window
{
    private StudentRepository studentRepo;
    private SessionResultsRepository sessionResultsRepo;
    private DataTable studentsTable;
    private ICollectionView _studentsView;

    /// <summary>
    /// Текст поискового запроса.
    /// </summary>
    [ObservableProperty]
    private string _searchText = "";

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

        // Устанавливаем DataContext для привязок
        DataContext = this;
    }

    /// <summary>
    /// Представление коллекции студентов для фильтрации.
    /// </summary>
    public ICollectionView StudentsView
    {
        get => _studentsView;
        set
        {
            _studentsView = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    /// Срабатывает при изменении текста поиска.
    /// </summary>
    partial void OnSearchTextChanged(string value)
    {
        // Принудительно обновляем фильтр
        if (StudentsView != null)
        {
            StudentsView.Filter = FilterStudents;
            StudentsView.Refresh();
        }
    }

    /// <summary>
    /// Фильтрация студентов.
    /// </summary>
    private bool FilterStudents(object item)
    {
        if (string.IsNullOrWhiteSpace(SearchText))
            return true;

        var row = item as DataRowView;
        if (row == null)
            return false;

        string fullName = $"{row["Фамилия"]} {row["Имя"]} {row["Отчество"]}".ToLower();
        string group = row["Группа"]?.ToString().ToLower() ?? "";
        string searchLower = SearchText.ToLower();

        return fullName.Contains(searchLower) || group.Contains(searchLower);
    }

    // Загрузка всех студентов
    private void LoadStudents()
    {
        try
        {
            studentsTable = studentRepo.ReadAllStudents();

            // Вариант 1: Создаем DataView с поддержкой фильтрации
            DataView dataView = studentsTable.DefaultView;
            StudentsView = new ListCollectionView(dataView);

            // Устанавливаем фильтр
            StudentsView.Filter = FilterStudents;

            StudentsGrid.ItemsSource = StudentsView;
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