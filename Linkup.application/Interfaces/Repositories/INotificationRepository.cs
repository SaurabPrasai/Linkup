using Linkup.domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkup.application.Interfaces.Repositories
{
    public interface INotificationRepository
    {
        Task AddNotificationAsync(Notification notification);

        Task RemoveNotificationAsync(Notification notification);
        Task<Notification> GetByIdAsync(Guid senderId,Guid receiverId);
    }
}
