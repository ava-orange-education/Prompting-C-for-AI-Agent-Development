using System.ComponentModel;
using CustomerSupportAgent.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.SemanticKernel;

namespace CustomerSupportAgent.Plugins;

// Reads order data through Entity Framework Core. The plugin is read-only, so it
// is safe for the model to call whenever a question about an order appears.
public class OrderPlugin(SupportDbContext db)
{
    [KernelFunction, Description("Gets the current status of an order by its numeric id.")]
    public async Task<string> GetOrderStatusAsync(
        [Description("The numeric order id, for example 1002.")] int orderId)
    {
        // Look up by primary key; FindAsync is the idiomatic by-id fetch and
        // also checks the change-tracker before hitting the store.
        var order = await db.Orders.FindAsync(orderId);
        return order is null
            ? $"No order was found with id {orderId}."
            : $"Order {orderId} for {order.Customer} is currently '{order.Status}'.";
    }
}
