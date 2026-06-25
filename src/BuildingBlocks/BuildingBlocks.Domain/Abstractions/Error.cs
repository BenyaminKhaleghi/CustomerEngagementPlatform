using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuildingBlocks.Domain.Abstractions
{
    public sealed record Error(string code, string description)
    {
        public static readonly Error None = new Error(string.Empty, string.Empty);
        public static Error Failure(string code, string description) => new Error(code, description);
    }
}
