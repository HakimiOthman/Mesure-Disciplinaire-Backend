using MesureDisciplinaire.Entities;

namespace MesureDisciplinaire.DTOs
{
    public class AddEmployeeWithAccountDto
    {
        public Employee? employeeData { get; set; }
        public User? userData { get; set; }
    }

}
