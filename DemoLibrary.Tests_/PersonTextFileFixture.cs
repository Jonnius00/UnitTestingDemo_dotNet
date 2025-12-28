using DemoLibrary;
using System;
using System.IO;

namespace DemoLibrary.Tests_
{
  // This fixture sets the DataAccess.PersonTextFilePath before tests run
  // and restores the original value when disposed.
  public class PersonTextFileFixture : IDisposable
  {
    private readonly string _originalPath;

    public PersonTextFileFixture()
    {
      _originalPath = DataAccess.PersonTextFilePath;

      // Build an absolute path pointing to the WinFormUI project's PersonText.txt
      string relative = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..\\..\\..\\WinFormUI\\PersonText.txt");
      string fullPath = Path.GetFullPath(relative);

      // If the file exists at the target location, override the path used by DataAccess
      if (File.Exists(fullPath))
      {
        DataAccess.PersonTextFilePath = fullPath;
      }
      // If the file doesn't exist, leave the original path so tests will fail visibly
    }

    public void Dispose()
    {
      // Restore original global state
      DataAccess.PersonTextFilePath = _originalPath;
    }
  }
}
