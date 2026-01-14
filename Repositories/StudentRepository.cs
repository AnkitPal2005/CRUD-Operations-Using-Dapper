using CrudWithDapper.Models;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;
namespace CrudWithDapper.Repositories
{
    public class StudentRepository:IStudentRepository
    {
        private readonly IConfiguration _configuration;
        public StudentRepository(IConfiguration configuration)
        {
            _configuration= configuration;
        }
        private IDbConnection Connection =>
            new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
        //ReadAll
        public List<Student>GetAll()
        {
            using var db = Connection;
            return db.Query<Student>("SELECT * FROM Students order by Name asc").ToList();

        }
        //ReadById
        public Student GetById(int id)
        {
            using var db = Connection; 
            return db.QueryFirstOrDefault<Student>(
                "Select * From Students Where ID=@Id", new { Id = id }
                );
        }
        public void  Add(Student student)
        {
            using var db = Connection;
            db.Execute(
                "Insert into Students (Name,Age,Marks)Values(@Name,@Age,@Marks)", student);
        }
        public void Update(Student student) {
            using var db = Connection;
            db.Execute("Update Students Set Name=@Name,Age=@Age,Marks=@Marks Where Id=@Id", student);
        }
        public void Delete(int id)
        {
            using var db= Connection;
            db.Execute("Delete From Students Where ID=@Id", new { Id = id });
        }
    }
}
