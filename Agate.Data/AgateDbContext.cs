using Agate.Domain; 
using Microsoft.EntityFrameworkCore;

namespace Agate.Data
{
    public class AgateDbContext : DbContext
    {
        public AgateDbContext(DbContextOptions<AgateDbContext> options) : base(options)
        {
        }

        public DbSet<StaffMember> StaffMembers { get; set; }
        public DbSet<StaffGrade> StaffGrades { get; set; }
        public DbSet<GradeRate> GradeRates { get; set; }

        public DbSet<Client> Clients { get; set; }
        public DbSet<Campaign> Campaigns { get; set; }
        public DbSet<StaffAssignment> StaffAssignments { get; set; }
        public DbSet<ClientContact> ClientContacts { get; set; }
        public DbSet<CampaignPayment> CampaignPayments { get; set; }

   
        public DbSet<Advert> Adverts { get; set; }
        public DbSet<ConceptNote> ConceptNotes { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
           
            modelBuilder.Entity<Advert>().HasKey(a => a.AdvertId);
            modelBuilder.Entity<Campaign>().HasKey(c => c.CampaignId);
            modelBuilder.Entity<CampaignPayment>().HasKey(cp => cp.PaymentId);
            modelBuilder.Entity<Client>().HasKey(cl => cl.ClientId);
            modelBuilder.Entity<ClientContact>().HasKey(cc => cc.ClientContactId);
            modelBuilder.Entity<ConceptNote>().HasKey(cn => cn.NoteId);
            modelBuilder.Entity<GradeRate>().HasKey(gr => gr.GradeRateId);
            modelBuilder.Entity<StaffAssignment>().HasKey(sa => sa.StaffAssignmentId);
            modelBuilder.Entity<StaffGrade>().HasKey(sg => sg.GradeId);
            modelBuilder.Entity<StaffMember>().HasKey(sm => sm.StaffId);

            
            modelBuilder.Entity<Campaign>()
                .HasOne(c => c.Manager)
                .WithMany(s => s.ManagedCampaigns)
                .HasForeignKey(c => c.ManagerStaffId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ConceptNote>()
                .HasOne(cn => cn.Creator)
                .WithMany(sm => sm.CreatedConceptNotes)
                .HasForeignKey(cn => cn.CreatorStaffId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<StaffMember>()
                .HasOne(sm => sm.Grade)
                .WithMany(sg => sg.StaffMembers)
                .HasForeignKey(sm => sm.GradeId);

            modelBuilder.Entity<GradeRate>()
                .HasOne(gr => gr.Grade)
                .WithMany(sg => sg.GradeRates)
                .HasForeignKey(gr => gr.GradeId);

            modelBuilder.Entity<Campaign>()
            .Property(c => c.Status)
             .HasConversion<string>();

            modelBuilder.Entity<StaffAssignment>()
        .HasOne(sa => sa.StaffMember)
        .WithMany(sm => sm.StaffAssignments)
        .HasForeignKey(sa => sa.StaffId)
        .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<StaffAssignment>()
                .HasOne(sa => sa.Campaign)
                .WithMany(c => c.StaffAssignments)
                .HasForeignKey(sa => sa.CampaignId)
                .OnDelete(DeleteBehavior.Restrict);

            base.OnModelCreating(modelBuilder);
        }
    }
}