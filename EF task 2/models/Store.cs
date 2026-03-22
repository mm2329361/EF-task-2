using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;




namespace EF_task_2.models
    public class Store
    {
    public Store()
    {
        Sales = new HashSet<Sale>();
    }

    public int StoreId { get; set; }

    [MaxLength(80)]
    [Unicode(true)]
    public string Name { get; set; }

    public ICollection<Sale> Sales { get; set; }
    }
