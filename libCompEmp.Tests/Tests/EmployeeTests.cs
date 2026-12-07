using Xunit;

namespace libCompEmp.Tests.Tests
{
    public class EmployeeTests
    {
        private static (ApplicationContext Context, Repository Repo, CEFactory Factory) Create()
        {
            var context = new ApplicationContext();
            var repo = new Repository(context);
            var factory = new CEFactory(repo);
            repo.FactoryRegistration(factory);
            return (context, repo, factory);
        }

        [Fact]
        public void AddEmployee_WithoutFactory_ReturnsNull()
        {
            var context = new ApplicationContext();
            var repo = new Repository(context);
            var company = new Company("Test", 1);
            context.Companies.Add(company);

            var result = repo.AddEmployee("Ivan", company);

            Assert.Null(result);
        }

        [Fact]
        public void AddEmployee_ByCompanyObject_CreatesAndLinksEmployee()
        {
            var (_, repo, _) = Create();
            var company = repo.AddCompany("Test")!;

            var employee = repo.AddEmployee("Ivan", company);

            Assert.NotNull(employee);
            Assert.Equal(company.Id, employee!.CompanyId);
            Assert.Same(company, employee.Company);
            Assert.Contains(employee, company.Employees);
        }

        [Fact]
        public void AddEmployee_ByCompanyId_CreatesAndLinksEmployee()
        {
            var (_, repo, _) = Create();
            var company = repo.AddCompany("Test")!;

            var employee = repo.AddEmployee("Petrov", company.Id);

            Assert.NotNull(employee);
            Assert.Equal(company.Id, employee!.CompanyId);
            Assert.Contains(employee, company.Employees);
        }

        [Fact]
        public void AddSeveralEmployees_IdsAreSequentialWithinCompany()
        {
            var (_, repo, _) = Create();
            var company = repo.AddCompany("Test")!;

            var e1 = repo.AddEmployee("Ivan", company)!;
            var e2 = repo.AddEmployee("Pavel", company)!;

            Assert.Equal(1, e1.Id);
            Assert.Equal(2, e2.Id);
        }

        [Fact]
        public void GetEmployees_ReturnsAllEmployeesOfCompany()
        {
            var (_, repo, _) = Create();
            var company = repo.AddCompany("Test")!;
            repo.AddEmployee("Ivan", company);
            repo.AddEmployee("Pavel", company);

            var employees = repo.GetEmployees(company).ToList();

            Assert.Equal(2, employees.Count);
        }

        [Fact]
        public void GetEmployee_ById_ReturnsEmployee()
        {
            var (_, repo, _) = Create();
            var company = repo.AddCompany("Test")!;
            var created = repo.AddEmployee("Ivan", company)!;

            var result = repo.GetEmployee(created.Id, company.Id);

            Assert.NotNull(result);
            Assert.Same(created, result);
        }

        [Theory]
        [InlineData(0, 1)]
        [InlineData(1, 0)]
        [InlineData(-1, -1)]
        public void GetEmployee_InvalidIds_ReturnsNull(int employeeId, int companyId)
        {
            var (_, repo, _) = Create();
            var company = repo.AddCompany("Test")!;
            repo.AddEmployee("Ivan", company);

            var result = repo.GetEmployee(employeeId, companyId);

            Assert.Null(result);
        }

        [Fact]
        public void UpdateEmployee_UpdatesNameKeepsId()
        {
            var (_, repo, _) = Create();
            var company = repo.AddCompany("Test")!;
            var created = repo.AddEmployee("OldName", company)!;
            var updated = new Employee("NewName", created.Id, company.Id);

            var result = repo.UpdateEmployee(updated, company);

            Assert.NotNull(result);
            Assert.Equal("NewName", result!.Name);
            Assert.Equal(created.Id, result.Id);
        }

        [Fact]
        public void RemoveEmployee_RemovesEmployeeFromCompany()
        {
            var (_, repo, _) = Create();
            var company = repo.AddCompany("Test")!;
            var employee = repo.AddEmployee("Ivan", company)!;

            repo.RemoveEmployee(employee, company);

            Assert.DoesNotContain(employee, company.Employees);
            Assert.Null(employee.Company);
        }
    }
}
