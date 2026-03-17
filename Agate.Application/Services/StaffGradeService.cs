using Agate.Application.Dtos.StaffGrade;
using Agate.Application.Interfaces;
using Agate.Data;
using Microsoft.EntityFrameworkCore;
using AutoMapper;

public class StaffGradeService : IStaffGradeService
{
    private readonly AgateDbContext _context;
    private readonly IMapper _mapper;

    public StaffGradeService(AgateDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<StaffGradeDto>> GetAllAsync()
    {
        var grades = await _context.StaffGrades.ToListAsync();
        return _mapper.Map<List<StaffGradeDto>>(grades);
    }
}
