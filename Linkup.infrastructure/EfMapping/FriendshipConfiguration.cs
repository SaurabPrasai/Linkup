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
    public class FriendshipConfiguration:IEntityTypeConfiguration<Friendship>
    {
        public void Configure(EntityTypeBuilder<Friendship> builder)
        {
            builder.ToTable("friendships");
            builder.HasKey(x => x.Id);
            builder.Property(x=>x.Id).HasColumnName("id");
            builder.Property(x => x.FriendId).HasColumnName("friend_id");
            builder.Property(x=>x.UserId).HasColumnName("user_id");
            builder.Property(x=>x.CreatedAt).HasColumnName("created_at");
            builder.HasOne(x=>x.User).WithMany(u=>u.friendships).HasForeignKey(x=>x.UserId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
