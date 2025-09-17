// <copyright file="Formula_PS2.cs" company="UofU-CS3500">
// Copyright (c) 2024 UofU-CS3500. All rights reserved.
// </copyright>
// <summary>
// <para>
// This code is provides to start your assignment. It was written
// by Profs Joe, Danny, and Jim. You should keep this attribution
// at the top of your code where you have your header comment, along
// with the other required information.
// </para>
// <para>
// You should remove/add/adjust comments in your file as appropriate
// to represent your work and any changes you make.
// </para>
// </summary>
// <authors> Kalina Tran </authors>
// <date> 1/22/2025 </date>
namespace CS3500.Formula;

using System;
using System.IO.Compression;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

/// <summary>
/// <para>
/// This class represents formulas written in standard infix notation using standard precedence
/// rules. The allowed symbols are non-negative numbers written using double-precision
/// floating-point syntax; variables that consist of one ore more letters followed by
/// one or more numbers; parentheses; and the four operator symbols +, -, *,and /.
/// </para>
/// <para>
/// Spaces are significant only insofar that they delimit tokens. For example, "xy" is
/// a single variable, "x y" consists of two variables "x" and y; "x23" is a single variable;
/// and "x 23" consists of a variable "x" and a number "23". Otherwise, spaces are to be removed.
/// </para>
/// <para>
/// For Assignment Two, you are to implement the following functionality:
/// </para>
/// <list type="bullet">
/// <item>
/// Formula Constructor which checks the syntax of a formula.
/// </item>
/// <item>
/// Get Variables
/// </item>
/// <item>
/// ToString
/// </item>
/// </list>
/// </summary>
public class Formula
{
    /// <summary>
    /// All variables are letters followed by numbers. This pattern
    /// represents valid variable name strings.
    /// </summary>
    private const string VariableRegExPattern = @"[a-zA-Z]+\d+";
    /// <summary>
    /// This list represents holds each individual token of the given expression
    /// </summary>
    private List<string> TokenList = GetTokens("");
    /// <summary>
    /// This string holds all valid tokens, normalized and without whitespace.
    /// </summary>
    private string TokenString = "";

    // -- PRIVATE HELPER METHODS --

    /// <summary>
    /// Reports whether "token" is an operator: "+", "-", "*", or "/".
    /// </summary>
    /// <param name="token"> A token that may be an operator. </param>
    /// <returns> true if the string matches the requirements. </returns>
    private static bool IsOperator(string token)
    {
        return Regex.IsMatch(token, @"^[\+\-*/]$");
    }

    /// <summary>
    /// Reports whether "token" is a number: "1", "1.00", "1e4", "0001", etc.
    /// </summary>
    /// <param name="token"> A token that may be a number. </param>
    /// <returns> true if the string matches the requirements. </returns>
    private static bool IsNum(string token)
    {
        return double.TryParse(token, out _);
    }
    /// <summary>
    /// Reports whether "token" is anything other than one of the valid numbers, variables, operators, or parentheses.
    /// </summary>
    /// <param name="token"> A token that may be an invalid character. </param>
    /// <returns> true if the string does not match any of the valid tokens. </returns>
    private static bool IsInvalid(string token)
    {
        return (!IsVar(token) && !IsOperator(token) && token != "(" && token != ")" && !IsNum(token));
    }

    /// <summary>
    /// Reports whether the next token is a operator or closing parenthese that follows a current operator or opening parenthese. If so,
    /// it violates the Parenthesis/Operator Following Rule and returns false.
    /// </summary>
    /// <param name="token"> A token that may be a operator or opening parenthese. </param>
    /// <param name="nextToken"> A token that may be another operator or closing parenthese. </param>
    /// <returns> true if the tokens don't violate the rule. </returns>
    private static bool FollowsParenthesisOperatorRule(string token, string nextToken)
    {
        return !((IsOperator(token) || token == "(") && (IsOperator(nextToken) || nextToken == ")"));
    }
    /// <summary>
    /// Reports whether the next token is a number, variable or opening parenthese that follows a current number, variable, or closing parenthese. If so,
    /// it violates the Extra Following Rule and returns false.
    /// </summary>
    /// <param name="token"> A token that may be a number, variable, or closing parenthese. </param>
    /// <param name="nextToken"> A token that may be another number, variable, or closing parenthese. </param>
    /// <returns> true if the tokens don't violate the rule. </returns>
    private static bool FollowsExtraFollowingRule(string token, string nextToken)
    {
        return !((IsVar(token) || IsNum(token) || token == ")") && (!IsOperator(nextToken) && nextToken != ")"));
    }

    // -- END PRIVATE HELPER METHODS --

    /// <summary>
    /// Initializes a new instance of the <see cref="Formula"/> class.
    /// <para>
    /// Creates a Formula from a string that consists of an infix expression written as
    /// described in the class comment. If the expression is syntactically incorrect,
    /// throws a FormulaFormatException with an explanatory Message. See the assignment
    /// specifications for the syntax rules you are to implement.
    /// </para>
    /// <para>
    /// Non Exhaustive Example Errors:
    /// </para>
    /// <list type="bullet">
    /// <item>
    /// Invalid variable name, e.g., x, x1x (Note: x1 is valid, but would be normalized to X1)
    /// </item>
    /// <item>
    /// Empty formula, e.g., string.Empty
    /// </item>
    /// <item>
    /// Mismatched Parentheses, e.g., "(("
    /// </item>
    /// <item>
    /// Invalid Following Rule, e.g., "2x+5"
    /// </item>
    /// </list>
    /// </summary>
    /// <param name="formula"> The string representation of the formula to be created.</param>
    public Formula(string formula)
    {
        // variable tracking number of open parentheses in expression
        int openParenCount = 0;
        // variable tracking number of closed parentheses in expression
        int closingParenCount = 0;
        // Gets the list of tokens given the string and sets it to the TokenList to be used in other methods
        TokenList = GetTokens(formula);

        // First checks for syntax rules that don't need to be repeated for each token
        // One Token Rule
        if (TokenList.Count == 0)
            throw new FormulaFormatException("Formula is invalid because it has no tokens.");
        // First Token Rule
        else if (IsOperator(TokenList[0]) || TokenList[0] == ")")
            throw new FormulaFormatException("Formula is invalid because the first token is an operator or closing parenthese.");
        // Last Token Rule
        else if (IsOperator(TokenList[TokenList.Count - 1]) || TokenList[TokenList.Count - 1] == "(")
            throw new FormulaFormatException("Formula is invalid because the last token is an operator or opening parenthese.");

        // Loops through all tokens and checks for syntax rules
        for (int i = 0; i < TokenList.Count; i++)
        {
            // Retrieves and stores the current token
            string current = TokenList[i];

            // Increments the count if there are opening/closing parentheses
            if (current == "(") { openParenCount++; }
            else if (current == ")") { closingParenCount++; };

            // Closing Parentheses Rule
            if (closingParenCount > openParenCount)
                throw new FormulaFormatException("Formula is invalid because there are more closing parentheses than open parentheses.");
            // Balanced Parentheses Rule
            else if (i == (TokenList.Count - 1) && openParenCount != closingParenCount)
                throw new FormulaFormatException("Formula is invalid because the number of opening and closing parentheses aren't equal");
            // Valid Token Rule
            else if (IsInvalid(current))
                throw new FormulaFormatException("Formula is invalid because the token is not a valid operator, parenthese, variable, or number.");
            // Parenthesis/Operator Following Rule
            else if (i < TokenList.Count - 1 && !FollowsParenthesisOperatorRule(current, TokenList[i + 1]))
                throw new FormulaFormatException("Formula is invalid because there is an operator/closing parenthese that follows an operator/opening parenthese.");
            // Extra Following Rule
            else if (i < TokenList.Count - 1 && !FollowsExtraFollowingRule(current, TokenList[i + 1]))
                throw new FormulaFormatException("Formula is invalid because there is a number/variable/opening parenthese that follows a number/variable/closing parenthese.");
            else
            {
                if (IsNum(current)) // Normalizes the numbers before concatenating to string
                    TokenString += double.Parse(current);
                else if (IsVar(current)) // Normalizes/Capitalizes variables before concatenating to string
                    TokenString += current.ToUpper();
                else  // Adds the rest as is
                    TokenString += current;
            }
        }
    }

    /// <summary>
    /// <para>
    /// Returns a set of all the variables in the formula.
    /// </para>
    /// <remarks>
    /// Important: no variable may appear more than once in the returned set, even
    /// if it is used more than once in the Formula.
    /// Variables should be returned in canonical form, having all letters converted
    /// to uppercase.
    /// </remarks>
    /// <list type="bullet">
    /// <item>new("x1+y1*z1").GetVariables() should return a set containing "X1", "Y1", and "Z1".</item>
    /// <item>new("x1+X1" ).GetVariables() should return a set containing "X1".</item>
    /// </list>
    /// </summary>
    /// <returns> the set of variables (string names) representing the variables referenced by the formula. </returns>
    public ISet<string> GetVariables()
    {
        // Initializes a new set
        HashSet<string> variableSet = new HashSet<string>();
        // Loops through each token and checks if it is a variable
        foreach (string token in TokenList)
        {
            if (IsVar(token))
                variableSet.Add(token.ToUpper()); // Adds variable to set and capitalizes it
        }
        return variableSet;
    }

    /// <summary>
    /// <para>
    /// Returns a string representation of a canonical form of the formula.
    /// </para>
    /// <para>
    /// The string will contain no spaces.
    /// </para>
    /// <para>
    /// If the string is passed to the Formula constructor, the new Formula f
    /// will be such that this.ToString() == f.ToString().
    /// </para>
    /// <para>
    /// All of the variable and number tokens in the string will be normalized.
    /// For numbers, this means that the original string token is converted to
    /// a number using double.Parse or double.TryParse, then converted back to a
    /// string using double.ToString.
    /// For variables, this means all letters are uppercased.
    /// </para>
    /// <para>
    /// For example:
    /// </para>
    /// <code>
    /// new("x1 + Y1").ToString() should return "X1+Y1"
    /// new("x1 + 5.0000").ToString() should return "X1+5".
    /// </code>
    /// <para>
    /// This method should execute in O(1) time.
    /// <para>
    /// </summary>
    /// <returns>
    /// A canonical version (string) of the formula. All "equal" formulas
    /// should have the same value here.
    /// </returns>
    public override string ToString()
    {
        return TokenString;
    }

    /// <summary>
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
    /// <para>
    /// Given an expression, enumerates the tokens that compose it.
    /// </para>
    /// <para>
    /// Tokens returned are:
    /// </para>
    /// <list type="bullet">
    /// <item>left paren</item>
    /// <item>right paren</item>
    /// <item>one of the four operator symbols</item>
    /// <item>a string consisting of one or more letters followed by one or more numbers</item>
    /// <item>a double literal</item>
    /// <item>and anything that doesn't match one of the above patterns</item>
    /// </list>
    /// <para>
    /// There are no empty tokens; white space is ignored (except to separate other tokens).
    /// </para>
    /// </summary>
    /// <param name="formula"> A string representing an infix formula such as 1*B1/3.0. </param>
    /// <returns> The ordered list of tokens in the formula. </returns>
    private static List<string> GetTokens(string formula)
    {
        List<string> results = [];
        string lpPattern = @"\(";
        string rpPattern = @"\)";
        string opPattern = @"[\+\-*/]";
        string doublePattern = @"(?: \d+\.\d* | \d*\.\d+ | \d+ ) (?: [eE][\+-]?\d+)?";
        string spacePattern = @"\s+";
        // Overall pattern
        string pattern = string.Format("({0}) | ({1}) | ({2}) | ({3}) | ({4}) | ({5})",
        lpPattern,
        rpPattern,
        opPattern,
        VariableRegExPattern,
        doublePattern,
        spacePattern);
        // Enumerate matching tokens that don't consist solely of white space.
        foreach (string s in Regex.Split(formula, pattern,
        RegexOptions.IgnorePatternWhitespace))
        {
            if (!Regex.IsMatch(s, @"^\s*$", RegexOptions.Singleline))
            {
                results.Add(s);
            }
        }
        return results;
    }

    /// <summary>
    ///   <para>
    ///     Reports whether f1 == f2, using the notion of equality from the <see cref="Equals"/> method.
    ///   </para>
    /// </summary>
    /// <param name="f1"> The first of two formula objects. </param>
    /// <param name="f2"> The second of two formula objects. </param>
    /// <returns> true if the two formulas are the same.</returns>
    public static bool operator ==(Formula f1, Formula f2)
    {
        return f1.Equals(f2);
    }

    /// <summary>
    ///   <para>
    ///     Reports whether f1 != f2, using the notion of equality from the <see cref="Equals"/> method.
    ///   </para>
    /// </summary>
    /// <param name="f1"> The first of two formula objects. </param>
    /// <param name="f2"> The second of two formula objects. </param>
    /// <returns> true if the two formulas are not equal to each other.</returns>
    public static bool operator !=(Formula f1, Formula f2)
    {
        if (!f1.Equals(f2))
            return true;
        return false;
    }

    /// <summary>
    ///   <para>
    ///     Determines if two formula objects represent the same formula.
    ///   </para>
    ///   <para>
    ///     By definition, if the parameter is null or does not reference 
    ///     a Formula Object then return false.
    ///   </para>
    ///   <para>
    ///     Two Formulas are considered equal if their canonical string representations
    ///     (as defined by ToString) are equal.  
    ///   </para>
    /// </summary>
    /// <param name="obj"> The other object.</param>
    /// <returns>
    ///   True if the two objects represent the same formula.
    /// </returns>
    public override bool Equals(object? obj)
    {
        // Cast obj to a Formula
        Formula? formula2 = obj as Formula;
        // Checks if it is null, and returns false if so
        if (formula2 is null)
            return false;
        // Compares canonical string representation for equality
        string string1 = this.ToString();
        string string2 = formula2.ToString();
        return string1.Equals(string2);
    }

    /// <summary>
    ///   <para>
    ///     Evaluates this Formula, using the lookup delegate to determine the values of
    ///     variables.
    ///   </para>
    ///   <remarks>
    ///     When the lookup method is called, it will always be passed a normalized (capitalized)
    ///     variable name.  The lookup method will throw an ArgumentException if there is
    ///     not a definition for that variable token.
    ///   </remarks>
    ///   <para>
    ///     If no undefined variables or divisions by zero are encountered when evaluating
    ///     this Formula, the numeric value of the formula is returned.  Otherwise, a 
    ///     FormulaError is returned (with a meaningful explanation as the Reason property).
    ///   </para>
    ///   <para>
    ///     This method should never throw an exception.
    ///   </para>
    /// </summary>
    /// <param name="lookup">
    ///   <para>
    ///     Given a variable symbol as its parameter, lookup returns the variable's value
    ///     (if it has one) or throws an ArgumentException (otherwise).  This method will expect 
    ///     variable names to be normalized.
    ///   </para>
    /// </param>
    /// <returns> Either a double or a FormulaError, based on evaluating the formula.</returns>
    public object Evaluate(Lookup lookup)
    {
        Stack<double> valueStack = new Stack<double>(); // stack for values and calculations
        Stack<string> operatorStack = new Stack<string>(); // stack for operators

        foreach (string t in GetTokens(TokenString))
        {
            // If the current token is a number or variable
            if (IsNum(t) || IsVar(t))
            {
                // Gets the current token as a double by looking it up or parsing it,
                // catches error if variable is undefined and returns a FormulaError
                double value;
                if (IsVar(t))
                {
                    try { value = lookup(t); }
                    catch (Exception) { return new FormulaError("Error: Value for a cell not found.").Reason; }
                }
                else { value = double.Parse(t); }

                // And if the next operator is * or /, apply operator to token and next value,
                // making sure to check for division by 0
                if (operatorStack.Count != 0 && Regex.IsMatch(operatorStack.Peek(), @"[*/]"))
                {
                    if (value == 0 && operatorStack.Peek() == "/")
                        return new FormulaError("Error: Cannot divide by 0.").Reason;
                    DoOperation(valueStack, operatorStack, value);
                }
                // If not * or /, just add the value to the value stack
                else
                    valueStack.Push(value);
            }
            // If the current token is + or -
            else if (Regex.IsMatch(t, @"[\+\-]"))
            {
                // And if the next operator is + or - , apply operator to next two values
                if (operatorStack.Count != 0 && Regex.IsMatch(operatorStack.Peek(), @"[\+\-]"))
                    DoOperation(valueStack, operatorStack);

                // Add current operator to stack
                operatorStack.Push(t);
            }
            // If the current token is *, /, or (
            else if (Regex.IsMatch(t, @"[\(*/]"))
            {
                operatorStack.Push(t); // Just add it to the operator stack
            }
            // If the current token is )
            else if (t == ")")
            {
                // And if the next operator is + or -, apply operator to next two values
                if (operatorStack.Count != 0 && Regex.IsMatch(operatorStack.Peek(), @"[\+\-]"))
                {
                    DoOperation(valueStack, operatorStack);
                }
                // Removes other "(" from operator stack
                operatorStack.Pop();

                // If the next operator is * or /, apply operator to next two values,
                // making sure to check for division by 0
                if (operatorStack.Count != 0 &&  Regex.IsMatch(operatorStack.Peek(), @"[*/]"))
                {
                    double value = valueStack.Pop();
                    if (value == 0 && operatorStack.Peek() == "/")
                        return new FormulaError("Error: Cannot divide by 0.").Reason;
                    DoOperation(valueStack, operatorStack, value);
                }
            }
        }
        // If the operator stack is not empty then calculate the last operation before returning the last value
        if (operatorStack.Count != 0)
            DoOperation(valueStack, operatorStack);

        // Retrieves and returns the final value
        return valueStack.Pop();
    }

    /// <summary>
    ///   <para>
    ///     Retrieves the next operator and value from the given operatorStack and valueStack, and evaluates it
    ///     with a given value. Adds it to the value stack. (This is the version for division and multiplication)
    ///   </para>
    /// </summary>
    /// <param name="valueStack"> The stack that holds token values and where the evaluated value will be added </param>
    /// <param name="operatorStack"> The stack that holds the operators and order to use them </param>
    /// <param name="value"> The given value to use to evaluate </param>
    private static void DoOperation(Stack<double> valueStack, Stack<string> operatorStack, double value)
    {
        // Retrieves the next operator and value
        string op = operatorStack.Pop();
        double result = 0;
        double nextValue = valueStack.Pop();

        // Applies the operator to the popped value and given current value, then pushes
        // it to the value stack
        if (op == "*")
            result = nextValue * value;
        else if (op == "/")
            result = nextValue / value;
        valueStack.Push(result);
    }

    /// <summary>
    ///   <para>
    ///     Retrieves the next operator and two values from the given operatorStack and valueStack, and evaluates it. 
    ///     Adds it to the value stack. (This is the version for addition and subtraction)
    ///   </para>
    /// </summary>
    /// <param name="valueStack"> The stack that holds token values and where the evaluated value will be added </param>
    /// <param name="operatorStack"> The stack that holds the operators and order to use them </param>
    private static void DoOperation(Stack<double> valueStack, Stack<string> operatorStack)
    {
        // Retrieves the next operator and values
        string op = operatorStack.Pop();
        double value = valueStack.Pop();
        double nextValue = valueStack.Pop();
        double result = 0;
        // Applies the operator to the popped values, then pushes
        // it to the value stack
        if (op == "+")
            result = nextValue + value;
        else if (op == "-")
            result = nextValue - value;
        valueStack.Push(result);
    }

    /// <summary>
    ///   <para>
    ///     Returns a hash code for this Formula.  If f1.Equals(f2), then it must be the
    ///     case that f1.GetHashCode() == f2.GetHashCode().  Ideally, the probability that two
    ///     randomly-generated unequal Formulas have the same hash code should be extremely small.
    ///   </para>
    /// </summary>
    /// <returns> The hashcode for the object. </returns>
    public override int GetHashCode()
    {
        // Returns the hashcode of the normalized formula
        return this.ToString().GetHashCode();
    }
}

/// <summary>
/// Used to report syntax errors in the argument to the Formula constructor.
/// </summary>
public class FormulaFormatException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="FormulaFormatException"/> class.
    /// <para>
    /// Constructs a FormulaFormatException containing the explanatory message.
    /// </para>
    /// </summary>
    /// <param name="message"> A developer defined message describing why the exception occured.</param>
    public FormulaFormatException(string message)
    : base(message)
    {
        // All this does is call the base constructor. No extra code needed.
    }
}

/// <summary>
/// Used as a possible return value of the Formula.Evaluate method.
/// </summary>
public class FormulaError
{
    /// <summary>
    ///   Initializes a new instance of the <see cref="FormulaError"/> class.
    ///   <para>
    ///     Constructs a FormulaError containing the explanatory reason.
    ///   </para>
    /// </summary>
    /// <param name="message"> Contains a message for why the error occurred.</param>
    public FormulaError(string message)
    {
        Reason = message;
    }

    /// <summary>
    ///  Gets the reason why this FormulaError was created.
    /// </summary>
    public string Reason { get; private set; }
}

/// <summary>
///   Any method meeting this type signature can be used for
///   looking up the value of a variable.
/// </summary>
/// <exception cref="ArgumentException">
///   If a variable name is provided that is not recognized by the implementing method,
///   then the method should throw an ArgumentException.
/// </exception>
/// <param name="variableName">
///   The name of the variable (e.g., "A1") to lookup.
/// </param>
/// <returns> The value of the given variable (if one exists). </returns>
public delegate double Lookup(string variableName);