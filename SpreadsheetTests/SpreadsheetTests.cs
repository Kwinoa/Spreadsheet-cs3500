// <copyright file="FormulaSyntaxTests.cs" company="UofU-CS3500">
//   Copyright 2024 UofU-CS3500. All rights reserved.
// </copyright>
// <authors> Kalina Tran </authors>
// <date> 2/21/2025 </date>

namespace CS3500.SpreadsheetTests;

using CS3500.Spreadsheet;
using CS3500.Formula;

/// <summary>
///   <para>
///     The following class shows the basics of how to use the MSTest framework,
///     including:
///   </para>
/// </summary>
[TestClass]
public class SpreadsheetTests
{
    // --- Stress Test --- //

    [TestMethod]
    public void Spreadsheet_StressTest_Valid()
    {
        Spreadsheet ss = new();

        // Add cells to spreadsheet
        // Adds formula values
        ss.SetContentsOfCell("A1", "1.0");
        for(int i = 2; i <= 100; i++)
        {
            string cell = "A" + i;
            string formula = "=A" + (i - 1) + " + 1";

            ss.SetContentsOfCell(cell, formula);
        }
        // Adds double values
        for(int i = 101; i <= 200; i += 1)
        {
            string cell = "A" + i;

            ss.SetContentsOfCell(cell, i.ToString());
        }
        // Adds text values
        for(int i = 201; i <= 300; i++)
        {
            string cell = "A" + i;
            string text = "word" + i;

            ss.SetContentsOfCell(cell, text);
        }

        // Check values
        for (double i = 1; i <= 100; i++)
        {
            string cell = "A" + (int)i;

            Assert.AreEqual(i, ss.GetCellValue(cell));
        }
        for(double i = 101; i <= 200; i++)
        {
            string cell = "A" + (int)i;

            Assert.AreEqual(i, ss.GetCellValue(cell));
        }
        for(int i = 201; i <= 300; i++)
        {
            string cell = "A" + i;
            string text = "word" + i;

            Assert.AreEqual(text, ss.GetCellValue(cell));
        }
    }

    // --- Test for Cell class --- //

    /// <summary>
    /// Make sure the getter for the contents of a cell correctly returns each type of input as they are
    /// </summary>
    [TestMethod]
    public void Getter_TestAllTypes_Valid()
    {
        Cell c1 = new Cell("3.0");
        Cell c2 = new Cell("testing");
        Cell c3 = new Cell("=1 + 1");

        Assert.AreEqual(3.0, c1.Contents);
        Assert.AreEqual("testing", c2.Contents);
        Assert.AreEqual(new Formula("1 + 1"), c3.Contents);
    }

    ///// <summary>
    ///// Make sure the setter correctly changes the contents of a cell for all types of inputs
    ///// </summary>
    //[TestMethod]
    //public void Setter_TestAllTypes_Valid()
    //{
    //    Cell c1 = new Cell(1.0);
    //    Cell c2 = new Cell("start");
    //    Cell c3 = new Cell(new Formula("2 * 2"));

    //    c1.Contents = 3.0;
    //    c2.Contents = "testing";
    //    c3.Contents = new Formula("1 + 1");

    //    Assert.AreEqual(3.0, c1.Contents);
    //    Assert.AreEqual("testing", c2.Contents);
    //    Assert.AreEqual(new Formula("1 + 1"), c3.Contents);
    //}

    // --- Tests for GetNamesOfAllNonemptyCells --- //

    /// <summary>
    /// Make sure the GetNamesOfAllNonemptyCells method correctly returns an empty set for a spreadsheet with no cells filled in
    /// </summary>
    [TestMethod]
    public void GetNamesOfAllNonemptyCells_TestEmpty_Valid()
    {
        Spreadsheet s = new();

        ISet<string> expected = new HashSet<string>();
        ISet<string> actual = s.GetNamesOfAllNonemptyCells();

        Assert.IsTrue(expected.SetEquals(actual));
    }

    /// <summary>
    /// Make sure the GetNamesOfAllNonemptyCells method correctly returns an empty set for a spreadsheet with "empty" cells added
    /// </summary>
    [TestMethod]
    public void GetNamesOfAllNonemptyCells_TestAddEmpty_Valid()
    {
        Spreadsheet s = new();

        s.SetContentsOfCell("A1", "");
        s.SetContentsOfCell("B1", "");
        s.SetContentsOfCell("C1", "");

        ISet<string> expected = new HashSet<string>();
        ISet<string> actual = s.GetNamesOfAllNonemptyCells();

        Assert.IsTrue(expected.SetEquals(actual));
    }

    /// <summary>
    /// Make sure the GetNamesOfAllNonemptyCells method correctly returns a set with a single text value for a spreadsheet with one cell filled in
    /// </summary>
    [TestMethod]
    public void GetNamesOfAllNonemptyCells_TestSingle_Valid()
    {
        Spreadsheet s = new();

        s.SetContentsOfCell("A1", "one");

        HashSet<string> expected = ["A1"];
        ISet<string> actual = s.GetNamesOfAllNonemptyCells();

        Assert.IsTrue(expected.SetEquals(actual));
    }

    /// <summary>
    /// Make sure the GetNamesOfAllNonemptyCells method correctly returns a set with all cells that have a value for a small spreadsheet
    /// </summary>
    [TestMethod]
    public void GetNamesOfAllNonemptyCells_TestSmall_Valid()
    {
        Spreadsheet s = new();

        s.SetContentsOfCell("A1", "3");
        s.SetContentsOfCell("B1", "1");
        s.SetContentsOfCell("C1", "hi");

        HashSet<string> expected = ["A1", "B1", "C1"];
        ISet<string> actual = s.GetNamesOfAllNonemptyCells();

        Assert.IsTrue(expected.SetEquals(actual));
    }

    /// <summary>
    /// Make sure the GetNamesOfAllNonemptyCells method correctly returns a set with all cells that have a value for a large spreadsheet
    /// </summary>
    [TestMethod]
    public void GetNamesOfAllNonemptyCells_TestLarge_Valid()
    {
        Spreadsheet s = new();

        s.SetContentsOfCell("A1", "3");
        s.SetContentsOfCell("B1", "=A1 + 2");
        s.SetContentsOfCell("C1", "hi");
        s.SetContentsOfCell("D1", "tired");
        s.SetContentsOfCell("E1", "200");
        s.SetContentsOfCell("F1", "one");
        s.SetContentsOfCell("G1", "heehee");
        s.SetContentsOfCell("H1", "=1 / 1");
        s.SetContentsOfCell("I1", "7");

        HashSet<string> expected = ["A1", "B1", "C1", "D1", "E1", "F1", "G1", "H1", "I1"];
        ISet<string> actual = s.GetNamesOfAllNonemptyCells();

        Assert.IsTrue(expected.SetEquals(actual));
    }

    /// <summary>
    /// Make sure the GetNamesOfAllNonemptyCells method correctly returns an empty set after removing the contents from each cell
    /// </summary>
    [TestMethod]
    public void GetNamesOfAllNonemptyCells_TestDeleteAll_Valid()
    {
        Spreadsheet s = new();

        s.SetContentsOfCell("A1", "9");
        s.SetContentsOfCell("B1", "22");
        s.SetContentsOfCell("C1", "4");

        HashSet<string> expected = ["A1", "B1", "C1"];
        ISet<string> actual = s.GetNamesOfAllNonemptyCells();

        Assert.IsTrue(expected.SetEquals(actual));

        s.SetContentsOfCell("A1", "");
        s.SetContentsOfCell("B1", "");
        s.SetContentsOfCell("C1", "");

        HashSet<string> expectedAfter = new();
        ISet<string> actualAfter = s.GetNamesOfAllNonemptyCells();

        Assert.IsTrue(expectedAfter.SetEquals(actualAfter));
    }

    // --- Tests for GetCellContents --- //

    /// <summary>
    /// Make sure the GetCellContents method correctly returns an empty string for a cell that has not been given a input value
    /// </summary>
    [TestMethod]
    public void GetCellContents_TestEmpty_Valid()
    {
        Spreadsheet s = new();

        Assert.AreEqual("", s.GetCellContents("A1"));
    }

    /// <summary>
    /// Make sure the GetCellContents method correctly returns a double for a cell given a double input
    /// </summary>
    [TestMethod]
    public void GetCellContents_TestSingleDouble_Valid()
    {
        Spreadsheet s = new();

        s.SetContentsOfCell("A1", "3");

        Assert.AreEqual(3.0, s.GetCellContents("A1"));
    }

    /// <summary>
    /// Make sure the GetCellContents method correctly returns a string for a cell given a text input
    /// </summary>
    [TestMethod]
    public void GetCellContents_TestSingleText_Valid()
    {
        Spreadsheet s = new();

        s.SetContentsOfCell("A1", "words");

        Assert.AreEqual("words", s.GetCellContents("A1"));
    }

    /// <summary>
    /// Make sure the GetCellContents method correctly returns a Formula for a cell given a Formula input
    /// </summary>
    [TestMethod]
    public void GetCellContents_TestSingleFormula_Valid()
    {
        Spreadsheet s = new();

        s.SetContentsOfCell("A1", "=9 / 3");

        Assert.AreEqual(new Formula("9 / 3"), s.GetCellContents("A1"));
    }

    /// <summary>
    /// Make sure the GetCellContents method correctly returns all cells with correct corresponding values for a small spreadsheet
    /// </summary>
    [TestMethod]
    public void GetCellContents_TestSmall_Valid()
    {
        Spreadsheet s = new();

        s.SetContentsOfCell("A1", "3");
        s.SetContentsOfCell("A2", "=A1 + 1");
        s.SetContentsOfCell("A3", "hi");

        Assert.AreEqual(3.0, s.GetCellContents("A1"));
        Assert.AreEqual(new Formula("A1 + 1"), s.GetCellContents("A2"));
        Assert.AreEqual("hi", s.GetCellContents("A3"));
    }

    /// <summary>
    /// Make sure the GetCellContents method correctly returns all cells with correct corresponding values for a large spreadsheet
    /// </summary>
    [TestMethod]
    public void GetCellContents_TestLarge_Valid()
    {
        Spreadsheet s = new();

        s.SetContentsOfCell("A1", "3");
        s.SetContentsOfCell("B1", "=A1 + 1");
        s.SetContentsOfCell("C1", "hi");
        s.SetContentsOfCell("D1", "20");
        s.SetContentsOfCell("E1", "2");
        s.SetContentsOfCell("F1", "");
        s.SetContentsOfCell("G1", "sup");
        s.SetContentsOfCell("H1", "=D1 - 10");
        s.SetContentsOfCell("I1", "9");

        Assert.AreEqual(3.0, s.GetCellContents("A1"));
        Assert.AreEqual(new Formula("A1 + 1"), s.GetCellContents("B1"));
        Assert.AreEqual("hi", s.GetCellContents("C1"));
        Assert.AreEqual(20.0, s.GetCellContents("D1"));
        Assert.AreEqual(2.0, s.GetCellContents("E1"));
        Assert.AreEqual("", s.GetCellContents("F1"));
        Assert.AreEqual("sup", s.GetCellContents("G1"));
        Assert.AreEqual(new Formula("D1 - 10"), s.GetCellContents("H1"));
        Assert.AreEqual(9.0, s.GetCellContents("I1"));
    }

    /// <summary>
    /// Make sure the GetCellContents method correctly returns the correct value for a cell that had a Formula but was changed to a text input
    /// </summary>
    [TestMethod]
    public void GetCellContents_TestAfterChange_Valid()
    {
        Spreadsheet s = new();

        s.SetContentsOfCell("A1", "=1 + 5");
        Assert.AreEqual(new Formula("1 + 5"), s.GetCellContents("A1"));

        s.SetContentsOfCell("A1", "three");
        Assert.AreEqual("three", s.GetCellContents("A1"));
    }

    /// <summary>
    /// Make sure the GetCellContents method throws an exception when searching for a cell using an invalid variable name
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(InvalidNameException))]
    public void GetCellContents_TestInvalidName_Invalid()
    {
        Spreadsheet s = new();
        s.GetCellContents("A1A");
    }

    // --- Tests for Constructor --- //

    /// <summary>
    /// Make sure the constructor with no parameters initializes a dictionary that is empty at the start
    /// </summary>
    [TestMethod]
    public void EmptyConstructor_TestEmpty_Valid()
    {
        Spreadsheet ss = new();

        Assert.IsTrue(new Spreadsheet().GetNamesOfAllNonemptyCells().SetEquals(ss.GetNamesOfAllNonemptyCells()));
    }

    /// <summary>
    /// Make sure the constructor with no parameters is empty after setting cells and calling the constructor again
    /// </summary>
    [TestMethod]
    public void EmptyConstructor_TestAddThenNew_Valid()
    {
        Spreadsheet ss = new Spreadsheet();

        ss.SetContentsOfCell("A1", "hello");
        ss.SetContentsOfCell("B1", "A1 + 10");

        ss = new Spreadsheet();

        Assert.IsTrue(new HashSet<string>().SetEquals(ss.GetNamesOfAllNonemptyCells()));
        Assert.AreEqual(false, ss.Changed);
    }

    /// <summary>
    /// Make sure the constructor with a file name parameter correctly creates a spreadsheet using a file with a single cell 
    /// </summary>
    [TestMethod]
    public void FileConstructor_TestSingle_Valid()
    {
        string sheet = "{\r\n  \"Cells\": {\r\n    \"A1\": {\r\n      \"StringForm\": \"hello\"\r\n    }\r\n  }\r\n}";
        File.WriteAllText("saveSingle_Constructor.txt", sheet);

        Spreadsheet ss = new Spreadsheet("saveSingle_Constructor.txt");

        HashSet<string> expected = ["A1"];
        ISet<string> result = ss.GetNamesOfAllNonemptyCells();

        Assert.IsTrue(expected.SetEquals(result));
    }

    /// <summary>
    /// Make sure the constructor with a file name parameter correctly creates a spreadsheet using a file with three cells 
    /// </summary>
    [TestMethod]
    public void FileConstructor_TestSmall_Valid()
    {
        string sheet = "{\r\n  \"Cells\": {\r\n    \"A1\": {\r\n      \"StringForm\": \"hello\"\r\n    },\r\n    \"B1\": {\r\n      \"StringForm\": \"3\"\r\n    },\r\n    \"C1\": {\r\n      \"StringForm\": \"=1+1\"\r\n    }\r\n  }\r\n}";
        File.WriteAllText("saveSmall_Constructor.txt", sheet);

        Spreadsheet ss = new Spreadsheet("saveSmall_Constructor.txt");

        HashSet<string> expected = ["A1", "B1", "C1"];
        ISet<string> result = ss.GetNamesOfAllNonemptyCells();

        Assert.IsTrue(expected.SetEquals(result));
    }

    /// <summary>
    /// Make sure the constructor with a file name parameter correctly creates a spreadsheet using a file with no cell data
    /// </summary>
    [TestMethod]
    public void FileConstructor_TestEmpty_Valid()
    {
        string sheet = "{}";
        File.WriteAllText("saveEmpty_Constructor.txt", sheet);

        Spreadsheet ss = new Spreadsheet("saveEmpty_Constructor.txt");

        HashSet<string> expected = [];
        ISet<string> result = ss.GetNamesOfAllNonemptyCells();

        Assert.IsTrue(expected.SetEquals(result));
    }

    /// <summary>
    /// Make sure the constructor with a file name parameter throws an exception with given a file with invalid JSON format
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(SpreadsheetReadWriteException))]
    public void FileConstructor_TestSaveString_Invalid()
    {
        string sheet = "blah blah blah invalid";
        File.WriteAllText("saveInvalid.txt", sheet);

        Spreadsheet ss = new Spreadsheet("saveInvalid.txt");
    }

    // --- Tests for SpreadSheet Indexer --- //

    /// <summary>
    /// Make sure that the indexer for the spreadsheet correctly throws an exception when trying to return a cell that doesn't exist
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(InvalidNameException))]
    public void Indexer_TestEmpty_Valid()
    {
        Spreadsheet ss = new();

        _ = ss["A1"];
    }

    /// <summary>
    /// Make sure that the indexer for the spreadsheet correctly returns the value of a cell
    /// </summary>
    [TestMethod]
    public void Indexer_TestSingle_Valid()
    {
        Spreadsheet ss = new();

        ss.SetContentsOfCell("A1", "3");

        Assert.AreEqual(3.0, ss["A1"]);
    }

    /// <summary>
    /// Make sure that the indexer for the spreadsheet correctly returns the value of multiple cells
    /// </summary>
    [TestMethod]
    public void Indexer_TestSmall_Valid()
    {
        Spreadsheet ss = new();

        ss.SetContentsOfCell("A1", "3");
        ss.SetContentsOfCell("B1", "words");
        ss.SetContentsOfCell("C1", "=1 + 1");


        Assert.AreEqual(3.0, ss["A1"]);
        Assert.AreEqual("words", ss["B1"]);
        Assert.AreEqual(2.0, ss["C1"]);
    }

    // --- Tests for Changed Property --- //

    /// <summary>
    /// Make sure that the Changed property is false when a spreadsheet is instantiated
    /// </summary>
    [TestMethod]
    public void Changed_TestEmpty_Valid()
    {
        Spreadsheet ss = new();
        Assert.AreEqual(false, ss.Changed);
    }


    /// <summary>
    /// Make sure that the Changed property is false when a spreadsheet is instantiated with a file
    /// </summary>
    [TestMethod]
    public void Changed_TestFileConstructor_Valid()
    {
        string sheet = "{\r\n  \"Cells\": {\r\n    \"A1\": {\r\n      \"StringForm\": \"hello\"\r\n    }\r\n  }\r\n}";
        File.WriteAllText("saveSingle_Changed.txt", sheet);

        Spreadsheet ss = new Spreadsheet("saveSingle_Changed.txt");

        Assert.AreEqual(false, ss.Changed);
    }


    /// <summary>
    /// Make sure that the Changed property is false after a spreadsheet is saved
    /// </summary>
    [TestMethod]
    public void Changed_TestAfterSaved_Valid()
    {
        Spreadsheet ss = new();
        ss.SetContentsOfCell("A1", "3.0");
        Assert.AreEqual(true, ss.Changed);

        ss.Save("saveChanged.txt");
        Assert.AreEqual(false, ss.Changed);
    }


    /// <summary>
    /// Make sure that the Changed property is false when a cell with no value is added
    /// </summary>
    [TestMethod]
    public void Changed_TestAddEmpty_Valid()
    {
        Spreadsheet ss = new();

        ss.SetContentsOfCell("A1", "");

        Assert.AreEqual(false, ss.Changed);
    }


    /// <summary>
    /// Make sure that the Changed property is true when a single cell is added with a valid value
    /// </summary>
    [TestMethod]
    public void Changed_TestSingle_Valid()
    {
        Spreadsheet ss = new();

        ss.SetContentsOfCell("A1", "5.0");

        Assert.AreEqual(true, ss.Changed);
    }


    /// <summary>
    /// Make sure that the Changed property is true when multiple cells are added
    /// </summary>
    [TestMethod]
    public void Changed_TestSmall_Valid()
    {
        Spreadsheet ss = new();

        ss.SetContentsOfCell("A1", "5.0");
        ss.SetContentsOfCell("B1", "=1 + 1");
        ss.SetContentsOfCell("C1", "what");

        Assert.AreEqual(true, ss.Changed);
    }


    /// <summary>
    /// Make sure that the Changed property is true when a cell is added then deleted
    /// </summary>
    [TestMethod]
    public void Changed_TestChangeThenDelete_Valid()
    {
        Spreadsheet ss = new();

        ss.SetContentsOfCell("A1", "=1 + 1");
        ss.SetContentsOfCell("A1", "");

        Assert.AreEqual(true, ss.Changed);
    }

    // --- Test for Save --- //

    /// <summary>
    /// Make sure that the save method succesfully saves a empty file without throwing any errors
    /// </summary>
    [TestMethod]
    public void Save_TestEmpty_Valid()
    {
        Spreadsheet ss = new();

        ss.Save(@"C:\Users\Kalin\Downloads\saveEmpty.txt");

        Assert.AreEqual(false, ss.Changed);
    }

    /// <summary>
    /// Make sure that the save method succesfully saves a file with a single cell without throwing any errors
    /// </summary>
    [TestMethod]
    public void Save_TestSingle_Valid()
    {
        Spreadsheet ss = new();
        ss.SetContentsOfCell("A1", "hello");

        ss.Save(@"C:\Users\Kalin\Downloads\saveSingle.txt");

        Assert.AreEqual(false, ss.Changed);
    }

    /// <summary>
    /// Make sure that the save method succesfully saves a small file without throwing any errors
    /// </summary>
    [TestMethod]
    public void Save_TestSmall_Valid()
    {
        Spreadsheet ss = new();
        ss.SetContentsOfCell("A1", "hello");
        ss.SetContentsOfCell("B1", "3.0");
        ss.SetContentsOfCell("C1", "=1 + 1");

        Assert.AreEqual(true, ss.Changed);

        ss.Save(@"C:\Users\Kalin\Downloads\saveSmall.txt");

        Assert.AreEqual(false, ss.Changed);
    }

    /// <summary>
    /// Make sure that the save method throws an exception when saving a file to a nonexistent path
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(SpreadsheetReadWriteException))]
    public void Save_TestNonExistentPath_Invalid()
    {
        Spreadsheet ss = new();
        ss.Save("/some/reallyrandomandweird/path.txt");
    }

    // --- Tests for GetCellValue --- //

    /// <summary>
    /// Make sure that the GetCelLValue method throws an exception when attempting to retreive a value for a nonexistent cell
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(InvalidNameException))]
    public void GetCellValue_TestEmpty_Invalid()
    {
        Spreadsheet ss = new();

        ss.GetCellValue("A1");
    }

    /// <summary>
    /// Make sure that the GetCellValue method returns the correct value for a single cell
    /// </summary>
    [TestMethod]
    public void GetCellValue_TestSingle_Valid()
    {
        Spreadsheet ss = new();

        ss.SetContentsOfCell("A1", "10");

        Assert.AreEqual(10.0, ss.GetCellValue("A1"));
    }

    /// <summary>
    /// Make sure that the GetCellValue method correctly returns all values for a small spreadsheet
    /// </summary>
    [TestMethod]
    public void GetCellValue_TestSmall_Valid()
    {
        Spreadsheet ss = new();

        ss.SetContentsOfCell("A1", "10");
        ss.SetContentsOfCell("B1", "=A1 - 2");
        ss.SetContentsOfCell("C1", "=B1 / 4");


        Assert.AreEqual(10.0, ss.GetCellValue("A1"));
        Assert.AreEqual(8.0, ss.GetCellValue("B1"));
        Assert.AreEqual(2.0, ss.GetCellValue("C1"));
    }

    /// <summary>
    /// Make sure that the GetCellValue method correctly returns all values for a large spreadsheet
    /// </summary>
    [TestMethod]
    public void GetCellValue_TestLarge_Valid()
    {
        Spreadsheet ss = new();

        ss.SetContentsOfCell("A1", "10");
        ss.SetContentsOfCell("B1", "2");
        ss.SetContentsOfCell("C1", "hello");
        ss.SetContentsOfCell("D1", "=A1 + B1");
        ss.SetContentsOfCell("E1", "=D1 / 6");
        ss.SetContentsOfCell("F1", "=5 * 2");
        ss.SetContentsOfCell("G1", "something");
        ss.SetContentsOfCell("H1", "9");
        ss.SetContentsOfCell("I1", "=H1 / 3");


        Assert.AreEqual(10.0, ss.GetCellValue("A1"));
        Assert.AreEqual(2.0, ss.GetCellValue("B1"));
        Assert.AreEqual("hello", ss.GetCellValue("C1"));
        Assert.AreEqual(12.0, ss.GetCellValue("D1"));
        Assert.AreEqual(2.0, ss.GetCellValue("E1"));
        Assert.AreEqual(10.0, ss.GetCellValue("F1"));
        Assert.AreEqual("something", ss.GetCellValue("G1"));
        Assert.AreEqual(9.0, ss.GetCellValue("H1"));
        Assert.AreEqual(3.0, ss.GetCellValue("I1"));
    }

    /// <summary>
    /// Make sure that the GetCellValue method throws an exception when attempting to retrieve the value for a cell set to an empty string
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(InvalidNameException))]
    public void GetCellValue_TestSetEmpty_Valid()
    {
        Spreadsheet ss = new();

        ss.SetContentsOfCell("A1", "10");
        ss.SetContentsOfCell("B1", "");
        ss.SetContentsOfCell("C1", "=A1 + 1");

        ss.GetCellValue("B1");
    }

    /// <summary>
    /// Make sure that the GetCellValue method throws an exception when attempting to retrieve a value using an invalid cell name
    [TestMethod]
    [ExpectedException(typeof(InvalidNameException))]

    public void GetCellValue_TestInvalidName_Valid()
    {
        Spreadsheet ss = new();

        ss.SetContentsOfCell("A1", "10");
        ss.SetContentsOfCell("B1", "=A1 - 2");
        ss.SetContentsOfCell("C1", "=B1 / 4");

        ss.GetCellValue("B1B");
    }

    /// <summary>
    /// Make sure that the GetCellValue method throws an exception when attempting to retrieve a value for a cell that had a value then was set to an empty string
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(InvalidNameException))]
    public void GetCellValue_TestAddThenDelete_Valid()
    {
        Spreadsheet ss = new();

        ss.SetContentsOfCell("A1", "10");
        ss.SetContentsOfCell("B1", "=A1 - 2");
        ss.SetContentsOfCell("C1", "=B1 / 4");

        ss.SetContentsOfCell("C1", "");


        Assert.AreEqual(10.0, ss.GetCellValue("A1"));
        Assert.AreEqual(8.0, ss.GetCellValue("B1"));
        Assert.AreEqual("", ss.GetCellValue("C1"));
    }

    /// <summary>
    /// Make sure that the GetCellValue method correctly returns all values for cells that were set to new values
    /// </summary>
    [TestMethod]
    public void GetCellValue_TestChange_Vlid()
    {
        Spreadsheet ss = new();

        ss.SetContentsOfCell("A1", "10");
        ss.SetContentsOfCell("B1", "=A1 - 2");
        ss.SetContentsOfCell("C1", "=B1 / 4");

        Assert.AreEqual(10.0, ss.GetCellValue("A1"));
        Assert.AreEqual(8.0, ss.GetCellValue("B1"));
        Assert.AreEqual(2.0, ss.GetCellValue("C1"));

        // Change contents of cells
        ss.SetContentsOfCell("A1", "=2 * 9");
        ss.SetContentsOfCell("C1", "10");
        ss.SetContentsOfCell("B1", "nothing");

        Assert.AreEqual(18.0, ss.GetCellValue("A1"));
        Assert.AreEqual("nothing", ss.GetCellValue("B1"));
        Assert.AreEqual(10.0, ss.GetCellValue("C1"));
    }

    // --- Tests for SetContentsOfCell --- //

    /// <summary>
    /// Make sure the SetContentsOfCell method correctly sets a cell to be empty and returns an empty list
    /// </summary>
    [TestMethod]
    public void SetContentsOfCell_TestEmpty_Valid()
    {
        Spreadsheet s = new();

        List<string> expected = [];
        IList<string> result = s.SetContentsOfCell("A1", "");

        CollectionAssert.AreEqual(expected, (List<string>)result);
    }

    /// <summary>
    /// Make sure the SetContentsOfCell method correctly sets a cell to a double, updates the value of the cell, and returns a list with only one cell name
    /// </summary>
    [TestMethod]
    public void SetContentsOfCell_TestSingleDouble_Valid()
    {
        Spreadsheet s = new();

        List<string> expected = ["A1"];
        List<string> actual = (List<string>)s.SetContentsOfCell("A1", "3");

        Assert.AreEqual(3.0, s.GetCellValue("A1"));
        CollectionAssert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Make sure the SetContentsOfCell method correctly sets a cell to a string, updates the value of the cell, and returns a list with only one cell name
    /// </summary>
    [TestMethod]
    public void SetContentsOfCell_TestSingleText_Valid()
    {
        Spreadsheet s = new();

        List<string> expected = ["A1"];
        List<string> actual = (List<string>)s.SetContentsOfCell("A1", "one");

        Assert.AreEqual("one", s.GetCellValue("A1"));
        CollectionAssert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Make sure the SetContentsOfCell method correctly sets a cell to a formula, updates the value of the cell, and returns a list with only one cell name
    /// </summary>
    [TestMethod]
    public void SetContentsOfCell_TestSingleFormula_Valid()
    {
        Spreadsheet s = new();

        List<string> expected = ["A1"];
        List<string> actual = (List<string>)s.SetContentsOfCell("A1", "=1 + 1");

        Assert.AreEqual(2.0, s.GetCellValue("A1"));
        CollectionAssert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Make sure the SetContentsOfCell method throws an exception when trying to set and evaluate a cell to a formula which uses an undeclared variable
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void SetContentsOfCell_TestSingle_Invalid()
    {
        Spreadsheet s = new();

        s.SetContentsOfCell("A1", "=B1 + 2");
    }

    /// <summary>
    /// Make sure the SetContentsOfCell method throws an exception when trying to set and evaluate a cell to a formula which calls itself and should throw a CircularException
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(CircularException))]
    public void SetContentsOfCell_TestSingleCircular_Valid()
    {
        Spreadsheet s = new();

        s.SetContentsOfCell("A1", "= A1 + 1");
    }

    /// <summary>
    /// Make sure the SetContentsOfCell method correctly sets cells to doubles and updates their values
    /// </summary>
    [TestMethod]
    public void SetContentsOfCell_TestSetDouble_Valid()
    {
        Spreadsheet s = new();

        s.SetContentsOfCell("A1", "22");
        s.SetContentsOfCell("B1", "19");
        s.SetContentsOfCell("C1", "5");

        Assert.AreEqual(22.0, s.GetCellValue("A1"));
        Assert.AreEqual(19.0, s.GetCellValue("B1"));
        Assert.AreEqual(5.0, s.GetCellValue("C1"));
    }

    /// <summary>
    /// Make sure the SetContentsOfCell method correctly sets cells to strings and updates their values
    /// </summary>
    [TestMethod]
    public void SetContentsOfCell_TestSetText_Valid()
    {
        Spreadsheet s = new();

        s.SetContentsOfCell("A1", "hi");
        s.SetContentsOfCell("B1", "howdy");
        s.SetContentsOfCell("C1", "hello");

        Assert.AreEqual("hi", s.GetCellValue("A1"));
        Assert.AreEqual("howdy", s.GetCellValue("B1"));
        Assert.AreEqual("hello", s.GetCellValue("C1"));
    }


    /// <summary>
    /// Make sure the SetContentsOfCell method correctly sets cells to formulas, updates their values, and returns a list of all affected cells
    /// </summary>
    [TestMethod]
    public void SetContentsOfCell_TestSetFormula_Valid()
    {
        Spreadsheet s = new();

        s.SetContentsOfCell("A1", "=1 +  1");
        s.SetContentsOfCell("B1", "=A1 + 1");
        s.SetContentsOfCell("C1", "=B1 + 1");

        List<string> expected = ["A1", "B1", "C1"];
        List<string> actual = (List<string>)s.SetContentsOfCell("A1", "=2 *  2");

        Assert.AreEqual(4.0, s.GetCellValue("A1"));
        Assert.AreEqual(5.0, s.GetCellValue("B1"));
        Assert.AreEqual(6.0, s.GetCellValue("C1"));
        CollectionAssert.AreEqual(expected, actual);
    }


    /// <summary>
    /// Make sure the SetContentsOfCell method correctly sets and changes cells, checks that the cell value and return list are correct
    /// </summary>
    [TestMethod]
    public void SetContentsOfCell_TestChangeType_Valid()
    {
        Spreadsheet s = new();

        s.SetContentsOfCell("A1", "=1 + 1");
        s.SetContentsOfCell("B1", "10");
        s.SetContentsOfCell("C1", "hello");

        Assert.AreEqual(2.0, s.GetCellValue("A1"));
        CollectionAssert.AreEqual(new List<string>(["A1"]), (List<string>)s.SetContentsOfCell("A1", "3"));
        Assert.AreEqual(3.0, s.GetCellValue("A1"));

        Assert.AreEqual(10.0, s.GetCellValue("B1"));
        CollectionAssert.AreEqual(new List<string>(["B1"]), (List<string>)s.SetContentsOfCell("B1", "hoody"));
        Assert.AreEqual("hoody", s.GetCellContents("B1"));

        Assert.AreEqual("hello", s.GetCellValue("C1"));
        CollectionAssert.AreEqual(new List<string>(["C1"]), (List<string>)s.SetContentsOfCell("C1", "=20 / 5"));
        Assert.AreEqual(4.0, s.GetCellValue("C1"));
    }

    /// <summary>
    /// Make sure the SetContentsOfCell method correctly updates the dependency graph when the cell formula is changed for different variables/no variables, and checks that the values are correct after the change
    /// </summary>
    [TestMethod]
    public void SetContentsOfCell_TestChangeDependency_Valid()
    {
        Spreadsheet s = new();

        s.SetContentsOfCell("A1", "22");
        s.SetContentsOfCell("B1", "=A1 + 1");
        s.SetContentsOfCell("C1", "=B1 * 2");
        s.SetContentsOfCell("D1", "=C1 * 3");
        s.SetContentsOfCell("E1", "=D1 / 4");

        List<string> expected1 = ["A1", "B1", "C1", "D1", "E1"];
        List<string> actual1 = (List<string>)s.SetContentsOfCell("A1", "17");

        CollectionAssert.AreEqual(expected1, actual1);

        s.SetContentsOfCell("A1", "28");
        s.SetContentsOfCell("B1", "=4 * 3");
        s.SetContentsOfCell("C1", "=5 - 2");
        s.SetContentsOfCell("D1", "=A1 + 1");
        s.SetContentsOfCell("E1", "=B1 * 9");

        List<string> expected2 = ["A1", "D1"];
        List<string> actual2 = (List<string>)s.SetContentsOfCell("A1", "17");
        List<string> expected3 = ["B1", "E1"];
        List<string> actual3 = (List<string>)s.SetContentsOfCell("B1", "28");

        CollectionAssert.AreEqual(expected2, actual2);
        CollectionAssert.AreEqual(expected3, actual3);
    }

    /// <summary>
    /// Make sure the SetContentsOfCell method correctly throws an exception when calling the method for an invalid name and a double
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(InvalidNameException))]
    public void SetContentsOfCell_TestInvalidNameDouble_Invalid()
    {
        Spreadsheet s = new();
        s.SetContentsOfCell("A1A", "3");
    }

    /// <summary>
    /// Make sure the SetContentsOfCell method correctly throws an exception when calling the method for an invalid name and a string
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(InvalidNameException))]
    public void SetContentsOfCell_TestInvalidNameText_Invalid()
    {
        Spreadsheet s = new();
        s.SetContentsOfCell("A1A", "nope");
    }

    /// <summary>
    /// Make sure the SetContentsOfCell method correctly throws an exception when calling the method for an invalid name and a Formula
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(InvalidNameException))]
    public void SetContentsOfCell_TestInvalidNameFormula_Invalid()
    {
        Spreadsheet s = new();
        s.SetContentsOfCell("A1A", "=1 + 1");
    }

}

