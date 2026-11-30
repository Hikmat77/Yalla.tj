using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

public class CompanyRepository(AppDbContext appDbContext) : ICompanyRepository
{
    private readonly AppDbContext _context = appDbContext;

    public async Task<bool> AddCompanyAsync(Company company)
    {
        await _context.Companies.AddAsync(company);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteCompanyAsync(int id)
    {
        var company = await _context.Companies.FirstOrDefaultAsync(x => x.Id == id);
        if (company is null)
        {
            return false;
        }

        _context.Companies.Remove(company);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<PagedResult<Company>> GetCompaniesAsync(CompanyFilter filter)
    {
        var query = _context.Companies.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Name))
        {
            var name = filter.Name.Trim();
            query = query.Where(x => x.Name.Contains(name));
        }

        if (!string.IsNullOrWhiteSpace(filter.Address))
        {
            var address = filter.Address.Trim();
            query = query.Where(x => x.Address.Contains(address));
        }

        if (!string.IsNullOrWhiteSpace(filter.Phone))
        {
            var phone = filter.Phone.Trim();
            query = query.Where(x => x.Phone.Contains(phone));
        }

        if (!string.IsNullOrWhiteSpace(filter.Email))
        {
            var email = filter.Email.Trim();
            query = query.Where(x => x.Email.Contains(email));
        }

        var totalCount = await query.CountAsync();
        var skip = (int)Math.Min((long)(filter.PageNumber - 1) * filter.PageSize, int.MaxValue);
        var items = await query
            .OrderBy(x => x.Id)
            .Skip(skip)
            .Take(filter.PageSize)
            .ToListAsync();

        return new PagedResult<Company>(items, totalCount, filter.PageNumber, filter.PageSize);
    }

    public Task<Company?> GetCompanyAsync(int id)
    {
        return _context.Companies.FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<bool> UpdateCompanyAsync(Company company)
    {
        var existingCompany = await _context.Companies.FirstOrDefaultAsync(x => x.Id == company.Id);
        if (existingCompany is null)
        {
            return false;
        }

        existingCompany.Name = company.Name;
        existingCompany.Address = company.Address;
        existingCompany.Phone = company.Phone;
        existingCompany.Email = company.Email;
        existingCompany.UpdatedAt = DateTime.UtcNow;

        return await _context.SaveChangesAsync() > 0;
    }
}
