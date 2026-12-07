using Xunit;

namespace libCompEmp.Tests.Tests
{
    public class CompanyTests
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
        public void AddCompany_WithoutFactory_ReturnsNull()
        {
            var context = new ApplicationContext();
            var repo = new Repository(context);

            var result = repo.AddCompany("Test");

            Assert.Null(result);
        }

        [Fact]
        public void AddCompany_WithFactory_CreatesCompanyWithId1InContext()
        {
            var (_, repo, _) = Create();

            var company = repo.AddCompany("Test");

            Assert.NotNull(company);
            Assert.Equal(1, company!.Id);
            Assert.Contains(company, repo.Context.Companies);
        }

        [Fact]
        public void AddSeveralCompanies_IdsAreSequential()
        {
            var (_, repo, _) = Create();

            var c1 = repo.AddCompany("First");
            var c2 = repo.AddCompany("Second");
            var c3 = repo.AddCompany("Third");

            Assert.Equal(1, c1!.Id);
            Assert.Equal(2, c2!.Id);
            Assert.Equal(3, c3!.Id);
        }

        [Fact]
        public void GetCompanies_ReturnsAllCompanies()
        {
            var (_, repo, _) = Create();
            repo.AddCompany("First");
            repo.AddCompany("Second");

            var companies = repo.GetCompanies().ToList();

            Assert.NotEmpty(companies);
            Assert.Equal(2, companies.Count);
        }

        [Fact]
        public void GetCompany_ById_ReturnsSameCompany()
        {
            var (_, repo, _) = Create();
            var created = repo.AddCompany("Test")!;

            var result = repo.GetCompany(created.Id);

            Assert.NotNull(result);
            Assert.Same(created, result);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void GetCompany_InvalidId_ReturnsNull(int id)
        {
            var (_, repo, _) = Create();

            var result = repo.GetCompany(id);

            Assert.Null(result);
        }

        [Fact]
        public void UpdateCompany_UpdatesNameKeepsId()
        {
            var (_, repo, _) = Create();
            var created = repo.AddCompany("OldName")!;
            var updated = new Company("NewName", created.Id);

            var result = repo.UpdateCompany(updated);

            Assert.NotNull(result);
            Assert.Equal("NewName", result!.Name);
            Assert.Equal(created.Id, result.Id);
        }

        [Fact]
        public void RemoveCompany_RemovesCompanyAndDisconnectsEmployees()
        {
            var (_, repo, _) = Create();
            var company = repo.AddCompany("Test")!;
            var employee = repo.AddEmployee("Ivan", company)!;

            repo.RemoveCompany(company);

            Assert.DoesNotContain(company, repo.Context.Companies);
            Assert.Null(employee.Company);
            Assert.Null(repo.GetCompany(company.Id));
        }
    }
}
