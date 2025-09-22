using Linkup.domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkup.infrastructure.EfMapping
{
    public class VerificationTokenConfiguration : IEntityTypeConfiguration<VerificationToken>
    {
        public void Configure(EntityTypeBuilder<VerificationToken> builder)
        {
            builder.ToTable("verfication_tokens");
            builder.HasKey(vt => vt.TokenId);
            builder.Property(vt=>vt.TokenId).HasColumnName("token_id");
            builder.Property(vt=>vt.UserId).HasColumnName("user_id");
            builder.HasOne(vt=>vt.User).WithOne(u=>u.VerificationToken).HasForeignKey<VerificationToken>(vt=>vt.UserId).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
