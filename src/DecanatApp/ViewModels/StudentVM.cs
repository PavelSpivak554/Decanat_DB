using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DecanatApp.Comands;
using DecanatApp.Models;
using DecanatApp.Models.DTO;
using DecanatApp.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;
using System.Windows.Controls;
using System.Windows.Data;
using System.Xml.Linq;

namespace DecanatApp.ViewModels
{
    public partial class StudentVM : ObservableObject
    {
        private readonly StudentService _studentService;
        private readonly StudentComands _commands;

        /// <summary>
        /// Коллекция студентов, хранящая актуальные данные.
        /// </summary>
        [ObservableProperty]
        private ObservableCollection<Студент> _students;

        /// <summary>
        /// Текущий выбранный студент
        /// </summary>
        private Студент _selectedStudent;

        /// <summary>
        /// Редактируемый студент для временного хранения
        /// </summary>
        [ObservableProperty]
        private StudentDto _editableStudent;

        /// <summary>
        /// Флаг, указывающий, что выполняется добавление нового студента.
        /// </summary>
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsReadOnly))]
        [NotifyPropertyChangedFor(nameof(IsApplyVisible))]
        private bool _isAdding;

        /// <summary>
        /// Флаг, указывающий, что выполняется редактирование существующего студента.
        /// </summary>
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsReadOnly))]
        [NotifyPropertyChangedFor(nameof(IsApplyVisible))]
        private bool _isEditing;

        /// <summary>
        /// Представление коллекции студентов для фильтрации.
        /// </summary>
        private ICollectionView _studentsView;

        /// <summary>
        /// Текст поискового запроса.
        /// </summary>
        [ObservableProperty]
        private string _searchText = "";

        public StudentVM()
        {
            _studentService = new StudentService(new Decanat_DBContext());
            _commands = new StudentComands(_studentService, this);
            _students = new ObservableCollection<Студент>();
            EditableStudent = new StudentDto();

            StudentsView = CollectionViewSource.GetDefaultView(_students);
            _commands.GetStudentsCommand.Execute(null);
        }

        /// <summary>
        /// Получает или задает отфильтрованное представление коллекции студентов.
        /// </summary>
        public ICollectionView StudentsView
        {
            get => _studentsView;
            set
            {
                _studentsView = value;
                _studentsView?.Refresh();
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Получает или задает текущего выбранного студента.
        /// </summary>
        public Студент SelectedStudent
        {
            get { return _selectedStudent; }
            set
            {
                if (_selectedStudent == value) return;

                if (IsAdding || IsEditing)
                {
                    CancelEditing();
                }
                _selectedStudent = value;
                if (value != null && !IsEditing || !IsAdding)
                {
                    EditableStudent = new StudentDto
                    {
                        Id = value.Id,
                        LastName = value.Фамилия,
                        Name = value.Имя,
                        Patronymic = value.Отчество,
                        ResidentialAddress = value.АдресПроживания,
                        RegistrationAddress = value.АдресПрописки,
                        Passport = value.Паспорт,
                        GradeBook = value.Зачетка,
                        Group = value.Группа,
                        Orders = value.Приказs,
                        SessionResults = value.РезультатСессииs,
                        Scholarships = value.Стипендияs
                    };
                }
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Получает значение, указывающее, что поля находятся в режиме только для чтения.
        /// </summary>
        public bool IsReadOnly => !IsAdding && !IsEditing;

        /// <summary>
        /// Получает значение, указывающее, видима ли кнопка сохранения.
        /// </summary>
        public bool IsApplyVisible => IsAdding || IsEditing;

        // <summary>
        /// Вызывается при изменении свойства <see cref="SearchText"/>.
        /// Обновляет фильтрацию коллекции контактов.
        /// </summary>
        /// <param name="value">Новое значение поискового запроса.</param>
        partial void OnSearchTextChanged(string value)
        {
            _studentsView?.Refresh();
        }

        /// <summary>
        /// Фильтр для коллекции студентов.
        /// </summary>
        /// <param name="obj">Объект студента.</param>
        /// <returns>True, если студент проходит фильтр.</returns>
        private bool StudentFilter(object obj)
        {
            if (string.IsNullOrWhiteSpace(SearchText))
                return true;

            if (obj is not Студент student)
                return false;

            var searchLower = SearchText.ToLower();
            return (student.Имя?.ToLower().Contains(searchLower) == true ||
                    student.Фамилия?.ToLower().Contains(searchLower) == true ||
                    student.Отчество?.ToLower().Contains(searchLower) == true ||
                    student.Группа?.ToLower().Contains(searchLower) == true);
        }

        [RelayCommand(CanExecute = nameof(CanAdd))]
        private void Add()
        {
            if (IsAdding || IsEditing) return;
            SelectedStudent = null;
            IsAdding = true;
            EditableStudent = new StudentDto();
        }

        /// <summary>
        /// Определяет доступность команды добавления.
        /// </summary>
        /// <returns>True, если не активны режимы добавления и редактирования; иначе false.</returns>
        private bool CanAdd() => !IsAdding && !IsEditing;

        [RelayCommand(CanExecute = nameof(CanRemove))]
        private void Remove()
        {
            if (IsAdding || IsEditing) return;

            var removedStudent = SelectedStudent;
            int index = Students.IndexOf(removedStudent);
            Students.Remove(removedStudent);
            _studentService.DeleteStudent(removedStudent.Id);

            if (Students.Count == 0)
            {
                EditableStudent = new StudentDto();
            }
            else if(index < Students.Count) { SelectedStudent = Students[index];}
            else {SelectedStudent = Students[Students.Count - 1]; }
        }

        /// <summary>
        /// Определяет доступность команды удаления.
        /// </summary>
        /// <returns>True, если контакт выбран и не активны режимы добавления/редактирования.</returns>
        private bool CanRemove() => SelectedStudent != null && !IsAdding && !IsEditing;

        /// <summary>
        /// Переключает режим редактирования выбранного сиудента.
        /// </summary>
        /// <remarks>
        /// Копирует данные выбранного студента во временный редактируемый объект.
        /// Команда доступна только при выбранном студенте и отсутствии других активных режимов.
        /// </remarks>
        [RelayCommand(CanExecute = nameof(CanEdit))]
        private void Edit()
        {
            if (IsAdding || IsEditing) return;

            IsEditing = true;
            IsAdding = false;

            EditableStudent = new StudentDto
            {
                Id = SelectedStudent.Id,
                LastName = SelectedStudent.Фамилия,
                Name = SelectedStudent.Имя,
                Patronymic = SelectedStudent.Отчество,
                ResidentialAddress = SelectedStudent.АдресПроживания,
                RegistrationAddress = SelectedStudent.АдресПрописки,
                Passport = SelectedStudent.Паспорт,
                GradeBook = SelectedStudent.Зачетка,
                Group = SelectedStudent.Группа,
                Orders = SelectedStudent.Приказs,
                SessionResults = SelectedStudent.РезультатСессииs,
                Scholarships = SelectedStudent.Стипендияs
            };
        }

        /// <summary>
        /// Определяет доступность команды редактирования.
        /// </summary>
        /// <returns>True, если контакт выбран и не активны режимы добавления/редактирования.</returns>
        private bool CanEdit() => SelectedStudent != null && !IsAdding && !IsEditing;

        /// <summary>
        /// Применяет изменения в зависимости от текущего режима (добавление или редактирование).
        /// </summary>
        /// <remarks>
        /// После применения сбрасывает активный режим и сохраняет изменения.
        /// </remarks>
        [RelayCommand(CanExecute = nameof(CanApply))]
        private void Apply()
        {
            if (IsEditing)
            {
                var updatedStudent = new Студент
                {
                    Id = SelectedStudent.Id, 
                    Фамилия = EditableStudent.LastName,
                    Имя = EditableStudent.Name,
                    Отчество = EditableStudent.Patronymic,
                    АдресПроживания = EditableStudent.ResidentialAddress,
                    АдресПрописки = EditableStudent.RegistrationAddress,
                    Паспорт = EditableStudent.Passport,
                    Зачетка = EditableStudent.GradeBook,
                    Группа = EditableStudent.Group,
                };

                try
                {
                    _studentService.UpdateStudent(updatedStudent);
                    // Обновляем локальную копию только после успешного сохранения
                    SelectedStudent = updatedStudent;
                    IsEditing = false;
                }
                catch (Exception ex)
                {
                    // Обработка ошибок
                    Console.WriteLine($"Ошибка при обновлении: {ex.Message}");
                    return;
                }
            }
            else if (IsAdding)
            {
                // Создаем нового студента из DTO
                var newStudent = new Студент
                {
                    Фамилия = EditableStudent.LastName,
                    Имя = EditableStudent.Name,
                    Отчество = EditableStudent.Patronymic,
                    АдресПроживания = EditableStudent.ResidentialAddress,
                    АдресПрописки = EditableStudent.RegistrationAddress,
                    Паспорт = EditableStudent.Passport,
                    Зачетка = EditableStudent.GradeBook,
                    Группа = EditableStudent.Group,
                    Приказs = EditableStudent.Orders ?? new List<Приказ>(),
                    РезультатСессииs = EditableStudent.SessionResults ?? new List<РезультатСессии>(),
                    Стипендияs = EditableStudent.Scholarships ?? new List<Стипендия>()
                };

                _studentService.AddStudent(newStudent);
                Students.Add(newStudent);

                IsAdding = false;
                SelectedStudent = newStudent;
            }
            // Сбрасываем EditableStudent
            EditableStudent = new StudentDto();
            // Обновляем представление
            StudentsView?.Refresh();
            // Уведомления об изменении свойств
            OnPropertyChanged(nameof(IsReadOnly));
            OnPropertyChanged(nameof(IsApplyVisible));
        }

        /// <summary>
        /// Определяет доступность команды применения изменений.
        /// </summary>
        /// <returns>
        /// True, если активен режим добавления или редактирования, редактируемый контакт не null,
        /// не содержит ошибок валидации и все поля заполнены.
        /// </returns>
        private bool CanApply() =>
            (IsEditing || IsAdding)
            && EditableStudent != null;

        /// <summary>
        /// Отменяет текущее редактирование или добавление студента.
        /// </summary>
        private void CancelEditing()
        {
            if (IsEditing)
            {
                IsEditing = false;

                // Восстанавливаем исходные данные выбранного студента
                if (SelectedStudent != null)
                {
                    EditableStudent = new StudentDto
                    {
                        Id = SelectedStudent.Id,
                        LastName = SelectedStudent.Фамилия,
                        Name = SelectedStudent.Имя,
                        Patronymic = SelectedStudent.Отчество,
                        ResidentialAddress = SelectedStudent.АдресПроживания,
                        RegistrationAddress = SelectedStudent.АдресПрописки,
                        Passport = SelectedStudent.Паспорт,
                        GradeBook = SelectedStudent.Зачетка,
                        Group = SelectedStudent.Группа,
                        Orders = SelectedStudent.Приказs,
                        SessionResults = SelectedStudent.РезультатСессииs,
                        Scholarships = SelectedStudent.Стипендияs
                    };
                }
            }
            else if (IsAdding)
            {
                IsAdding = false;
                EditableStudent = new StudentDto();
            }

            // Обновляем привязки
            RefreshCommandStates();
        }

        
        private void RefreshCommandStates()
        {
            AddCommand.NotifyCanExecuteChanged();
            RemoveCommand.NotifyCanExecuteChanged();
            EditCommand.NotifyCanExecuteChanged();
            ApplyCommand.NotifyCanExecuteChanged();
        }

        
    }
}
