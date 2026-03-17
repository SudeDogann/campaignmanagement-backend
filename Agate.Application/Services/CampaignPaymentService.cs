using Agate.Application.Dtos.CampaignPayment;
using Agate.Application.Interfaces;
using Agate.Data;
using Agate.Domain;
using Microsoft.EntityFrameworkCore;

public class CampaignPaymentService : ICampaignPaymentService
{
    private readonly AgateDbContext _context;

    public CampaignPaymentService(AgateDbContext context)
    {
        _context = context;
    }

    public async Task<CampaignPaymentDto> AddPaymentAsync(CampaignPaymentCreateDto dto)
    {
        // 1️⃣ Campaign var mı?
        var campaign = await _context.Campaigns
            .FirstOrDefaultAsync(x => x.CampaignId == dto.CampaignId);

        if (campaign == null)
            throw new Exception("Campaign not found");

        // 2️⃣ Payment oluştur
        var payment = new CampaignPayment
        {
            CampaignId = dto.CampaignId,
            Amount = dto.Amount,
            PaymentDate = dto.PaymentDate,
            Description = dto.Description
        };

        _context.CampaignPayments.Add(payment);

        // 3️⃣ Campaign actual cost güncelle (ÇOK ÖNEMLİ)
        campaign.ActualCost += dto.Amount;

        await _context.SaveChangesAsync();

        // 4️⃣ DTO dön
        return new CampaignPaymentDto
        {
            PaymentId = payment.PaymentId,
            CampaignId = payment.CampaignId,
            Amount = payment.Amount,
            PaymentDate = payment.PaymentDate,
            Description = payment.Description
        };
    }

    public async Task<List<CampaignPaymentDto>> GetByCampaignIdAsync(int campaignId)
    {
        return await _context.CampaignPayments
            .Where(x => x.CampaignId == campaignId)
            .OrderByDescending(x => x.PaymentDate)
            .Select(x => new CampaignPaymentDto
            {
                PaymentId = x.PaymentId,
                CampaignId = x.CampaignId,
                Amount = x.Amount,
                PaymentDate = x.PaymentDate,
                Description = x.Description
            })
            .ToListAsync();
    }

    public async Task<bool> DeletePaymentAsync(int paymentId)
    {
        var payment = await _context.CampaignPayments
            .Include(x => x.Campaign)
            .FirstOrDefaultAsync(x => x.PaymentId == paymentId);

        if (payment == null)
            return false;

        // ❗ Silince actual cost geri düş
        payment.Campaign.ActualCost -= payment.Amount;

        _context.CampaignPayments.Remove(payment);
        await _context.SaveChangesAsync();

        return true;
    }
}

