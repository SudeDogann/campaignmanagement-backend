using AutoMapper;
using AutoMapper.QueryableExtensions;
using Agate.Application.Dtos.Staff;
using Agate.Application.Interfaces;
using Agate.Data;
using Agate.Domain;
using Microsoft.EntityFrameworkCore;

public class StaffService : IStaffService
{
    private readonly AgateDbContext _context;
    private readonly IMapper _mapper;

    public StaffService(AgateDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }
    public async Task<List<StaffListDto>> GetByGradeAsync(int gradeId)
    {
        var staff = await _context.StaffMembers
            .Include(s => s.Grade)
            .Where(s => s.GradeId == gradeId)
            .ToListAsync();

        return _mapper.Map<List<StaffListDto>>(staff);
    }

    public async Task<List<StaffListDto>> GetAllAsync()
    {
        return await _context.StaffMembers
            .Include(s => s.Grade)
            .AsNoTracking()
            .ProjectTo<StaffListDto>(_mapper.ConfigurationProvider)
            .ToListAsync();
    }

    public async Task<StaffDto?> GetByIdAsync(int id)
    {
        var staff = await _context.StaffMembers
            .Include(s => s.Grade)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.StaffId == id);

        if (staff == null)
            return null;

        return _mapper.Map<StaffDto>(staff);
    }

    public async Task<StaffDto> CreateAsync(StaffCreateDto dto)
    {
        var gradeExists = await _context.StaffGrades.AnyAsync(x => x.GradeId == dto.GradeId);
        if (!gradeExists)
            throw new Exception("Grade not found");

        var staff = _mapper.Map<StaffMember>(dto);

        _context.StaffMembers.Add(staff);
        await _context.SaveChangesAsync();

        return _mapper.Map<StaffDto>(staff);
    }

    public async Task<StaffDto?> UpdateAsync(int id, StaffUpdateDto dto)
    {
        var staff = await _context.StaffMembers.FindAsync(id);
        if (staff == null)
            return null;

        staff.Name = dto.Name;
        staff.GradeId = dto.GradeId;

        await _context.SaveChangesAsync();

        return _mapper.Map<StaffDto>(staff);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var staff = await _context.StaffMembers.FindAsync(id);
        if (staff == null)
            return false;

        _context.StaffMembers.Remove(staff);
        await _context.SaveChangesAsync();
        return true;
    }
}
