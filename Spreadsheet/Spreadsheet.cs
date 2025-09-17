// <copyright file="Spreadsheet.cs" company="UofU-CS3500">
// Copyright (c) 2024 UofU-CS3500. All rights reserved.
// </copyright>

// Written by Joe Zachary for CS 3500, September 2013
// Update by Profs Kopta and de St. Germain, Fall 2021, Fall 2024
//     - Updated return types
//     - Updated documentation
// Update by Kalina Tran, Spring 2025
namespace CS3500.Spreadsheet;

using CS3500.Formula;
using CS3500.DependencyGraph;
using System.Text.RegularExpressions;
using System.Text.Json;
using System.Text.Encodings.Web;
using System;
using System.Text.Json.Serialization;
using static System.Net.Mime.MediaTypeNames;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;


/// <summary>
///   <para>
///     Thrown to indicate that a change to a cell will cause a circular dependency.
///   </para>
/// </summary>
public class CircularException : Exception
{
}

/// <summary>
///   <para>
///     Thrown to indicate that a name parameter was invalid.
///   </para>
/// </summary>
public class InvalidNameException : Exception
{
}

/// <summary>
/// <para>
///   Thrown to indicate that a read or write attempt has failed with
///   an expected error message informing the user of what went wrong.
/// </para>
/// </summary>
public class SpreadsheetReadWriteException : Exception
{

    /// <summary>
    ///   <para>
    ///     Creates the exception with a message defining what went wrong.
    ///   </para>
    /// </summary>
    /// <param name="msg"> An informative message to the user. </param>
    public SpreadsheetReadWriteException(string msg)
    : base(msg)
    {
    }
}

/// <summary>
/// <para>
/// A Cell object that represents an individual cell in a spreadsheet. Each cell holds content that is either a string, double, or Formula.
/// </para>
/// <para>
/// An empty cell is defined as one whose content is an empty string ("").
/// </para>
/// </summary>
public class Cell
{
    /// <summary>
    /// Initializes a variable that can hold all input types and is empty at the start
    /// </summary>
    [JsonIgnore]
    private object _contents = "";

    /// <summary>
    /// Initializes a variable that will hold the calculated value of the cell
    /// </summary>
    [JsonIgnore]
    private object _value = 0;

    /// <summary>
    /// Getter and a private Setter to access it outside, but only change it inside the class
    /// </summary>
    [JsonInclude]
    public string StringForm
    {
        get; private set;
    } = "";

    /// <summary>
    /// Getter to access the content of an individual cell
    /// </summary>
    [JsonIgnore]
    public object Contents
    {
        get { return _contents; }
    }

    /// <summary>
    /// Getter and Setter to access and change the value of an individual cell
    /// </summary>
    [JsonIgnore]
    public object Value
    {
        get { return _value; }
        set { _value = value; }
    }

    /// <summary>
    /// The constructor for a cell that sets the content and StringForm to its appropriate type
    /// </summary>
    /// <param name="o">Input value of type double, string, or Formula</param>
    public Cell(string stringForm)
    {
        // If the stringForm can be parsed to a double
        if (double.TryParse(stringForm, out double doubleContent))
        {
            _contents = doubleContent;
            StringForm = stringForm;
        }
        // If the stringForm has no "=" to indicate a formula
        else if (!stringForm.StartsWith("="))
        {
            _contents = stringForm;
            StringForm = stringForm;
        }
        // If the stringForm has "=" to indicate a formula
        else if (stringForm.StartsWith("="))
        {
            _contents = new Formula(stringForm.Substring(1,stringForm.Length - 1));
            StringForm = stringForm;
        }
    }
}

/// <summary>
///   <para>
///     An Spreadsheet object represents the state of a simple spreadsheet.  A
///     spreadsheet represents an infinite number of named cells.
///   </para>
/// <para>
///     Valid Cell Names: A string is a valid cell name if and only if it is one or
///     more letters followed by one or more numbers, e.g., A5, BC27.
/// </para>
/// <para>
///    Cell names are case insensitive, so "x1" and "X1" are the same cell name.
///    Your code should normalize (uppercased) any stored name but accept either.
/// </para>
/// <para>
///     A spreadsheet represents a cell corresponding to every possible cell name.  (This
///     means that a spreadsheet contains an infinite number of cells.)  In addition to
///     a name, each cell has a contents and a value.  The distinction is important.
/// </para>
/// <para>
///     The <b>contents</b> of a cell can be (1) a string, (2) a double, or (3) a Formula.
///     If the contents of a cell is set to the empty string, the cell is considered empty.
/// </para>
/// <para>
///     By analogy, the contents of a cell in Excel is what is displayed on
///     the editing line when the cell is selected.
/// </para>
/// <para>
///     In a new spreadsheet, the contents of every cell is the empty string. Note:
///     this is by definition (it is IMPLIED, not stored).
/// </para>
/// <para>
///     The <b>value</b> of a cell can be (1) a string, (2) a double, or (3) a FormulaError.
///     (By analogy, the value of an Excel cell is what is displayed in that cell's position
///     in the grid.) We are not concerned with cell values yet, only with their contents,
///     but for context:
/// </para>
/// <list type="number">
///   <item>If a cell's contents is a string, its value is that string.</item>
///   <item>If a cell's contents is a double, its value is that double.</item>
///   <item>
///     <para>
///       If a cell's contents is a Formula, its value is either a double or a FormulaError,
///       as reported by the Evaluate method of the Formula class.  For this assignment,
///       you are not dealing with values yet.
///     </para>
///   </item>
/// </list>
/// <para>
///     Spreadsheets are never allowed to contain a combination of Formulas that establish
///     a circular dependency.  A circular dependency exists when a cell depends on itself,
///     either directly or indirectly.
///     For example, suppose that A1 contains B1*2, B1 contains C1*2, and C1 contains A1*2.
///     A1 depends on B1, which depends on C1, which depends on A1.  That's a circular
///     dependency.
/// </para>
/// </summary>
public class Spreadsheet
{
    /// <summary>
    /// This dictionary holds key-value pairs where the key is the name of the cell box (the variable) and the value is the Cell object which holds its contents. Only nonempty cells are stored in the spreadsheet.
    /// </summary>
    [JsonInclude]
    private Dictionary<string, Cell> Cells = new Dictionary<string, Cell>();
    /// <summary>
    /// The graph keeps track of ordered pairs of variables where one is the dependee and the other the dependent. This is used to keep track of direct relationships of cells, and to eventually find the indirect relations to update all.
    /// </summary>
    private DependencyGraph graph = new();
    /// <summary>
    /// A boolean that keeps track of whether any changes have been made since initialization, is used for the Changed property
    /// </summary>
    private bool _changed;

    /// <summary>
    /// Constructs a spreadsheet using the saved data in the file refered to by
    /// the given filename. 
    /// <see cref="Save(string)"/>
    /// </summary>
    /// <exception cref="SpreadsheetReadWriteException">
    ///   Thrown if the file can not be loaded into a spreadsheet for any reason
    /// </exception>
    /// <param name="filename">The path to the file containing the spreadsheet to load</param>
    public Spreadsheet(string filename)
    {
        try
        {
            string jsonString = File.ReadAllText(filename);
            ReplaceSpreadsheet(jsonString);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw new SpreadsheetReadWriteException("The given file could not be loaded into a spreadsheet");
        }
        Changed = false;
    }

    /// <summary>
    /// A basic constructor that takes in no parameters and sets the spreadsheet dictionary to an empty dictionary 
    /// </summary>
    public Spreadsheet()
    {
        Cells = new Dictionary<string, Cell>();
        Changed = false;
    }

    /// <summary>
    /// This method uses the current spreadsheet to retrieve and return a JSON string representation of the spreadsheet to be saved
    /// </summary>
    /// <returns>the string representing the serialized spreadsheet</returns>
    public string GetJSONString()
    {
        var jsonOptions = new JsonSerializerOptions
        {
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            WriteIndented = true,
        };

        // Return the serialized spreadsheet string
        string savedSheet = JsonSerializer.Serialize(this, jsonOptions);
        return savedSheet;
    }

    public void ReplaceSpreadsheet(string JSONString)
    {
        try
        {
            // Need to clear it before updating
            IList<string> toClear = GetNamesOfAllNonemptyCells().ToList<string>();
            foreach (string s in toClear)
            {
                Cells[s] = new Cell(" ");
            }
            UpdateValuesFromList(toClear);

            Spreadsheet? deserializedSpread = JsonSerializer.Deserialize<Spreadsheet>(JSONString);
            if (deserializedSpread is not null)
            {
                this.Cells = deserializedSpread.Cells;
            }

            // Given the StringForm, adds each cell to the spreadsheet using SetContentsOfCells (handles cells and dependency graphs for us)
            foreach (string s in GetNamesOfAllNonemptyCells())
            {
                Cell cell = Cells[s];
                SetContentsOfCell(s, cell.StringForm);
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw new SpreadsheetReadWriteException("The given file could not be loaded into a spreadsheet");
        }
        Changed = false;
    }

    /// <summary>
    ///   Provides a copy of the normalized names of all of the cells in the spreadsheet
    ///   that contain information (i.e., non-empty cells).
    /// </summary>
    /// <returns>
    ///   A set of the names of all the non-empty cells in the spreadsheet.
    /// </returns>
    public ISet<string> GetNamesOfAllNonemptyCells()
    {
        HashSet<string> NonEmptyCellsSet = new();

        foreach (var name in Cells)
        {
            if (!name.Key.Equals(string.Empty))
                NonEmptyCellsSet.Add(name.Key);
        }

        return NonEmptyCellsSet;
    }

    /// <summary>
    ///   Returns the contents (as opposed to the value) of the named cell.
    /// </summary>
    ///
    /// <exception cref="InvalidNameException">
    ///   Thrown if the name is invalid.
    /// </exception>
    ///
    /// <param name="name">The name of the spreadsheet cell to query. </param>
    /// <returns>
    ///   The contents as either a string, a double, or a Formula.
    ///   See the class header summary.
    /// </returns>
    public object GetCellContents(string name)
    {
        // Throws an exception if the cell name does not exist/is not valid
        if (!IsVar(name))
        {
            throw new InvalidNameException();
        }

        string normalizedName = name.ToUpper();

        // If there is a value for the given cell name, return it
        if (Cells.TryGetValue(normalizedName, out _))
        {
            return Cells[normalizedName].Contents;
        }

        return "";
    }

    /// <summary>
    /// <para>
    /// * Is a copy of a method from the Formula class *
    /// </para>
    /// Reports whether "token" is a variable. It must be one or more letters
    /// followed by one or more numbers.
    /// </summary>
    /// <param name="token"> A token that may be a variable. </param>
    /// <returns> true if the string matches the requirements, e.g., A1 or a1.+</returns>
    private static bool IsVar(string token)
    {
        // the expected regular expression for a variable (starts with letters and ends with numbers)
        string standaloneVarPattern = $"^{@"[a-zA-Z]+\d+"}$";
        // returns a boolean indicating whether the token matches the valid format for a variable
        return Regex.IsMatch(token, standaloneVarPattern);
    }

    /// <summary>
    ///  Set the contents of the named cell to the given number.
    /// </summary>
    ///
    /// <exception cref="InvalidNameException">
    ///   If the name is invalid, throw an InvalidNameException.
    /// </exception>
    ///
    /// <param name="name"> The name of the cell. </param>
    /// <param name="number"> The new contents of the cell. </param>
    /// <returns>
    ///   <para>
    ///     This method returns an ordered list consisting of the passed in name
    ///     followed by the names of all other cells whose value depends, directly
    ///     or indirectly, on the named cell.
    ///   </para>
    ///   <para>
    ///     The order must correspond to a valid dependency ordering for recomputing
    ///     all of the cells, i.e., if you re-evaluate each cells in the order of the list,
    ///     the overall spreadsheet will be correctly updated.
    ///   </para>
    ///   <para>
    ///     For example, if name is A1, B1 contains A1*2, and C1 contains B1+A1, the
    ///     list [A1, B1, C1] is returned, i.e., A1 was changed, so then A1 must be
    ///     evaluated, followed by B1, followed by C1.
    ///   </para>
    /// </returns>
    private IList<string> SetCellContents(string name, double number)
    {
        // Since setting it to a double and not a formula with variables, ensure that the given cell has no dependees
        graph.ReplaceDependees(name, []);

        // Otherwise, add it to the spreadsheet with the given double as the cell's content
        Cells[name] = new Cell(number.ToString());

        // Returns the list of cells that need to be re-evaluated/changed
        return GetCellsToRecalculate(name).ToList();
    }

    /// <summary>
    ///   The contents of the named cell becomes the given text.
    /// </summary>
    ///
    /// <exception cref="InvalidNameException">
    ///   If the name is invalid, throw an InvalidNameException.
    /// </exception>
    /// <param name="name"> The name of the cell. </param>
    /// <param name="text"> The new contents of the cell. </param>
    /// <returns>
    ///   The same list as defined in <see cref="SetCellContents(string, double)"/>.
    /// </returns>
    private IList<string> SetCellContents(string name, string text)
    {
        IList<string> toUpdate = GetCellsToRecalculate(name).ToList();

        // Since setting it to a string and not a formula with variables, ensure that the given cell has no dependees
        graph.ReplaceDependees(name, []);

        // Otherwise, add it to the spreadsheet with the given text string as the cell's content
        Cells[name] = new Cell(text);

        return toUpdate;
    }


    /// <summary>
    ///   Set the contents of the named cell to the given formula.
    /// </summary>
    /// <exception cref="InvalidNameException">
    ///   If the name is invalid, throw an InvalidNameException.
    /// </exception>
    /// <exception cref="CircularException">
    ///   <para>
    ///     If changing the contents of the named cell to be the formula would
    ///     cause a circular dependency, throw a CircularException, and no
    ///     change is made to the spreadsheet.
    ///   </para>
    /// </exception>
    /// <param name="name"> The name of the cell. </param>
    /// <param name="formula"> The new contents of the cell. </param>
    /// <returns>
    ///   The same list as defined in <see cref="SetCellContents(string, double)"/>.
    /// </returns>
    private IList<string> SetCellContents(string name, Formula formula)
    {
        if (!IsVar(name))
            throw new InvalidNameException();

        IList<string> toUpdate;

        // Retrieves the variables
        ISet<string> variables = formula.GetVariables();

        // If there are variables, then clear the dependees and add all the new relations to the dependency graph
        if (variables.Count != 0)
        {
            graph.ReplaceDependees(name, []);
            foreach (string var in variables)
                graph.AddDependency(var, name);
        }
        else
        {
            graph.ReplaceDependees(name, []);
        }

        // Throws circular exception
        toUpdate = GetCellsToRecalculate(name).ToList();

        // Add it to the spreadsheet with the given formula as the cell's content
        string formulaString = "=" + formula.ToString();
        Cells[name] = new Cell(formulaString);

        return toUpdate;
    }

    /// <summary>
    ///   Returns an enumeration, without duplicates, of the names of all cells whose
    ///   values depend directly on the value of the named cell.
    /// </summary>
    /// <param name="name"> This <b>MUST</b> be a valid name.  </param>
    /// <returns>
    ///   <para>
    ///     Returns an enumeration, without duplicates, of the names of all cells
    ///     that contain formulas containing name.
    ///   </para>
    ///   <para>For example, suppose that: </para>
    ///   <list type="bullet">
    ///      <item>A1 contains 3</item>
    ///      <item>B1 contains the formula A1 * A1</item>
    ///      <item>C1 contains the formula B1 + A1</item>
    ///      <item>D1 contains the formula B1 - C1</item>
    ///   </list>
    ///   <para> The direct dependents of A1 are B1 and C1. </para>
    /// </returns>
    private IEnumerable<string> GetDirectDependents(string name)
    {
        // Uses a method in the DependencyGraph class to return all the variables that depend on the given variable 
        return graph.GetDependents(name);
    }

    /// <summary>
    ///   <para>
    ///     This method is implemented for you, but makes use of your GetDirectDependents.
    ///   </para>
    ///   <para>
    ///     Returns an enumeration of the names of all cells whose values must
    ///     be recalculated, assuming that the contents of the cell referred
    ///     to by name has changed.  The cell names are enumerated in an order
    ///     in which the calculations should be done.
    ///   </para>
    ///   <exception cref="CircularException">
    ///     If the cell referred to by name is involved in a circular dependency,
    ///     throws a CircularException.
    ///   </exception>
    ///   <para>
    ///     For example, suppose that:
    ///   </para>
    ///   <list type="number">
    ///     <item>
    ///       A1 contains 5
    ///     </item>
    ///     <item>
    ///       B1 contains the formula A1 + 2.
    ///     </item>
    ///     <item>
    ///       C1 contains the formula A1 + B1.
    ///     </item>
    ///     <item>
    ///       D1 contains the formula A1 * 7.
    ///     </item>
    ///     <item>
    ///       E1 contains 15
    ///     </item>
    ///   </list>
    ///   <para>
    ///     If A1 has changed, then A1, B1, C1, and D1 must be recalculated,
    ///     and they must be recalculated in an order which has A1 first, and B1 before C1
    ///     (there are multiple such valid orders).
    ///     The method will produce one of those enumerations.
    ///   </para>
    ///   <para>
    ///      PLEASE NOTE THAT THIS METHOD DEPENDS ON THE METHOD GetDirectDependents.
    ///      IT WON'T WORK UNTIL GetDirectDependents IS IMPLEMENTED CORRECTLY.
    ///   </para>
    /// </summary>
    /// <param name="name"> The name of the cell.  Requires that name be a valid cell name.</param>
    /// <returns>
    ///    Returns an enumeration of the names of all cells whose values must
    ///    be recalculated.
    /// </returns>
    private IEnumerable<string> GetCellsToRecalculate(string name)
    {
        LinkedList<string> changed = new();
        HashSet<string> visited = [];
        Visit(name, name, visited, changed);
        return changed;
    }

    /// <summary>
    ///   A helper for the GetCellsToRecalculate method.
    ///   <para> 
    ///   This method uses topological sort to go through the dependencies of
    ///   each variable and add any variable that will also change if the starting
    ///   variable value changes.
    ///   </para>
    ///   <para>
    ///   Basically, given the direct dependents of a variable, the method goes through
    ///   and "visits" each to find the indirect dependents and the order that they
    ///   should be calculated.
    ///   </para>
    /// </summary>
    private void Visit(string start, string name, ISet<string> visited, LinkedList<string> changed)
    {
        // Adds the original variable that is changed
        visited.Add(name);
        // Sorts through each of the original's dependents
        foreach (string n in GetDirectDependents(name))
        {
            // Finds a cylce if the end meets the start
            if (n.Equals(start))
            {
                throw new CircularException();
            }
            // If the direct dependent hasn't been visited yet, then recursively check each of its direct dependents and add them to the list
            else if (!visited.Contains(n))
            {
                Visit(start, n, visited, changed); // Recursive statement
            }
        }
        changed.AddFirst(name);
    }

    /// <summary>
    ///   <para>
    ///     Return the value of the named cell, as defined by
    ///     <see cref="GetCellValue(string)"/>.
    ///   </para>
    /// </summary>
    /// <param name="name"> The cell in question. </param>
    /// <returns>
    ///   <see cref="GetCellValue(string)"/>
    /// </returns>
    /// <exception cref="InvalidNameException">
    ///   If the provided name is invalid, throws an InvalidNameException.
    /// </exception>
    public object this[string name]
    {
        get { return GetCellValue(name); }
    }


    /// <summary>
    /// True if this spreadsheet has been changed since it was 
    /// created or saved (whichever happened most recently),
    /// False otherwise.
    /// </summary>
    [JsonIgnore]
    public bool Changed
    {
        get { return _changed; }
        private set { _changed = value; }
    }

    /// <summary>
    /// Saves this spreadsheet to a file
    /// </summary>
    /// <param name="filename"> The name (with path) of the file to save to.</param>
    /// <exception cref="SpreadsheetReadWriteException">
    ///   If there are any problems opening, writing, or closing the file, 
    ///   the method should throw a SpreadsheetReadWriteException with an
    ///   explanatory message.
    /// </exception>
    public void Save(string filename)
    {
        // Attempt to serialize the spreadsheet to a file location
        try
        {
            string savedSheet = GetJSONString();
            File.WriteAllText(filename, savedSheet);
            Changed = false;
        }
        // Throws an exception if the file cannot be saved for any reason
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw new SpreadsheetReadWriteException("The spreadsheet file failed to be saved.");
        }
    }

    /// <summary>
    /// A lookup delegate that retrieves the value of a cell from the Cells dictionary
    /// </summary>
    /// <param name="name"> the cell name to search for</param>
    /// <returns></returns>
    /// <exception cref="ArgumentException"> throws an ArgumentException if the cell is invalid </exception>
    public double LookupCell(string name)
    {
        if (!Cells.ContainsKey(name) || Cells[name].Contents.Equals("") || Cells[name].Value is not double)
            throw new ArgumentException("The given cell has no valid value");

        return (double)Cells[name].Value;
    }

    /// <summary>
    ///   <para>
    ///     Return the value of the named cell.
    ///   </para>
    /// </summary>
    /// <param name="name"> The cell in question. </param>
    /// <returns>
    ///   Returns the value (as opposed to the contents) of the named cell.  The return
    ///   value should be either a string, a double, or a CS3500.Formula.FormulaError.
    /// </returns>
    /// <exception cref="InvalidNameException">
    ///   If the provided name is invalid, throws an InvalidNameException.
    /// </exception>
    public object GetCellValue(string name)
    {
        string normalizedName = name.ToUpper();
        // If the given variable name is not valid, throw an exception
        if (!IsVar(normalizedName))
            throw new InvalidNameException();
        else if (!Cells.ContainsKey(normalizedName))
            return "";

        return Cells[normalizedName].Value;
    }

    /// <summary>
    ///   <para>
    ///     Set the contents of the named cell to be the provided string
    ///     which will either represent (1) a string, (2) a number, or 
    ///     (3) a formula (based on the prepended '=' character).
    ///   </para>
    ///   <para>
    ///     Rules of parsing the input string:
    ///   </para>
    ///   <list type="bullet">
    ///     <item>
    ///       <para>
    ///         If 'content' parses as a double, the contents of the named
    ///         cell becomes that double.
    ///       </para>
    ///     </item>
    ///     <item>
    ///         If the string does not begin with an '=', the contents of the 
    ///         named cell becomes 'content'.
    ///     </item>
    ///     <item>
    ///       <para>
    ///         If 'content' begins with the character '=', an attempt is made
    ///         to parse the remainder of content into a Formula f using the Formula
    ///         constructor.  There are then three possibilities:
    ///       </para>
    ///       <list type="number">
    ///         <item>
    ///           If the remainder of content cannot be parsed into a Formula, a 
    ///           CS3500.Formula.FormulaFormatException is thrown.
    ///         </item>
    ///         <item>
    ///           Otherwise, if changing the contents of the named cell to be f
    ///           would cause a circular dependency, a CircularException is thrown,
    ///           and no change is made to the spreadsheet.
    ///         </item>
    ///         <item>
    ///           Otherwise, the contents of the named cell becomes f.
    ///         </item>
    ///       </list>
    ///     </item>
    ///   </list>
    /// </summary>
    /// <returns>
    ///   <para>
    ///     The method returns a list consisting of the name plus the names 
    ///     of all other cells whose value depends, directly or indirectly, 
    ///     on the named cell. The order of the list should be any order 
    ///     such that if cells are re-evaluated in that order, their dependencies 
    ///     are satisfied by the time they are evaluated.
    ///   </para>
    ///   <example>
    ///     For example, if name is A1, B1 contains A1*2, and C1 contains B1+A1, the
    ///     list {A1, B1, C1} is returned.
    ///   </example>
    /// </returns>
    /// <exception cref="InvalidNameException">
    ///     If name is invalid, throws an InvalidNameException.
    /// </exception>
    /// <exception cref="CircularException">
    ///     If a formula would result in a circular dependency, throws CircularException.
    /// </exception>
    public IList<string> SetContentsOfCell(string name, string content)
    {
        // Initialized a list to hold all cells that will need to be updated
        IList<string> toUpdate = new List<string>();
        string normalizedName = name.ToUpper();

        // If the given variable name is not valid, throw an exception
        if (!IsVar(normalizedName))
        {
            throw new InvalidNameException();
        }
        // If attempting to set the first cell to an empty string, do nothing and return an empty list
        if (content.Equals(string.Empty) && Changed == false)
        {
            Changed = false;
            return toUpdate;
        }
        // If the content is able to be parsed into a double, set the cell and return a list
        else if (double.TryParse(content, out double doubleContent))
        {
            toUpdate = SetCellContents(normalizedName, doubleContent);
        }
        // If the content is a text, set the cell and return a list
        else if (!content.StartsWith("=") || content.Equals(string.Empty))
        {
            toUpdate = SetCellContents(normalizedName, content);
        }
        // If the content starts with "=" and is a formula, set the cell using rest of formula and return a list
        else if (content.StartsWith("="))
        {
            Formula formulaContent = new Formula(content.Substring(1, content.Length - 1));
            toUpdate = SetCellContents(normalizedName, formulaContent);
        }
        Changed = true;

        // Using the given list, calls the helper method to update the cells
        if (toUpdate.Count != 0)
            UpdateValuesFromList(toUpdate);

        return toUpdate;
    }

    /// <summary>
    /// A helper method that when given a list of cell names, goes through each and updates/calculates their values in the same order
    /// </summary>
    /// <param name="toUpdate"> A list of cell names whose values need to be evaluated</param>
    private void UpdateValuesFromList(IList<string> toUpdate)
    {
        // Loops through each cell 
        foreach (string varName in toUpdate)
        {
            Cell cell = Cells[varName];
            // If the content is a string, sets the value to the text as is
            if (cell.Contents is string)
            {
                cell.Value = cell.Contents;
            }
            // If the content is a double, sets the values to the double
            else if (cell.Contents is double)
            {
                cell.Value = cell.Contents;
            }
            // If the content is a formula, evaluates the formula
            else if (cell.Contents is Formula)
            {
                Formula formula = (Formula)cell.Contents;
                Cells[varName].Value = formula.Evaluate(new Lookup(LookupCell));
            }
        }
    }
}
