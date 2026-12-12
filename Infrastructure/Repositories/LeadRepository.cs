using Application.DTOs.Lead;
using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class LeadRepository(AppDbContext appDbContext) : ILeadRepository
{
    private readonly AppDbContext _context = appDbContext;

    public async Task<bool> AddLeadAsync(Lead lead)
    {
        _context.Leads.Add(lead);
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<bool> UpdateLeadAsync(Lead lead)
    {
        _context.Leads.Update(lead);
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<bool> DeleteLeadAsync(int id)
    {
        var lead = await _context.Leads.FirstOrDefaultAsync(x => x.Id == id);
        if (lead == null)
        {
            return false;
        }

        _context.Leads.Remove(lead);
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<Lead?> GetLeadAsync(int id)
    {
        return await _context.Leads.FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<(List<Lead> Leads, int TotalRecords)> GetLeadsAsync(LeadFilter filter)
    {
        var leads = _context.Leads.AsNoTracking().AsQueryable();

        if (filter.Status.HasValue)
        {
            leads = leads.Where(x => x.Status == filter.Status.Value);
        }

        var totalRecords = await leads.CountAsync();

        var pageLeads = await leads
            .OrderBy(x => x.Id)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        return (pageLeads, totalRecords);
    }

    public async Task<bool> ConvertToStudentAsync(Lead lead, Student student)
    {
        lead.Student = student;
        lead.Status = LeadStatus.Enrolled;

        _context.Leads.Update(lead);
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<bool> PhoneExistsAsync(string phone, int? exceptId = null)
    {
        var leads = _context.Leads.Where(x => x.Phone == phone);

        if (exceptId.HasValue)
        {
            leads = leads.Where(x => x.Id != exceptId.Value);
        }

        return await leads.AnyAsync();
    }

    public async Task<bool> CourseExistsAsync(int courseId)
    {
        return await _context.Courses.AnyAsync(x => x.Id == courseId);
    }
    public async Task<bool> StudentPhoneExistsAsync(string phone)
    {
        return await _context.Students.AnyAsync(x => x.Phone == phone);
    }

}