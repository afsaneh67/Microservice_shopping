using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Discount.Core.Entities;

namespace Discount.Core.Interfaces;

public interface IDiscountRepository
{
    Task<Coupon> GetBDiscountByProductId(string productId);
    Task<Coupon> GetDiscountByProductName(string productName);
    Task<bool> CreateDiscount(Coupon coupon);
    Task<bool> UpdateDiscount(Coupon coupon);
    Task<bool> DeleteDiscountByProductId(string productId);
    Task<bool> DeleteDiscountByProductName(string productName);
}
