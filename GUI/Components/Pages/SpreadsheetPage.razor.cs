// <copyright file="SpreadsheetPage.razor.cs" company="UofU-CS3500">
// Copyright (c) 2024 UofU-CS3500. All rights reserved.
// </copyright>

namespace GUI.Client.Pages;

using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using System.Diagnostics;
using CS3500.Spreadsheet;
using CS3500.DependencyGraph;
using CS3500.Formula;
using System.Text.Encodings.Web;
using System.Text.Json;

/// <summary>
/// TODO: Fill in
/// </summary>
public partial class SpreadsheetPage
{
    /// <summary>
    /// Based on your computer, you could shrink/grow this value based on performance.
    /// </summary>
    private const int ROWS = 50;

    /// <summary>
    /// Number of columns, which will be labeled A-Z.
    /// </summary>
    private const int COLS = 26;

    /// <summary>
    /// Provides an easy way to convert from an index to a letter (0 -> A)
    /// </summary>
    private char[] Alphabet { get; } = "ABCDEFGHIJKLMNOPQRSTUVWXYZ".ToCharArray();

    Spreadsheet spreadsheet = new();

    string ErrorMessage = "";
    bool ShowError = false;

    /// <summary>
    ///   Gets or sets the name of the file to be saved
    /// </summary>
    private string FileSaveName { get; set; } = "Spreadsheet.sprd";


    /// <summary>
    ///   <para> Gets or sets the data for all of the cells in the spreadsheet GUI. </para>
    ///   <remarks>Backing Store for HTML</remarks>
    /// </summary>
    private string[,] CellsBackingStore { get; set; } = new string[ROWS, COLS];

    /// <summary>
    /// 
    /// </summary>
    private string CellEntryBox = "";
    private string ValueEntryBox = "";

    /// <summary>
    /// Holds the variables to get and display the given content of the cell
    /// </summary>
    private ElementReference ContentsEntryBox;
    private string ContentsEntryBoxString = "";

    /// <summary>
    /// Saves the row and col of the clicked cell
    /// </summary>
    private int CurrentRow = 0;
    private int CurrentCol = 0;

    /// <summary>
    /// Holds the string representation of the content input box, to be changed once a cel is clicked
    /// </summary>
    private string InputColor = "white";

    /// <summary>
    /// Saves the title of the spreadsheet given bu the user
    /// </summary>
    private bool ShowNameInput = true;
    private string Name = "";

    /// <summary>
    /// This method retrieves a text input given by the user and sets it to the spreadsheet title, in addition to the name of the file once it is saved. Hides the input box once a value is entered.
    /// </summary>
    /// <param name="e"></param>
    private void ChangeName(ChangeEventArgs e)
    {
        string data = e.Value?.ToString() ?? "";
        Name = data;
        string nameToFileName = data.Replace(" ", "_");
        FileSaveName = nameToFileName + ".sprd";
        ShowNameInput = false;
    }

    /// <summary>
    /// Handler for when a cell is clicked
    /// </summary>
    /// <param name="row">The row component of the cell's coordinates</param>
    /// <param name="col">The column component of the cell's coordinates</param>
    private void CellClicked(int row, int col)
    {
        // Retrieves the row and col as indices
        CurrentRow = row;
        CurrentCol = col;
        string CurrentCell = Alphabet[col] + (CurrentRow + 1).ToString();

        ContentsEntryBox.FocusAsync();

        // Sets the cell name, value, and contents
        CellEntryBox = $"{CurrentCell}";
        ValueEntryBox = spreadsheet.GetCellValue(CurrentCell).ToString() ?? "";
        object content = spreadsheet.GetCellContents(CurrentCell);
        if (content is Formula)
            ContentsEntryBoxString = "=" + content.ToString() ?? "";
        else
            ContentsEntryBoxString = content.ToString() ?? "";

        // Changes the content input box color
        InputColor = "lightgray";
    }

    /// <summary>
    /// This method takes in an input for a cell from the user, and updates all the cells that may be connected, displaying the cell name and value.
    /// </summary>
    /// <param name="e">The value that was input</param>
    private void OnContentsChanged(ChangeEventArgs e)
    {
        string data = e.Value?.ToString() ?? "";
        object value = new();

        try
        {
            // Sets the clicked cell's value and retrieves the list of cells that have been updated in the spreadsheet
            IList<string> changed = spreadsheet.SetContentsOfCell(CellEntryBox, data);

            // For each cell that changed, updates its values in the cell backing array
            foreach (string cellName in changed)
            {
                object cellValue = spreadsheet.GetCellValue(cellName);
                if (cellName == CellEntryBox)
                    value = cellValue ?? "";
                int Row = cellName[1] - '1';
                int Column = cellName[0] - 'A';
                if (cellValue.Equals(string.Empty))
                    CellsBackingStore[Row, Column] = string.Empty;
                CellsBackingStore[Row, Column] = cellValue?.ToString() ?? "";
            }

            ValueEntryBox = value.ToString() ?? "";
            ContentsEntryBoxString = "";
        }
        catch (FormulaFormatException)
        {
            ErrorMessage = "An invalid formula was input.";
            ShowError = true;
        }
    }

    /// <summary>
    /// Saves the current spreadsheet, by providing a download of a file
    /// containing the json representation of the spreadsheet.
    /// </summary>
    private async void SaveFile()
    {
        string savedSheet = spreadsheet.GetJSONString();
        await JSRuntime.InvokeVoidAsync("downloadFile", FileSaveName,
            savedSheet);
    }

    /// <summary>
    /// This method will run when the file chooser is used, for loading a file.
    /// Uploads a file containing a json representation of a spreadsheet, and 
    /// replaces the current sheet with the loaded one.
    /// </summary>
    /// <param name="args">The event arguments, which contains the selected file name</param>
    private async void HandleFileChooser(EventArgs args)
    {
        try
        {
            string fileContent = string.Empty;

            InputFileChangeEventArgs eventArgs = args as InputFileChangeEventArgs ?? throw new Exception("unable to get file name");
            if (eventArgs.FileCount == 1)
            {
                var file = eventArgs.File;
                if (file is null)
                {
                    return;
                }

                using var stream = file.OpenReadStream();
                using var reader = new StreamReader(stream);

                // fileContent will contain the contents of the loaded file
                fileContent = await reader.ReadToEndAsync();

                spreadsheet.ReplaceSpreadsheet(fileContent);

                // Updates the cell backing array according to what cells are in the spreadsheet
                ISet<string> LoadedCells = spreadsheet.GetNamesOfAllNonemptyCells();
                foreach (string cellName in LoadedCells)
                {
                    // Calculates cell name's array index
                    int Row = cellName[1] - '1';
                    int Column = cellName[0] - 'A';
                    CellsBackingStore[Row, Column] = spreadsheet.GetCellValue(cellName).ToString() ?? "";
                }

                StateHasChanged();
            }
        }
        catch (Exception e)
        {
            Debug.WriteLine("an error occurred while loading the file..." + e);
        }
    }

    /// <summary>
    /// Removes the invalid error box when ok button is clicked
    /// </summary>
    private void DismissError()
    {
        ShowError = false;
    }

}
