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
    public class ChatConfiguration : IEntityTypeConfiguration<Chat>
    {
        public void Configure(EntityTypeBuilder<Chat> builder)
        {
            builder.ToTable("chats");
            builder.HasKey(x => x.Id);
            builder.Property(c => c.Id).HasColumnName("chat_id").IsRequired();
            builder.Property(c => c.SenderId).HasColumnName("sender_id").IsRequired();
            builder.Property(c => c.ReceiverId).HasColumnName("receiver_id").IsRequired();
            builder.Property(c=>c.Message).HasColumnName("message").IsRequired();
            builder.Property(c => c.Created_At).HasColumnName("created_at").IsRequired();

        }
    }
}
