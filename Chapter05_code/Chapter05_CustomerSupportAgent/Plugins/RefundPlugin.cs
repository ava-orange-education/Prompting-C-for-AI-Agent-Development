using System.ComponentModel;
using CustomerSupportAgent.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.SemanticKernel;

namespace CustomerSupportAgent.Plugins;

// Issues refunds, but only for orders that exist and are delivered. The check
// lives here, not in the prompt, so it runs on every call regardless of phrasing.
public class RefundPlugin(SupportDbContext db)
{
    [KernelFunction, Description("Issues a refund for a delivered order, identified by its numeric id.")]
    public async Task<string> IssueRefundAsync(
        [Description("The numeric order id to refund.")] int orderId)
    {
        // Look up by primary key; FindAsync is the idiomatic by-id fetch.
        var order = await db.Orders.FindAsync(orderId);
        if (order is null)
        {
            return $"Cannot refund: order {orderId} does not exist.";
        }

        // The safety gate: refunds are only allowed on delivered orders. Because
        // this runs in code, the model cannot talk its way past it.
        if (order.Status != "Delivered")
        {
            return $"Cannot refund order {orderId} because its status is '{order.Status}', not 'Delivered'.";
        }

        order.Status = "Refunded";
        await db.SaveChangesAsync();
        return $"Order {orderId} has been refunded.";
    }
}
