using EventGate.Entities.Companies;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.AuditLogging.EntityFrameworkCore;
using Volo.Abp.BackgroundJobs.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore.Modeling;
using Volo.Abp.FeatureManagement.EntityFrameworkCore;
using Volo.Abp.Identity;
using Volo.Abp.Identity.EntityFrameworkCore;
using Volo.Abp.OpenIddict.EntityFrameworkCore;
using Volo.Abp.PermissionManagement.EntityFrameworkCore;
using Volo.Abp.SettingManagement.EntityFrameworkCore;
using Volo.Abp.TenantManagement;
using Volo.Abp.TenantManagement.EntityFrameworkCore;

namespace EventGate.EntityFrameworkCore;

[ReplaceDbContext(typeof(IIdentityDbContext))]
[ReplaceDbContext(typeof(ITenantManagementDbContext))]
[ConnectionStringName("Default")]
public class EventGateDbContext :
    AbpDbContext<EventGateDbContext>,
    IIdentityDbContext,
    ITenantManagementDbContext
{
    /* Add DbSet properties for your Aggregate Roots / Entities here. */

    #region Custom Entities

    public DbSet<Company> Companies { get; set; }

    #endregion

    #region Entities from the modules

    /* Notice: We only implemented IIdentityDbContext and ITenantManagementDbContext
     * and replaced them for this DbContext. This allows you to perform JOIN
     * queries for the entities of these modules over the repositories easily. You
     * typically don't need that for other modules. But, if you need, you can
     * implement the DbContext interface of the needed module and use ReplaceDbContext
     * attribute just like IIdentityDbContext and ITenantManagementDbContext.
     *
     * More info: Replacing a DbContext of a module ensures that the related module
     * uses this DbContext on runtime. Otherwise, it will use its own DbContext class.
     */

    //Identity
    public DbSet<IdentityUser> Users { get; set; }
    public DbSet<IdentityRole> Roles { get; set; }
    public DbSet<IdentityClaimType> ClaimTypes { get; set; }
    public DbSet<OrganizationUnit> OrganizationUnits { get; set; }
    public DbSet<IdentitySecurityLog> SecurityLogs { get; set; }
    public DbSet<IdentityLinkUser> LinkUsers { get; set; }
    public DbSet<IdentityUserDelegation> UserDelegations { get; set; }
    public DbSet<IdentitySession> Sessions { get; set; }
    // Tenant Management
    public DbSet<Tenant> Tenants { get; set; }
    public DbSet<TenantConnectionString> TenantConnectionStrings { get; set; }

    #endregion

    public EventGateDbContext(DbContextOptions<EventGateDbContext> options)
        : base(options)
    {

    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        /* Include modules to your migration db context */

        builder.ConfigurePermissionManagement();
        builder.ConfigureSettingManagement();
        builder.ConfigureBackgroundJobs();
        builder.ConfigureAuditLogging();
        builder.ConfigureIdentity();
        builder.ConfigureOpenIddict();
        builder.ConfigureFeatureManagement();
        builder.ConfigureTenantManagement();

        /* Configure your own tables/entities inside here */

        builder.Entity<Company>(b =>
        {
            b.ToTable(EventGateConsts.DbTablePrefix + "Companies", EventGateConsts.DbSchema);
            b.ConfigureByConvention(); //auto configure for the base class props

            // Properties
            b.Property(x => x.CompanyName)
                .IsRequired()
                .HasMaxLength(CompanyConsts.MaxCompanyNameLength);

            b.Property(x => x.CommercialRegistrationNumber)
                .IsRequired()
                .HasMaxLength(CompanyConsts.CommercialRegistrationLength);

            b.Property(x => x.VatNumber)
                .IsRequired()
                .HasMaxLength(CompanyConsts.VatNumberLength);

            b.Property(x => x.Industry)
                .IsRequired()
                .HasMaxLength(CompanyConsts.MaxIndustryLength);

            b.Property(x => x.Address)
                .IsRequired()
                .HasMaxLength(CompanyConsts.MaxAddressLength);

            b.Property(x => x.City)
                .IsRequired()
                .HasMaxLength(CompanyConsts.MaxCityLength);

            b.Property(x => x.ContactPersonName)
                .IsRequired()
                .HasMaxLength(CompanyConsts.MaxContactPersonNameLength);

            b.Property(x => x.ContactPersonTitle)
                .IsRequired()
                .HasMaxLength(CompanyConsts.MaxContactPersonTitleLength);

            b.Property(x => x.ContactPersonPhone)
                .IsRequired()
                .HasMaxLength(CompanyConsts.MaxPhoneLength);

            // Indexes
            b.HasIndex(x => x.CommercialRegistrationNumber).IsUnique();
            b.HasIndex(x => x.IdentityUserId);
            b.HasIndex(x => x.VerificationStatus);
        });
    }
}
