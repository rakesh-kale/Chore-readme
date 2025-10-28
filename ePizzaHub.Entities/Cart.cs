using ePizzaHub.Entities;
using ePizzaHub.Entities.ePizzaHub.Entities;
using System;
using System.Collections.Generic;

//ePizzaHub.Entities / Cart.cs
using System;
using System.Collections.Generic;

namespace ePizzaHub.Entities
{
    public class Cart
    {
        public Cart()
        {
        }

        // Repository methods expect cart Id as Guid
        public Guid Id { get; set; }

        // Repository.UpdateCart assigns an int userId
        public int UserId { get; set; }

        // Repository queries c.IsActive
        public bool IsActive { get; set; } = true;

        // Repository's GetCartDetails reads CreatedDate
        public DateTime CreatedDate { get; set; }

        // Collection of items (type must match your CartItem definition)
        public List<CartItem> Items { get; set; } = new List<CartItem>();
    }
}