using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ordering.Core.Entities;
public enum PaymentMethodEnum
{
    Cash=1,//پرداخت نقدی
    CreditCard=2,//کارت اعتباری بانکی
    BankTransfer=3,//انتقال بانکی
    PayPal=4,//پرداخت از طریق
    OnlineGateway=5,//درگاه پرداخت اینترنتی
    Crypto=6//ارز دیجیتال
}
