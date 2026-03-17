using AutoMapper;
using Agate.Application.Dtos.StaffAssignment;
using Agate.Application.Interfaces;
using Agate.Data;
using Agate.Domain;
using Microsoft.EntityFrameworkCore;

public class StaffAssignmentService : IStaffAssignmentService
{
    private readonly AgateDbContext _context;
    private readonly IMapper _mapper;

    public StaffAssignmentService(AgateDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<StaffAssignmentDto> AssignStaffAsync(StaffAssignmentCreateDto dto)
    {
        // 1️⃣ Staff var mı?
        var staffExists = await _context.StaffMembers.AnyAsync(x => x.StaffId == dto.StaffId);
        if (!staffExists)
            throw new Exception("Staff not found");

        // 2️⃣ Campaign var mı?
        var campaignExists = await _context.Campaigns.AnyAsync(x => x.CampaignId == dto.CampaignId);
        if (!campaignExists)
            throw new Exception("Campaign not found");

        // 3️⃣ Daha önce atanmış mı?
        var alreadyAssigned = await _context.StaffAssignments
            .AnyAsync(x => x.StaffId == dto.StaffId && x.CampaignId == dto.CampaignId);

        if (alreadyAssigned)
            throw new Exception("Staff already assigned to this campaign");

        var assignment = new StaffAssignment
        {
            StaffId = dto.StaffId,
            CampaignId = dto.CampaignId
        };

        try
        {
            _context.StaffAssignments.Add(assignment);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            var innerMessage = ex.InnerException?.Message;
            throw new Exception(innerMessage ?? ex.Message);
        }


        // tekrar include ile çekiyoruz (DTO için)
        var result = await _context.StaffAssignments
            .Include(sa => sa.StaffMember)
            .Include(sa => sa.Campaign)
            .FirstAsync(sa => sa.StaffAssignmentId == assignment.StaffAssignmentId);

        return _mapper.Map<StaffAssignmentDto>(result);
    }

    public async Task<bool> RemoveStaffAsync(int staffAssignmentId)
    {
        var assignment = await _context.StaffAssignments
            .FirstOrDefaultAsync(x => x.StaffAssignmentId == staffAssignmentId);

        if (assignment == null)
            return false;

        _context.StaffAssignments.Remove(assignment);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<StaffAssignmentDto>> GetByCampaignIdAsync(int campaignId)
    {
        return await _context.StaffAssignments
            .Where(x => x.CampaignId == campaignId)
            .Include(x => x.StaffMember)
            .Include(x => x.Campaign)
            .Select(x => new StaffAssignmentDto
            {
                StaffAssignmentId = x.StaffAssignmentId,
                StaffId = x.StaffId,
                StaffName = x.StaffMember.Name,
                CampaignId = x.CampaignId,
                CampaignTitle = x.Campaign.Title
            })
            .ToListAsync();
    }
}
