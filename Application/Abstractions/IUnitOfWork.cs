namespace Application.Abstractions
{
	public interface IUnitOfWork : IDisposable
	{
		//IGenericRepository<Department> Departments { get; }
		//IGenericRepository<Instructor> Instructors { get; }
		//IGenericRepository<Trainee> Trainees { get; }
		//IGenericRepository<Course> Courses { get; }
		//IGenericRepository<CrsResult> CrsResults { get; }
		//Task<int> CompleteAsync();
		
		Task<int> SaveChangesAsync(CancellationToken cancellationToken);
		
	}
}
