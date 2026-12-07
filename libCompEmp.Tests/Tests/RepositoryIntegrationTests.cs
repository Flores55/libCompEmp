using Xunit;

namespace libCompEmp.Tests.Tests
{
    public class RepositoryIntegrationTests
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
        public void FullWorkflow_CompaniesAndEmployees_AreConsistent()
        {
            var (context, repo, _) = Create();

            var google = repo.AddCompany("Google")!;
            var yandex = repo.AddCompany("Yandex")!;
            var ivan = repo.AddEmployee("Ivan", google)!;
            var pavel = repo.AddEmployee("Pavel", google.Id)!;
            var danil = repo.AddEmployee("Danil", yandex)!;

            Assert.Contains(google, context.Companies);
            Assert.Contains(yandex, context.Companies);

            Assert.Equal(google.Id, ivan.CompanyId);
            Assert.Equal(google.Id, pavel.CompanyId);
            Assert.Equal(yandex.Id, danil.CompanyId);
            Assert.Contains(ivan, google.Employees);
            Assert.Contains(pavel, google.Employees);
            Assert.Contains(danil, yandex.Employees);

            Assert.Same(google, repo.GetCompany(google.Id));
            Assert.Same(yandex, repo.GetCompany(yandex.Id));

            Assert.Same(ivan, repo.GetEmployee(ivan.Id, google.Id));
            Assert.Same(pavel, repo.GetEmployee(pavel.Id, google.Id));
            Assert.Same(danil, repo.GetEmployee(danil.Id, yandex.Id));

            Assert.Equal(2, repo.GetEmployees(google).Count());
            Assert.Single(repo.GetEmployees(yandex));
        }

        [Fact]
        public void RemoveCompany_DeletesCompanyAndDisconnectsAllEmployees()
        {
            var (_, repo, _) = Create();
            var company = repo.AddCompany("CascadeCompany")!;
            var emp1 = repo.AddEmployee("Employee 1", company)!;
            var emp2 = repo.AddEmployee("Employee 2", company)!;

            repo.RemoveCompany(company);

            Assert.Null(repo.GetCompany(company.Id));
            Assert.Null(repo.GetEmployee(emp1.Id, company.Id));
            Assert.Null(repo.GetEmployee(emp2.Id, company.Id));
            Assert.Null(emp1.Company);
            Assert.Null(emp2.Company);
        }
    }
}
