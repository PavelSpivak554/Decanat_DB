using CommunityToolkit.Mvvm.ComponentModel;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace DecanatApp.Models.DTO
{
    public partial class StudentDto : ObservableObject
    {
        [ObservableProperty]
        private int _id;

        [ObservableProperty]
        private string _name;

        [ObservableProperty]
        private string _lastName;

        [ObservableProperty]
        private string _patronymic;

        [ObservableProperty]
        private string _residentialAddress;

        [ObservableProperty]
        private string _registrationAddress;

        [ObservableProperty]
        private string _passport;

        [ObservableProperty]
        private string _gradeBook;

        [ObservableProperty]
        private string _group;

        // Для коллекций тоже можно сделать DTO, но обычно их не редактируют напрямую
        // Поэтому можно оставить как есть или сделать отдельные DTO
        public ICollection<Приказ> Orders { get; set; } = new List<Приказ>();
        public ICollection<РезультатСессии> SessionResults { get; set; } = new List<РезультатСессии>();
        public ICollection<Стипендия> Scholarships { get; set; } = new List<Стипендия>();

        // Конструктор по умолчанию
        public StudentDto()
        {
            Id = 0;
            Name = string.Empty;
            LastName = string.Empty;
            Patronymic = string.Empty;
            ResidentialAddress = string.Empty;
            RegistrationAddress = string.Empty;
            Passport = string.Empty;
            GradeBook = string.Empty;
            Group = string.Empty;
        }

        // Конвертация из Студент в StudentDto
        public static StudentDto FromStudent(Студент student)
        {
            return new StudentDto
            {
                Id = student.Id,
                Name = student.Имя,
                LastName = student.Фамилия,
                Patronymic = student.Отчество,
                ResidentialAddress = student.АдресПроживания,
                RegistrationAddress = student.АдресПрописки,
                Passport = student.Паспорт,
                GradeBook = student.Зачетка,
                Group = student.Группа,
                Orders = new List<Приказ>(student.Приказs),
                SessionResults = new List<РезультатСессии>(student.РезультатСессииs),
                Scholarships = new List<Стипендия>(student.Стипендияs)
            };
        }

        // Конвертация из StudentDto в Студент
        public Студент ToStudent()
        {
            return new Студент
            {
                Id = Id,
                Имя = Name,
                Фамилия = LastName,
                Отчество = Patronymic,
                АдресПроживания = ResidentialAddress,
                АдресПрописки = RegistrationAddress,
                Паспорт = Passport,
                Зачетка = GradeBook,
                Группа = Group,
                Приказs = new List<Приказ>(Orders),
                РезультатСессииs = new List<РезультатСессии>(SessionResults),
                Стипендияs = new List<Стипендия>(Scholarships)
            };
        }

        // Для отображения в UI
        public override string ToString()
        {
            return $"{LastName} {Name?.Substring(0, 1) ?? ""}.{Patronymic?.Substring(0, 1) ?? ""}.".Trim();
        }

        public string GetFullName()
        {
            return $"{LastName} {Name} {Patronymic}".Trim();
        }
    }
}