using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Basket.Core.Entities;
    public class BasketCheckout
    {
    //identity
    public Guid Guid { get; set; } = Guid.NewGuid();
    public string? UserName {  get; set; }


    //Customer
    public string? FirstName {  get; set; }
    public string? LastName { get; set; }
    public string? EmailAddress { get; set; }
    public string? BuyerPhoneNumber {  get; set; }

    //Address
    public string? AddressLine {  get; set; }
    public string? State { get; set; }
    public string? City {  get; set; }


    //Payment
    public decimal TotalPrice {  get; set; }
    public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.Online;
    public string? Status {  get; set; }
    public string? PayementTrackingCode {  get; set; }//bank

    //Shopping
    public string? TrackingCode {  get; set; }
    public string? ShipingTrackingCode {  get; set; }//post

    }

public enum PaymentMethod
{
    Online=1,
    Wallet=2,
    CashOnDelivery=3
}

