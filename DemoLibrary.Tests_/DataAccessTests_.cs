using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DemoLibrary.Models;
using Xunit;
using System.IO;

namespace DemoLibrary.Tests_
{
  public class DataAccessTests_ : IClassFixture<PersonTextFileFixture>
  {
    public DataAccessTests_(PersonTextFileFixture fixture)
    {
      // fixture setup runs before tests; nothing else needed here
    }

    [Fact]
    public void AddPersonToPeopleList_ShouldWork()
    { // Arrange
      PersonModel person = new PersonModel() { FirstName = "John", LastName = "Doe" };
      List<PersonModel> people = new List<PersonModel>();

      // Act
      DataAccess.AddPersonToPeopleList(people, person);

      // Assert
      Assert.True(people.Count == 1);
      Assert.Contains<PersonModel>(person, people);
    }

    [Theory]
    [InlineData("FirstName", "", "LastName")]
    [InlineData("", "LastName", "FirstName")]
    public void AddPersonToPeopleList_ShouldFail(string firstName, string lastName, string param)
    { // Arrange
      PersonModel person = new PersonModel() { FirstName = firstName, LastName = lastName };
      List<PersonModel> people = new List<PersonModel>();

      // Act

      // Assert
      Assert.Throws<ArgumentException>(param, () => DataAccess.AddPersonToPeopleList(people, person));
    }

    [Theory]
    [InlineData(4)]
    public void GetAllPeople_ShouldReturnCount(int expectedCount)
    { // Arrange
      // Act
      List<PersonModel> people = DataAccess.GetAllPeople();
      // Assert
      Assert.Equal(expectedCount, people.Count);
    }

    [Fact]
    public void ConvertModelsToCSV_ShouldWork()
    { // Arrange
      List<PersonModel> test_people = new List<PersonModel>()
      { new PersonModel() { FirstName = "John", LastName = "Doe"},
        new PersonModel() { FirstName = "Adam", LastName = "Smith"},
      };

      // Act 
      List<string> csv_output = DataAccess.ConvertModelsToCSV(test_people);

      // Assert 
      // redundant since exact sequence equality  is already asserted right after
      // Assert.Equal(test_people.Count, csv_output.Count); 

      Assert.Equal(new[] { "John,Doe", "Adam,Smith" }, csv_output);

    }

    [Fact]
    public void ConvertModelsToCSV_EmptyListInEmptyListOut()
    { // Arrange
      List<PersonModel> emptyList = new List<PersonModel>();
      // Act 
      List<string> empty_output = DataAccess.ConvertModelsToCSV(emptyList);
      // Assert
      Assert.Empty(empty_output);
    }

    [Theory]
    [InlineData("", "")]
    [InlineData("John", "")]
    [InlineData("", "Doe")]
    public void ConvertModelsToCSV_EmptyPersonInEmptyPersonOut(string firstname, string lastname)
    { // Arrange
      List<PersonModel> wrongPersons = new List<PersonModel>();
      wrongPersons.Add(new PersonModel() { FirstName = firstname, LastName = lastname });
      // Act 
      List<string> csv_output = DataAccess.ConvertModelsToCSV(wrongPersons);
      // Assert
      Assert.Single(csv_output);
      Assert.Equal($"{firstname},{lastname}", csv_output[0]);
      // Assert.Equal(",", csv_output[0]);
    }

    [Fact]
    public void ConvertModelsToCSV_NullListShouldThrowException()
    { // Arrange
      // List<PersonModel> wrongPersons = null; // already covered by passing null directly
      // Act
      // Assert
      var ex = Assert.Throws<ArgumentNullException>(() => DataAccess.ConvertModelsToCSV(null));
      Assert.Equal("people", ex.ParamName);
      // Assert.Throws<ArgumentNullException>(() => DataAccess.ConvertModelsToCSV(wrongPersons));
      // Assert.Throws<ArgumentNullException>(() => DataAccess.ConvertModelsToCSV(null))
    }

    [Fact]
    public void AddPessonToPeopleList_NullListShouldThrowException()
    { // Arrange
      List<PersonModel> wrongPersons = new List<PersonModel>();
      wrongPersons.Add(new PersonModel() { FirstName = "John", LastName = "Doe" });
      wrongPersons.Add(null);
      // Act
      // Assert
      var ex = Assert.Throws<ArgumentException>(() => DataAccess.ConvertModelsToCSV(wrongPersons));
      Assert.Equal("people", ex.ParamName);
    }
  }
}