using TalentoPlus.Domain.Entities;

namespace TalentoPlus.Domain.Entities


    public class Employee
    {
        
        public int Id { get; private set; }
        
       
        public string DocumentNumber { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string ProfessionalProfile { get; set; } 
        
        
        public decimal Salary { get; set; }
        public DateTime HireDate { get; set; }
        public EmployeeStatus Status { get; set; } 
        
        
        public int DepartmentId { get; set; }
        public int JobTitleId { get; set; }
        public int EducationLevelId { get; set; }

        
        public virtual Department Department { get; set; }
        public virtual JobTitle JobTitle { get; set; }
        public virtual EducationLevel EducationLevel { get; set; }


        public Employee() { }

        
        public static Employee Create(string documentNumber, string firstName, string lastName, string email)
        {
            if (string.IsNullOrWhiteSpace(documentNumber) || string.IsNullOrWhiteSpace(email))
            {
                throw new ArgumentException("Document number and email are required for employee creation.");
            }

            return new Employee
            {
                DocumentNumber = documentNumber,
                FirstName = firstName,
                LastName = lastName,
                Email = email,
                Status = EmployeeStatus.Active, // Estado inicial por defecto
                HireDate = DateTime.UtcNow
            };
        }
    }
