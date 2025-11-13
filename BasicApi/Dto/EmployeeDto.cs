namespace BasicApi.Dto
{
    public class EmployeeDto
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Position { get; set; }
        public decimal Salary { get; set; }
        public DateOnly BirthDate { get; set; }
        public TimeOnly AttendanceTime { get; set; }
        public DateTime JoinDateTime { get; set; }
        public bool IsActive { get; set; }
        public bool Male { get; set; }
        public bool Female { get; set; }
        public bool English { get; set; }
        public bool French { get; set; }
        public bool German { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string Notes { get; set; }
        public bool Appraisal { get; set; }
        public int DepartmentId { get; set; }
        public string Department { get; set; }
    }
}
