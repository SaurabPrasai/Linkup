using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkup.application.Dtos
{
    public class PostDto
    {
        Guid UserId { get; set; }
        public string Content { get; set; }
    }
}
