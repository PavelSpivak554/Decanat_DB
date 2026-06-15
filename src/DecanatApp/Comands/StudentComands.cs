using CommunityToolkit.Mvvm.Input;
using DecanatApp.Models;
using DecanatApp.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace DecanatApp.Comands;

public partial class StudentComands
{
    private StudentService _studentService = new StudentService();
    public List<Студент> StudentsList { get; set; }

    [RelayCommand]
    public void GetStudents()
    {
        StudentsList = _studentService.GetAllStudents();
    }

    [RelayCommand]
    public void AddStudent(Студент student)
    {
        _studentService.AddStudent(student);
    }

    [RelayCommand]
    public void UpdateStudents()
    {
        foreach (var student in _studentService.GetAllStudents())
        {
            _studentService.UpdateStudent(student);
        }      
    }

    [RelayCommand]
    public void DeleteStudent(int id)
    {
        _studentService.DeleteStudent(id);
    }
}
