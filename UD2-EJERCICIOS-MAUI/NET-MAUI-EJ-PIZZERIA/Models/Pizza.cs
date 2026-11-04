using System.Collections.Generic;

namespace NET_MAUI_EJ_PIZZERIA.Models
{
    public sealed class Pizza
    {
        private Pizza()
        {
        }

        public static Pizza Instance { get; } = new Pizza();

        public string Type { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public List<string> Ingredients { get; set; } = new();
        public DateTime DeliveryTime { get; set; }
    }
}