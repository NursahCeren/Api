using Api.Domain.Common;
using Api.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Api.Domain.Entities
{
  public class Category : EntityBase , 
    {
        public Category()
        {
            
        }
        public Category(int parentId, string name, int priorty)
        {
            ParentId = parentId;
            Name = name;
            this.priorty = priorty;
        }

        public required int ParentId { get; set; }
        public required string Name { get; set; }
        public required int  priorty {  get; set; }
        public ICollection<Detail> details { get; set; }

        public ICollection<Product> Products { get; set; }  
    }
}
