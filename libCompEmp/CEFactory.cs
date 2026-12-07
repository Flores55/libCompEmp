using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace libCompEmp
{
    public class CEFactory : IDisposable
    {
        private readonly Repository _repo;
        private bool _disposed;

        public CEFactory(Repository repository)
        {
            _repo = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        private ApplicationContext Context => _repo.Context;

        public Company CreateCompany(string companyName)
        {
            ThrowIfDisposed();

            var company = new Company(companyName, GenerateCompanyId());
            Context.Companies.Add(company);
            return company;
        }

        public Employee? CreateEmployee(string employeeName, int companyId)
        {
            ThrowIfDisposed();

            var company = Context.Companies.FirstOrDefault(c => c.Id == companyId);
            if (company is null)
            {
                return null;
            }

            return CreateEmployee(employeeName, company);
        }

        public Employee? CreateEmployee(string employeeName, Company company)
        {
            ThrowIfDisposed();

            if (company is null || string.IsNullOrWhiteSpace(employeeName))
            {
                return null;
            }

            var employee = new Employee(employeeName, GenerateEmployeeId(company), company);
            company.Employees.Add(employee);
            return employee;
        }

        private int GenerateCompanyId()
        {
            return Context.Companies.Count == 0 ? 1 : Context.Companies.Max(c => c.Id) + 1;
        }

        private int GenerateEmployeeId(Company company)
        {
            return company.Employees.Count == 0 ? 1 : company.Employees.Max(e => e.Id) + 1;
        }

        private void ThrowIfDisposed()
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(nameof(CEFactory));
            }
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            GC.SuppressFinalize(this);
        }
    }
}
