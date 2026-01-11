using RealEstateApp.Domain.Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealEstateApp.Domain.Entities
{
    public class Payment : BaseEntity
    {
        public int UserId { get; set;  }    

        public virtual User User { get; set;  } 

        public virtual Property?  Property { get; set; }        
        public int? PropertyId { get; set; }    

        public decimal Amount { get; set;  }    

        public string Currency { get; set; }    

        public PaymentType Type { get; set;  }

        public PaymentStatus Status { get; set;  }  



    }
}
