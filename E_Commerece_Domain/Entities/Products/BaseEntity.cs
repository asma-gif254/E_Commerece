using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerece_Domain.Entities.Products
{
    public abstract class BaseEntity<Tkey>
    {
        public Tkey Id { get; set; } = default;
    }
}
