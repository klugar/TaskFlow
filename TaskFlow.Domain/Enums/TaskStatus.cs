using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskFlow.Domain.Enums;

// Enums let us use readable names instead of magic numbers
// In the database: Todo=0, InProgress=1, Done=2
public enum WorkStatus
{
    Todo,
    InProgress,
    InReview,
    Done
}
