using Microsoft.VisualStudio.TestTools.UnitTesting;
using BabayanRandomizer.Modeli;

namespace BabayanRandomizer.Tests
{
    [TestClass]
    public class OptionListTests
    {
        [TestMethod]
        public void Add_ShouldIncreaseCountAndAddOption()
        {
            // Arrange
            var optionList = new OptionList("Test List");
            var option = new Option("Option 1");

            // Act
            optionList.Add(option);

            // Assert
            Assert.AreEqual(1, optionList.Count);
            Assert.AreEqual("Option 1", optionList.GetAt(0).Text);
        }

        [TestMethod]
        public void RemoveAt_ShouldDecreaseCountAndRemoveOption()
        {
            // Arrange
            var optionList = new OptionList("Test List");
            optionList.Add(new Option("Option 1"));
            optionList.Add(new Option("Option 2"));

            // Act
            optionList.RemoveAt(0);

            // Assert
            Assert.AreEqual(1, optionList.Count);
            Assert.AreEqual("Option 2", optionList.GetAt(0).Text);
        }

        [TestMethod]
        public void Edit_ShouldChangeOptionText()
        {
            // Arrange
            var optionList = new OptionList("Test List");
            optionList.Add(new Option("Old Option"));
            var newOption = new Option("New Option");

            // Act
            optionList.Edit(0, newOption);

            // Assert
            Assert.AreEqual("New Option", optionList.GetAt(0).Text);
        }

        [TestMethod]
        public void ClearAll_ShouldEmptyList()
        {
            // Arrange
            var optionList = new OptionList("Test List");
            optionList.Add(new Option("Option 1"));
            optionList.Add(new Option("Option 2"));

            // Act
            optionList.ClearAll();

            // Assert
            Assert.AreEqual(0, optionList.Count);
        }

        [TestMethod]
        public void GetAt_ShouldReturnCorrectOption()
        {
            // Arrange
            var optionList = new OptionList("Test List");
            var option1 = new Option("Option 1");
            var option2 = new Option("Option 2");
            optionList.Add(option1);
            optionList.Add(option2);

            // Act
            var result = optionList.GetAt(1);

            // Assert
            Assert.AreEqual("Option 2", result.Text);
        }
    }
}
