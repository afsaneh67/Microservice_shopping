using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventBus.Messages.Events;
public class BasketCheckoutEvent:BaseIntegrationEvent
{
    public Guid Guid { get; set; } 
    public string? UserName { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? EmailAddress { get; set; }
    public string? BuyerPhoneNumber { get; set; }
    public string? AddressLine { get; set; }
    public string? State { get; set; }
    public string? City { get; set; }
    public decimal TotalPrice { get; set; }
    public int PaymentMethod { get; set; } 
    public string? Status { get; set; }
    public string? PayementTrackingCode { get; set; }

    public string? TrackingCode { get; set; }
    public string? ShipingTrackingCode { get; set; }
}
