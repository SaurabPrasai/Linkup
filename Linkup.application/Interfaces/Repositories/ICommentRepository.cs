using Linkup.domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkup.application.Interfaces.Repositories
{
    public interface ICommentRepository
    {
        Task CreateAsync(Comment comment);
    }
}
