using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobTracker.Domain.Enums
{
    public enum ApplicationStatus
    {
        Seen = 1,
        Applied = 2,
        Interview = 3,
        Offer = 4,
        Rejected = 5
    }
}
