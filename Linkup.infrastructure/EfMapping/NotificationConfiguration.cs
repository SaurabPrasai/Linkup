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
    public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
    {
        public void Configure(EntityTypeBuilder<Notification> builder)
        {
           builder.ToTable("notifications");
            builder.HasKey(n => n.Id);
            builder.Property(n => n.Id).HasColumnName("id");
            builder.Property(n => n.Status).HasConversion<string>().HasColumnName("status");
            builder.Property(n=>n.ReceiverId).HasColumnName("receiver_id");
            builder.Property(n => n.SenderId).HasColumnName("sender_id");
            builder.Property(n=>n.CreatedAt).HasColumnName("created_at");
            builder.HasOne(n=>n.Sender).WithMany(u=>u.SentNotifications).HasForeignKey(n=>n.SenderId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(n => n.Receiver).WithMany(u=>u.ReceivedNotifications).HasForeignKey(n => n.ReceiverId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
