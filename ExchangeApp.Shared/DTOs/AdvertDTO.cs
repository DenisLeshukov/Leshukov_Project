using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExchangeApp.Shared.DTOs
{
    public class AdvertDTO
    {
        public int AdvertId { get; set; }

        public int UserId { get; set; }

        public string Address { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

    }
}
