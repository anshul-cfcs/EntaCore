using System;
using System.Collections.Generic;
using Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public partial class TenantDbContext : DbContext
{
    public TenantDbContext()
    {
    }

    public TenantDbContext(DbContextOptions<TenantDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<CompanyMaster> CompanyMasters { get; set; }

    public virtual DbSet<DepartmentMaster> DepartmentMasters { get; set; }

    public virtual DbSet<DesignationMaster> DesignationMasters { get; set; }

    public virtual DbSet<DocCategoryMaster> DocCategoryMasters { get; set; }

    public virtual DbSet<DocSubCategoryMaster> DocSubCategoryMasters { get; set; }

    public virtual DbSet<DocSubCategoryMasterLevel2> DocSubCategoryMasterLevel2s { get; set; }

    public virtual DbSet<DocumentAccessLog> DocumentAccessLogs { get; set; }

    public virtual DbSet<DocumentFileMaster> DocumentFileMasters { get; set; }

    public virtual DbSet<DocumentMaster> DocumentMasters { get; set; }

    public virtual DbSet<DocumentTypeMaster> DocumentTypeMasters { get; set; }

    public virtual DbSet<DocumentUpdateLog> DocumentUpdateLogs { get; set; }

    public virtual DbSet<EmployeeMasterTenant> EmployeeMasterTenants { get; set; }

    public virtual DbSet<EmployeeTypeMaster> EmployeeTypeMasters { get; set; }

    public virtual DbSet<ImprovementFileDetail> ImprovementFileDetails { get; set; }

    public virtual DbSet<ImprovementMaster> ImprovementMasters { get; set; }

    public virtual DbSet<MailConfigurationMasterTenant> MailConfigurationMasterTenants { get; set; }

    public virtual DbSet<PlantMaster> PlantMasters { get; set; }

    public virtual DbSet<PriorityMaster> PriorityMasters { get; set; }

    public virtual DbSet<StatusMaster> StatusMasters { get; set; }

    public virtual DbSet<TenantCountryMaster> TenantCountryMasters { get; set; }

    public virtual DbSet<TenantRoleMaster> TenantRoleMasters { get; set; }

    public virtual DbSet<TenantStateMaster> TenantStateMasters { get; set; }

    public virtual DbSet<WorkAssignmentMaster> WorkAssignmentMasters { get; set; }

    public virtual DbSet<WorkStatusMaster> WorkStatusMasters { get; set; }

    public virtual DbSet<WorkUpdateLog> WorkUpdateLogs { get; set; }

    public virtual DbSet<ZoneMaster> ZoneMasters { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CompanyMaster>(entity =>
        {
            entity.HasKey(e => e.CompanyId).HasName("PK__CompanyM__2D971C4C5E99A980");

            entity.ToTable("CompanyMaster");

            entity.Property(e => e.CompanyId).HasColumnName("CompanyID");
            entity.Property(e => e.AddressLine1)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.AddressLine2)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.CityName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.CompanyLogo)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.CompanyName)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.CountryId).HasColumnName("CountryID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())", "DF__CompanyMa__Creat__5070F446")
                .HasColumnType("datetime");
            entity.Property(e => e.FinancialYearStartMonth).HasDefaultValue((byte)4, "DF_CompanyMaster_FinancialYearStartMonth");
            entity.Property(e => e.Gstno)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("GSTNo");
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF__CompanyMa__IsAct__4D94879B");
            entity.Property(e => e.MailId)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("MailID");
            entity.Property(e => e.Mobile)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Pin)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("PIN");
            entity.Property(e => e.StateId).HasColumnName("StateID");
            entity.Property(e => e.SubTitle)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
        });

        modelBuilder.Entity<DepartmentMaster>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("DepartmentMaster");

            entity.Property(e => e.DepartmentId)
                .ValueGeneratedOnAdd()
                .HasColumnName("DepartmentID");
            entity.Property(e => e.DepartmentName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<DesignationMaster>(entity =>
        {
            entity.HasKey(e => e.DesignationId);

            entity.ToTable("DesignationMaster");

            entity.Property(e => e.DesignationId).HasColumnName("DesignationID");
            entity.Property(e => e.Active).HasDefaultValue(true, "DF_DesignationMaster_Active");
            entity.Property(e => e.DesignationName)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<DocCategoryMaster>(entity =>
        {
            entity.HasKey(e => e.CategoryId);

            entity.ToTable("DocCategoryMaster");

            entity.Property(e => e.CategoryId).HasColumnName("CategoryID");
            entity.Property(e => e.Active).HasDefaultValue(true, "DF_DocCategoryMaster_Status");
            entity.Property(e => e.AddDate).HasColumnType("datetime");
            entity.Property(e => e.CategoryName)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.Remark)
                .HasMaxLength(6000)
                .IsUnicode(false);
        });

        modelBuilder.Entity<DocSubCategoryMaster>(entity =>
        {
            entity.HasKey(e => e.SubCatId);

            entity.ToTable("DocSubCategoryMaster");

            entity.Property(e => e.SubCatId).HasColumnName("SubCatID");
            entity.Property(e => e.Active).HasDefaultValue(true, "DF_DocSubCategoryMaster_Status");
            entity.Property(e => e.AddDate).HasColumnType("datetime");
            entity.Property(e => e.CategoryId).HasColumnName("CategoryID");
            entity.Property(e => e.Remark)
                .HasMaxLength(6000)
                .IsUnicode(false);
            entity.Property(e => e.SubCatName)
                .HasMaxLength(150)
                .IsUnicode(false);
        });

        modelBuilder.Entity<DocSubCategoryMasterLevel2>(entity =>
        {
            entity.HasKey(e => e.SubCatId2);

            entity.ToTable("DocSubCategoryMasterLevel2");

            entity.Property(e => e.SubCatId2).HasColumnName("SubCatID2");
            entity.Property(e => e.Active).HasDefaultValue(true, "DF_DocSubCategoryMasterLevel2_Status");
            entity.Property(e => e.AddDate).HasColumnType("datetime");
            entity.Property(e => e.Remark)
                .HasMaxLength(6000)
                .IsUnicode(false);
            entity.Property(e => e.SubCatId).HasColumnName("SubCatID");
            entity.Property(e => e.SubCatName2)
                .HasMaxLength(200)
                .IsUnicode(false);
        });

        modelBuilder.Entity<DocumentAccessLog>(entity =>
        {
            entity.HasKey(e => e.AccessLogId).HasName("PK__Document__9ABDB0FF123B2E2C");

            entity.ToTable("DocumentAccessLog");

            entity.Property(e => e.AccessLogId)
                .ValueGeneratedNever()
                .HasColumnName("AccessLogID");
            entity.Property(e => e.AccessAt).HasColumnType("datetime");
            entity.Property(e => e.DocTypeId).HasColumnName("DocTypeID");
            entity.Property(e => e.DocTypeName)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.DocumentId).HasColumnName("DocumentID");
            entity.Property(e => e.FileId).HasColumnName("FileID");
            entity.Property(e => e.Ip)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("IP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.OriginalFileName)
                .HasMaxLength(2000)
                .IsUnicode(false);
        });

        modelBuilder.Entity<DocumentFileMaster>(entity =>
        {
            entity.HasKey(e => e.FileId);

            entity.ToTable("DocumentFileMaster");

            entity.Property(e => e.FileId)
                .ValueGeneratedNever()
                .HasColumnName("FileID");
            entity.Property(e => e.ApprovalDate).HasColumnType("datetime");
            entity.Property(e => e.ApprovalRemark)
                .HasMaxLength(2000)
                .IsUnicode(false);
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.DocumentId).HasColumnName("DocumentID");
            entity.Property(e => e.DocumentTypeId).HasColumnName("DocumentTypeID");
            entity.Property(e => e.FileName)
                .HasMaxLength(2000)
                .IsUnicode(false);
            entity.Property(e => e.FileSize).HasColumnType("numeric(12, 2)");
            entity.Property(e => e.OriginalFileName)
                .HasMaxLength(2000)
                .IsUnicode(false);
            entity.Property(e => e.Status).HasDefaultValue(1, "DF_DocumentFileMaster_Status");
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
        });

        modelBuilder.Entity<DocumentMaster>(entity =>
        {
            entity.HasKey(e => e.DocumentId);

            entity.ToTable("DocumentMaster");

            entity.Property(e => e.DocumentId)
                .ValueGeneratedNever()
                .HasColumnName("DocumentID");
            entity.Property(e => e.ApprovalDate).HasColumnType("datetime");
            entity.Property(e => e.ApprovalRemark)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.CategoryId).HasColumnName("CategoryID");
            entity.Property(e => e.CompanyId).HasColumnName("CompanyID");
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.DepartmentId).HasColumnName("DepartmentID");
            entity.Property(e => e.DocumentName)
                .HasMaxLength(2000)
                .IsUnicode(false);
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_DocumentMaster_IsActive");
            entity.Property(e => e.PlantId).HasColumnName("PlantID");
            entity.Property(e => e.Remark)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.SubCatId).HasColumnName("SubCatID");
            entity.Property(e => e.SubCatId2).HasColumnName("SubCatID2");
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
        });

        modelBuilder.Entity<DocumentTypeMaster>(entity =>
        {
            entity.HasKey(e => e.DocTypeId).HasName("PK_DocTypeMaster");

            entity.ToTable("DocumentTypeMaster");

            entity.Property(e => e.DocTypeId).HasColumnName("DocTypeID");
            entity.Property(e => e.DocTypeName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_DocTypeMaster_IsActive");
        });

        modelBuilder.Entity<DocumentUpdateLog>(entity =>
        {
            entity.HasKey(e => e.LogId).HasName("PK__Document__5E5499A8FE7607E3");

            entity.ToTable("DocumentUpdateLog");

            entity.Property(e => e.LogId).HasColumnName("LogID");
            entity.Property(e => e.DocumentId).HasColumnName("DocumentID");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
        });

        modelBuilder.Entity<EmployeeMasterTenant>(entity =>
        {
            entity.HasKey(e => e.EmployeeId).HasName("PK_EmployeeMaster");

            entity.ToTable("EmployeeMaster_Tenant");

            entity.Property(e => e.EmployeeId)
                .HasDefaultValueSql("(newid())", "DF__EmployeeM__Emplo__76969D2E")
                .HasColumnName("EmployeeID");
            entity.Property(e => e.AadharNo)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.CareOfPersonName)
                .HasMaxLength(300)
                .IsUnicode(false);
            entity.Property(e => e.CareOfTypeText)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Comments)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.CompanyId).HasColumnName("CompanyID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())", "DF__EmployeeM__Creat__7A672E12")
                .HasColumnType("datetime");
            entity.Property(e => e.DepartmentId).HasColumnName("DepartmentID");
            entity.Property(e => e.DesignationId).HasColumnName("DesignationID");
            entity.Property(e => e.Dob).HasColumnType("datetime");
            entity.Property(e => e.EmailId)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("EmailID");
            entity.Property(e => e.EmpTypeId).HasColumnName("EmpTypeID");
            entity.Property(e => e.EmployeeCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.FirstName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FullName)
                .HasMaxLength(302)
                .IsUnicode(false)
                .HasComputedColumnSql("((Trim(isnull([FirstName]+' ',''))+isnull([MiddleName]+' ',''))+isnull([LastName],''))", true);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.LastName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ManagerId).HasColumnName("ManagerID");
            entity.Property(e => e.MiddleName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Mobile)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.PanNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Pfno)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("PFNO");
            entity.Property(e => e.PlantId).HasColumnName("PlantID");
            entity.Property(e => e.ProfilePhoto)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.RoleId).HasColumnName("RoleID");
            entity.Property(e => e.SignatureImage)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.SubManagerId).HasColumnName("SubManagerID");
            entity.Property(e => e.SuperManagerId).HasColumnName("SuperManagerID");
            entity.Property(e => e.TeamId).HasColumnName("TeamID");
            entity.Property(e => e.TitleName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
            entity.Property(e => e.ZoneId).HasColumnName("ZoneID");

            entity.HasOne(d => d.Manager).WithMany(p => p.InverseManager)
                .HasForeignKey(d => d.ManagerId)
                .HasConstraintName("FK_EmployeeMaster_Manager");

            entity.HasOne(d => d.SuperManager).WithMany(p => p.InverseSuperManager)
                .HasForeignKey(d => d.SuperManagerId)
                .HasConstraintName("FK_EmployeeMaster_SuperManager");
        });

        modelBuilder.Entity<EmployeeTypeMaster>(entity =>
        {
            entity.HasKey(e => e.TypeId).HasName("PK__Employee__516F03959BFDBD25");

            entity.ToTable("EmployeeTypeMaster");

            entity.Property(e => e.TypeId).HasColumnName("TypeID");
            entity.Property(e => e.TypeName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<ImprovementFileDetail>(entity =>
        {
            entity.HasKey(e => e.FileId);

            entity.ToTable("ImprovementFileDetail");

            entity.Property(e => e.FileId)
                .ValueGeneratedNever()
                .HasColumnName("FileID");
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.DeletedAt).HasColumnType("datetime");
            entity.Property(e => e.FileName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FileTypeId).HasColumnName("FileTypeID");
            entity.Property(e => e.ImprovementId).HasColumnName("ImprovementID");
            entity.Property(e => e.OriginalFileName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
        });

        modelBuilder.Entity<ImprovementMaster>(entity =>
        {
            entity.HasKey(e => e.ImprovementId);

            entity.ToTable("ImprovementMaster");

            entity.Property(e => e.ImprovementId)
                .ValueGeneratedNever()
                .HasColumnName("ImprovementID");
            entity.Property(e => e.CompanyId).HasColumnName("CompanyID");
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.DepartmentId).HasColumnName("DepartmentID");
            entity.Property(e => e.Description)
                .HasMaxLength(2500)
                .IsUnicode(false);
            entity.Property(e => e.ImprovementTitle)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.IsLock).HasDefaultValue(false, "DF_ImprovementMaster_IsLock");
            entity.Property(e => e.LockDate).HasColumnType("datetime");
            entity.Property(e => e.PlantId).HasColumnName("PlantID");
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
        });

        modelBuilder.Entity<MailConfigurationMasterTenant>(entity =>
        {
            entity.HasKey(e => e.MailConfigurationId).HasName("PK__MailConf__9B1218A6F4832A26");

            entity.ToTable("MailConfigurationMaster_Tenant");

            entity.Property(e => e.MailConfigurationId)
                .HasDefaultValueSql("(newid())")
                .HasColumnName("MailConfigurationID");
            entity.Property(e => e.ContactEmail)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.ContactNo)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.DisplayTenantAddress)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.DisplayTenantName)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.FromMailId)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("FromMailID");
            entity.Property(e => e.FromName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsDms).HasColumnName("IsDMS");
            entity.Property(e => e.SenderMailId)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("SenderMailID");
            entity.Property(e => e.SenderPasswordHash)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.ServiceName)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Smtpport).HasColumnName("SMTPPort");
            entity.Property(e => e.Smtpserver)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("SMTPServer");
            entity.Property(e => e.SslMode).HasDefaultValue(true);
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
        });

        modelBuilder.Entity<PlantMaster>(entity =>
        {
            entity.HasKey(e => e.PlantId).HasName("PK__PlantMas__98FE46BC0A81E3A6");

            entity.ToTable("PlantMaster");

            entity.Property(e => e.PlantId).HasColumnName("PlantID");
            entity.Property(e => e.CompanyId).HasColumnName("CompanyID");
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.PlantAddress)
                .HasMaxLength(2000)
                .IsUnicode(false);
            entity.Property(e => e.PlantManagerId).HasColumnName("PlantManagerID");
            entity.Property(e => e.PlantManagerName)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.PlantName)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
            entity.Property(e => e.ZoneId).HasColumnName("ZoneID");
        });

        modelBuilder.Entity<PriorityMaster>(entity =>
        {
            entity.HasKey(e => e.PriorityId);

            entity.ToTable("PriorityMaster");

            entity.Property(e => e.PriorityId)
                .ValueGeneratedNever()
                .HasColumnName("PriorityID");
            entity.Property(e => e.PriorityHtml)
                .HasMaxLength(200)
                .HasColumnName("PriorityHTML");
            entity.Property(e => e.PriorityName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<StatusMaster>(entity =>
        {
            entity.HasKey(e => e.StatusId).HasName("PK_Status");

            entity.ToTable("StatusMaster");

            entity.Property(e => e.StatusId).HasColumnName("StatusID");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsDms).HasColumnName("IsDMS");
            entity.Property(e => e.StatusHtml)
                .HasMaxLength(100)
                .HasColumnName("StatusHTML");
            entity.Property(e => e.StatusName).HasMaxLength(100);
        });

        modelBuilder.Entity<TenantCountryMaster>(entity =>
        {
            entity.HasKey(e => e.CountryId);

            entity.ToTable("Tenant_CountryMaster");

            entity.Property(e => e.CountryId).HasColumnName("CountryID");
            entity.Property(e => e.CountryCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.CountryName).HasMaxLength(150);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())", "DF__CountryMa__Creat__69C6B1F5")
                .HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF__CountryMa__IsAct__67DE6983");
            entity.Property(e => e.TenantId).HasColumnName("TenantID");
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
        });

        modelBuilder.Entity<TenantRoleMaster>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("PK__Tenant_R__8AFACE3AF55E61AA");

            entity.ToTable("Tenant_RoleMaster");

            entity.Property(e => e.RoleId)
                .ValueGeneratedNever()
                .HasColumnName("RoleID");
            entity.Property(e => e.Description)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.RoleCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.RoleName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TenantStateMaster>(entity =>
        {
            entity.HasKey(e => e.StateId);

            entity.ToTable("Tenant_StateMaster");

            entity.Property(e => e.StateId).HasColumnName("StateID");
            entity.Property(e => e.CountryId).HasColumnName("CountryID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())", "DF__StateMast__Creat__6E8B6712")
                .HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF__StateMast__IsAct__6CA31EA0");
            entity.Property(e => e.StateCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.StateName).HasMaxLength(150);
            entity.Property(e => e.StateShortCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TenantId).HasColumnName("TenantID");
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
        });

        modelBuilder.Entity<WorkAssignmentMaster>(entity =>
        {
            entity.HasKey(e => e.WorkId);

            entity.ToTable("WorkAssignmentMaster");

            entity.Property(e => e.WorkId)
                .ValueGeneratedNever()
                .HasColumnName("WorkID");
            entity.Property(e => e.AdminRemark)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.PriorityId).HasColumnName("PriorityID");
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
            entity.Property(e => e.UserRemark)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.WorkDescription)
                .HasMaxLength(2000)
                .IsUnicode(false);
            entity.Property(e => e.WorkInchargeId).HasColumnName("WorkInchargeID");
            entity.Property(e => e.WorkStatusId).HasColumnName("WorkStatusID");
            entity.Property(e => e.WorkTitle)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<WorkStatusMaster>(entity =>
        {
            entity.HasKey(e => e.WorkStatusId);

            entity.ToTable("WorkStatusMaster");

            entity.Property(e => e.WorkStatusId)
                .ValueGeneratedNever()
                .HasColumnName("WorkStatusID");
            entity.Property(e => e.WorkStatusHtml)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("WorkStatusHTML");
            entity.Property(e => e.WorkStatusName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<WorkUpdateLog>(entity =>
        {
            entity.HasKey(e => e.WorkUpdateId).HasName("PK_PendingWorkUpdate");

            entity.ToTable("WorkUpdateLog");

            entity.Property(e => e.WorkUpdateId).HasColumnName("WorkUpdateID");
            entity.Property(e => e.AdminUpdateDate).HasColumnType("datetime");
            entity.Property(e => e.AdminUpdateRemark)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.UpdateRemark)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.WorkId).HasColumnName("WorkID");
        });

        modelBuilder.Entity<ZoneMaster>(entity =>
        {
            entity.HasKey(e => e.ZoneId).HasName("PK__ZoneMast__601667950EA397F1");

            entity.ToTable("ZoneMaster");

            entity.Property(e => e.ZoneId).HasColumnName("ZoneID");
            entity.Property(e => e.CompanyId).HasColumnName("CompanyID");
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
            entity.Property(e => e.ZoneManagerId).HasColumnName("ZoneManagerID");
            entity.Property(e => e.ZoneManagerName)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.ZoneName)
                .HasMaxLength(200)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
