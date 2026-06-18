using DecanatApp.Models;
using System;
using System.Collections.Generic;
using System.Reflection.PortableExecutable;
using System.Text;

namespace DecanatApp.Services
{
    public class StudentService
    {
        private Decanat_DBContext _context;
        public StudentService(Decanat_DBContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Получает список всех студентов из базы данных.
        /// </summary>
        /// <returns>
        /// Список объектов <see cref="Студент"/>, представляющих всех студентов,
        /// хранящихся в таблице "Студентs" базы данных.
        /// </returns>
        public List<Студент> GetAllStudents()
        {
            return _context.Студентs.ToList();
        }

        /// <summary>
        /// Добавляет нового студента в БД и сохраняет изменения.
        /// </summary>
        /// <param name="student">Добавляемый студент.</param>
        public void AddStudent(Студент student)
        {
            _context.Студентs.Add(student);
            _context.SaveChanges();
        }

        /// <summary>
        /// Обновляет данные студента в базе данных и сохраняет изменения.
        /// </summary>
        /// <param name="student">Студент с обновленными данными (должен содержать корректный Id).</param>
        public void UpdateStudent(Студент student)
        {
            var existing = _context.Студентs.Find(student.Id);
            if (existing != null)
            {
                // Обновляем свойства
                _context.Entry(existing).CurrentValues.SetValues(student);
                _context.SaveChanges();
            }
            else
            {
                throw new ArgumentException("Студент не найден");
            }
        }

        /// <summary>
        /// Удаляет студента по идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор студента, которого нужно удалить.</param>
        public void DeleteStudent(int id)
        {
            var student = _context.Студентs.Find(id);
            if (student != null)
            {
                _context.Студентs.Remove(student);
                _context.SaveChanges();
            }
        }
    }

}