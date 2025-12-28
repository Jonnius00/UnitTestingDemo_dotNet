using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace DemoLibrary.Tests_
{
  public class CalculatorTests
  {
    [Theory]
    [InlineData(99,1,100)]
    [InlineData(999.9, 0.1, 1000)]
    [InlineData(double.MaxValue, 100, double.MaxValue)]
    [InlineData(double.MinValue, 100, double.MinValue)] 
    public void Add_SimpleValuesShouldCalculate(double x, double y, double expected)
    { // Arrange

      // Act
      double actual = Calculator.Add(x, y);
      // Assert
      Assert.Equal(expected,actual);
    }

    [Theory]
    [InlineData(99, 1, 99)]
    [InlineData(999.9, 0.1, 9999)]
    public void Divide_SimpleValuesShouldCalculate(double x, double y, double expected)
    { // Arrange

      // Act
      double actual = Calculator.Divide(x, y);
      // Assert
      Assert.Equal(expected, actual);
    }

    [Fact]
    public void Divide_DivideByZero()
    { // Arrange
      double expected = 0;
      // Act
      double actual = Calculator.Divide(19, 0);
      // Assert
      Assert.Equal(expected, actual);
    }
  }
}
