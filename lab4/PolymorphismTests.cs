using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static lab4.Form1;
namespace lab4
{
    [TestClass]
    public class PolymorphismTests
    {
        [TestMethod]
        public void TestPolymorphism_GetInfo_Method()
        {
            Book[] books = new Book[]
            {
                new Book {Title = "Generic Book", Author = "John Smith"},
                new Magazine {Title = "Tech Weekly", Author = "Jane Doe", IssueNumber = 12},
                new EBook {Title = "Learn C#", Author = "Mark Jones", FileSizeMb = 5}
            };

            Assert.AreEqual("Generic Book by John Smith", books[0].GetInfo());
            Assert.AreEqual("Tech Weekly - Issue 12", books[1].GetInfo());
            Assert.AreEqual("Learn C# (Ebook, 5MB)", books[2].GetInfo());
        }
        [TestMethod]
        public void TestInvalidMagazineCreation()
        {
            Assert.Throws<ArgumentException>(() =>
            {
                var magazine = new Magazine { Title = "Invalid", Author = "Jane Doe", IssueNumber = -1 };
            });
        }
    }
}
