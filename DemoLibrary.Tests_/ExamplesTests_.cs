using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace DemoLibrary.Tests_
{
  public class ExamplesTests_
  {
    [Fact]
    public void ExampleLoadTextFile_ValidNameShouldWork()
    { // Arrange
      // Act 
      string actual = Examples.ExampleLoadTextFile( "This is a valid file name" );
      // Assert
      Assert.True( actual.Length > 0 );
    }

    [Fact]
    public void ExampleLoadtextFile_InvalidNameShouldFail()
    {
      Assert.Throws<ArgumentException>("file", () => Examples.ExampleLoadTextFile("") );
    }
  }
}
