using CommunityToolkit.Mvvm.Input;
using DecanatApp.Models;
using DecanatApp.Services;
using DecanatApp.ViewModels;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace DecanatApp.Comands;

public partial class StudentComands
{
    private readonly StudentService _studentService;
    private readonly StudentVM _studentVM;

    public StudentComands(StudentService studentService, StudentVM studentVM)
    {
        _studentService = studentService;
        _studentVM = studentVM;
    }

    [RelayCommand]
    public void GetStudents()
    {
        var list = _studentService.GetAllStudents();
        _studentVM.Students = new ObservableCollection<Студент>(list);
    }

    [RelayCommand]
    public void AddStudent(Студент student)
    {
        _studentService.AddStudent(student);
        GetStudents();
    }

    [RelayCommand]
    public void UpdateStudents()
    {
        foreach (var student in _studentService.GetAllStudents())
        {
            _studentService.UpdateStudent(student);
        }
        GetStudents();
    }

    [RelayCommand]
    public void DeleteStudent(int id)
    {
        _studentService.DeleteStudent(id);
        GetStudents();
    }
}
