namespace UniversityApi.DTOs;

public class CourseCreateDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public class CourseReadDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public class StudentDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class CourseWithStudentsDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<StudentDto> Students { get; set; } = new List<StudentDto>();
}

public class StudentWithCoursesDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public List<CourseReadDto> Courses { get; set; } = new List<CourseReadDto>();
}