using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;


namespace EF_task_2.models
    public class Customer
{
    public Customer()
    {
        Sales = new HashSet<Sale>();
    }

    public int CustomerId { get; set; }

    [MaxLength(100)]
    [Unicode(true)]
    public string Name { get; set; }

    [MaxLength(80)]
    [Unicode(false)]
    public string Email { get; set; }

    public string CreditCardNumber { get; set; }

    public ICollection<Sale> Sales { get; set; }
}
}
