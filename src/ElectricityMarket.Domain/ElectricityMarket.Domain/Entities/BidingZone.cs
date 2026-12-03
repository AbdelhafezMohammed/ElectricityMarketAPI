using System;
using System.Collections.Generic;
using System.Text;

namespace ElectricityMarket.Domain.Entities
{
    public class BidingZone
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
