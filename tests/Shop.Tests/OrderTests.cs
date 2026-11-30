using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shop.Api;
using Xunit;

public sealed class OrderTests
{
    [Theory]
    [InlineData(120, 2, 241)]
    [InlineData(120, 0, 0)]
    public void Total_CalculatesExpectedValue(
        int price, int quantity, int expected)
    {
        decimal actual = OrderCalculator.Total(price, quantity);
        Assert.Equal((decimal)expected, actual);
    }
}

