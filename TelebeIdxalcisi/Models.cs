namespace TelebeIdxalcisi
{
    public class Student
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Email { get; set; }
    }

    // JSON-dan oxunan xam məlumat (hamısı mətndir)
    public class StudentDto
    {
        public string Name { get; set; }
        public string Age { get; set; }
        public string Email { get; set; }
    }
}
