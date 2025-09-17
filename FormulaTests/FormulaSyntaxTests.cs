// <copyright file="FormulaSyntaxTests.cs" company="UofU-CS3500">
//   Copyright 2024 UofU-CS3500. All rights reserved.
// </copyright>
// <authors> Kalina Tran </authors>
// <date> 1/22/2025 </date>

namespace CS3500.FormulaTests;

using CS3500.Formula;

/// <summary>
///   <para>
///     The following class shows the basics of how to use the MSTest framework,
///     including:
///   </para>
///   <list type="number">
///     <item> How to catch exceptions. </item>
///     <item> How a test of valid code should look. </item>
///   </list>
/// </summary>
[TestClass]
public class FormulaSyntaxTests
{
    // --- Tests for One Token Rule ---

    /// <summary>
    ///   <para>
    ///     This test makes sure the right kind of exception is thrown
    ///     when trying to create a formula with no tokens.
    ///   </para>
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(FormulaFormatException))]
    public void FormulaConstructor_TestNoTokens_Invalid()
    {
        _ = new Formula(string.Empty);
    }

    /// <summary>
    ///   <para>
    ///     Make sure the constructor works when trying to create a formula for one variable.
    ///   </para>
    /// </summary>
    [TestMethod]
    public void FormulaConstructor_TestOneTokenVariable_Valid()
    {
        _ = new Formula("a1");
    }

    /// <summary>
    ///   <para>
    ///     Make sure the constructor works when trying to create a formula for one number.
    ///   </para>
    /// </summary>
    [TestMethod]
    public void FormulaConstructor_TestOneTokenNumber_Valid2()
    {
        _ = new Formula("22");
    }

    // --- Tests for Valid Token Rule ---

    /// <summary>
    ///   <para>
    ///     Make sure the constructor works when trying to create a formula for number tokens.
    ///   </para>
    /// </summary>
    [TestMethod]
    public void FormulaConstructor_TestValidTokensNumbers_Valid1()
    {
        _ = new Formula("2 - 1");
    }

    /// <summary>
    ///   <para>
    ///     Make sure the constructor works when trying to create a formula for scientific number tokens.
    ///   </para>
    /// </summary>
    [TestMethod]
    public void FormulaConstructor_TestValidTokensScientificNumber_Valid2()
    {
        _ = new Formula("2e6");
    }

    /// <summary>
    ///   <para>
    ///     Make sure the constructor works when trying to create a formula for scientific number tokens.
    ///   </para>
    /// </summary>
    [TestMethod]
    public void FormulaConstructor_TestValidTokensNegativeScientificNumber_Valid3()
    {
        _ = new Formula("2e-6");
    }

    /// <summary>
    ///   <para>
    ///     Make sure the constructor works when trying to create a formula for scientific number tokens.
    ///   </para>
    /// </summary>
    [TestMethod]
    public void FormulaConstructor_TestValidTokensCapitalScientificNumber_Valid3()
    {
        _ = new Formula("2E6");
    }

    /// <summary>
    ///   <para>
    ///     Make sure the constructor works when trying to create a formula for decimal number tokens.
    ///   </para>
    /// </summary>
    [TestMethod]
    public void FormulaConstructor_TestValidTokensDecimalNumber_Valid3()
    {
        _ = new Formula("9.22");
    }

    /// <summary>
    ///   <para>
    ///     Make sure the constructor works when trying to create a formula for variable tokens.
    ///   </para>
    /// </summary>
    [TestMethod]
    public void FormulaConstructor_TestValidTokensVariable_Valid3()
    {
        _ = new Formula("a2");
    }

    /// <summary>
    ///   <para>
    ///     Make sure the constructor works when trying to create a formula for variable tokens.
    ///   </para>
    /// </summary>
    [TestMethod]
    public void FormulaConstructor_TestValidTokensVariable_Valid4()
    {
        _ = new Formula("AAab1");
    }

    /// <summary>
    ///   <para>
    ///     Make sure the constructor works when trying to create a formula for variable tokens.
    ///   </para>
    /// </summary>
    [TestMethod]
    public void FormulaConstructor_TestValidTokensVariable_Valid5()
    {
        _ = new Formula("abc123");
    }

    /// <summary>
    ///   <para>
    ///     Make sure the constructor works when trying to create a formula for the addition operator.
    ///   </para>
    /// </summary>
    [TestMethod]
    public void FormulaConstructor_TestValidTokenAdditionOperator_Valid6()
    {
        _ = new Formula("1 + 1");
    }

    /// <summary>
    ///   <para>
    ///     Make sure the constructor works when trying to create a formula for the subtraction operator.
    ///   </para>
    /// </summary>
    [TestMethod]
    public void FormulaConstructor_TestValidTokenSubtractionOperator_Valid7()
    {
        _ = new Formula("1 - 1");
    }

    /// <summary>
    ///   <para>
    ///     Make sure the constructor works when trying to create a formula for the division operator.
    ///   </para>
    /// </summary>
    [TestMethod]
    public void FormulaConstructor_TestValidTokenDivisionOperator_Valid8()
    {
        _ = new Formula("1 / 1");
    }

    /// <summary>
    ///   <para>
    ///     Make sure the constructor works when trying to create a formula for the multiplication operator.
    ///   </para>
    /// </summary>
    [TestMethod]
    public void FormulaConstructor_TestValidTokenMultiplicationOperator_Valid9()
    {
        _ = new Formula("1 * 1");
    }

    /// <summary>
    ///   <para>
    ///     Make sure the constructor works when trying to create a formula for parentheses.
    ///   </para>
    /// </summary>
    [TestMethod]
    public void FormulaConstructor_TestValidTokenParentheseOperator_Valid10()
    {
        _ = new Formula("(1)");
    }

    /// <summary>
    ///   <para>
    ///     Make sure the constructor works when trying to create a formula for all operators.
    ///   </para>
    /// </summary>
    [TestMethod]
    public void FormulaConstructor_TestValidTokensAllOperators_Valid11()
    {
        _ = new Formula("(3 - 1 * 2 / 1 + 9)");
    }

    /// <summary>
    ///   <para>
    ///     Make sure the constructor throws a FormulaFormatException for invalid tokens.
    ///   </para>
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(FormulaFormatException))]
    public void FormulaConstructor_TestInvalidTokens_Invalid1()
    {
        _ = new Formula("2 ^ 8 % 1");
    }

    /// <summary>
    ///   <para>
    ///     Make sure the constructor throws a FormulaFormatException for invalid variable token.
    ///   </para>
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(FormulaFormatException))]
    public void FormulaConstructor_TestInvalidVariable1_Invalid2()
    {
        _ = new Formula("a1b2");
    }

    /// <summary>
    ///   <para>
    ///     Make sure the constructor throws a FormulaFormatException for invalid variable token.
    ///   </para>
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(FormulaFormatException))]
    public void FormulaConstructor_TestInvalidVariable2_Invalid3()
    {
        _ = new Formula("a");
    }

    /// <summary>
    ///   <para>
    ///     Make sure the constructor throws a FormulaFormatException for invalid variable token.
    ///   </para>
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(FormulaFormatException))]
    public void FormulaConstructor_TestInvalidVariable3_Invalid4()
    {
        _ = new Formula("1a");
    }

    /// <summary>
    ///   <para>
    ///     Make sure the constructor throws a FormulaFormatException for invalid variable token.
    ///   </para>
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(FormulaFormatException))]
    public void FormulaConstructor_TestInvalidVariable4_Invalid5()
    {
        _ = new Formula("a123a");
    }

    // --- Tests for Closing Parenthesis Rule

    /// <summary>
    ///   <para>
    ///     Make sure the constructor works when trying to create a formula for a set of parentheses.
    ///   </para>
    /// </summary>
    [TestMethod]
    public void FormulaConstructor_TestClosingParenthesesSingle_Valid1()
    {
        _ = new Formula("(1)");
    }

    /// <summary>
    ///   <para>
    ///     Make sure the constructor works when trying to create a formula for many sets of parentheses.
    ///   </para>
    /// </summary>
    [TestMethod]
    public void FormulaConstructor_TestClosingParenthesesMultiple_Valid2()
    {
        _ = new Formula("(1) + (9 / 3) - (a1)");
    }

    /// <summary>
    ///   <para>
    ///     Make sure the constructor throws a FormulaFormatException for greater closing parentheses reading left to right.
    ///   </para>
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(FormulaFormatException))]
    public void FormulaConstructor_TestClosingParenthesesGreater_Invalid1()
    {
        _ = new Formula("(3 - 1)) / (1");
    }

    /// <summary>
    ///   <para>
    ///     Make sure the constructor throws a FormulaFormatException for greater closing parenthese at the start.
    ///   </para>
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(FormulaFormatException))]
    public void FormulaConstructor_TestParenthesesSwap_Invalid2()
    {
        _ = new Formula(")a1 - b1(");
    }

    // --- Tests for Balanced Parentheses Rule

    /// <summary>
    ///   <para>
    ///     Make sure the constructor works when trying to create a formula for balanced consecutive sets of parentheses.
    ///   </para>
    /// </summary>
    [TestMethod]
    public void FormulaConstructor_TestBalancedParenthesesConsecutive_Valid1()
    {
        _ = new Formula("(((1 / 1)))");
    }

    /// <summary>
    ///   <para>
    ///     Make sure the constructor works for balanced spread out sets of parentheses.
    ///   </para>
    /// </summary>
    [TestMethod]
    public void FormulaConstructor_TestBalancedParenthesesSplit_Valid2()
    {
        _ = new Formula("((1) + (4)) / (6)");
    }

    /// <summary>
    ///   <para>
    ///     Make sure the constructor throws a FormulaFormatException for greater opening parentheses.
    ///   </para>
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(FormulaFormatException))]
    public void FormulaConstructor_TestMoreOpeningParentheses_Invalid1()
    {
        _ = new Formula("((9 + 22)");
    }

    /// <summary>
    ///   <para>
    ///     Make sure the constructor throws a FormulaFormatException for greater closing parentheses.
    ///   </para>
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(FormulaFormatException))]
    public void FormulaConstructor_TestMoreClosingParentheses_Invalid2()
    {
        _ = new Formula("(9 + 22))");
    }

    // --- Tests for First Token Rule

    /// <summary>
    ///   <para>
    ///     Make sure the constructor works when trying to create a formula for the first token being a number.
    ///   </para>
    /// </summary>
    [TestMethod]
    public void FormulaConstructor_TestFirstTokenNumber_Valid1()
    {
        _ = new Formula("1 + 1");
    }

    /// <summary>
    ///   <para>
    ///     Make sure the constructor works when trying to create a formula for the first token being a variable.
    ///   </para>
    /// </summary>
    [TestMethod]
    public void FormulaConstructor_TestFirstTokenVariable_Valid2()
    {
        _ = new Formula("a1 + 1");
    }

    /// <summary>
    ///   <para>
    ///     Make sure the constructor works when trying to create a formula for the first token being a opening parenthese.
    ///   </para>
    /// </summary>
    [TestMethod]
    public void FormulaConstructor_TestFirstTokenOpenParenthese_Valid3()
    {
        _ = new Formula("(a1)");
    }

    /// <summary>
    ///   <para>
    ///     Make sure the constructor throws a FormulaFormatException for the first token being an invalid token.
    ///   </para>
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(FormulaFormatException))]
    public void FormulaConstructor_TestFirstTokenNegative_Invalid1()
    {
        _ = new Formula("-1 + 1");
    }

    /// <summary>
    ///   <para>
    ///     Make sure the constructor throws a FormulaFormatException for the first token being an invalid variable.
    ///   </para>
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(FormulaFormatException))]
    public void FormulaConstructor_TestFirstTokenInvalidVariable_Invalid2()
    {
        _ = new Formula("1ab / 1");
    }

    /// <summary>
    ///   <para>
    ///     Make sure the constructor throws a FormulaFormatException for the first token being a closing parenthese.
    ///   </para>
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(FormulaFormatException))]
    public void FormulaConstructor_TestFirstTokenClosingParenthese_Invalid3()
    {
        _ = new Formula(")7 - 5");
    }

    // --- Tests for  Last Token Rule ---

    /// <summary>
    ///   <para>
    ///     Make sure the constructor works when trying to create a formula for the last token being a number
    ///   </para>
    /// </summary>
    [TestMethod]
    public void FormulaConstructor_TestLastTokenNumber_Valid1()
    {
        _ = new Formula("9 - 22");
    }

    /// <summary>
    ///   <para>
    ///     Make sure the constructor works when trying to create a formula for the last token being a closing parenthese.
    ///   </para>
    /// </summary>
    [TestMethod]
    public void FormulaConstructor_TestLastTokenClosingParenthese_Valid2()
    {
        _ = new Formula("(1 + 1)");
    }

    /// <summary>
    ///   <para>
    ///     Make sure the constructor works when trying to create a formula for the last token being a variable.
    ///   </para>
    /// </summary>
    [TestMethod]
    public void FormulaConstructor_TestLastTokenVariable_Valid3()
    {
        _ = new Formula("10 / b1");
    }

    /// <summary>
    ///   <para>
    ///     Make sure the constructor throws a FormulaFormatException for the last token being an invalid token.
    ///   </para>
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(FormulaFormatException))]
    public void FormulaConstructor_TestLastTokenInvalid_Invalid1()
    {
        _ = new Formula("1 - 2%");
    }

    /// <summary>
    ///   <para>
    ///     Make sure the constructor throws a FormulaFormatException for the last token being an invalid variable.
    ///   </para>
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(FormulaFormatException))]
    public void FormulaConstructor_TestLastTokenInvalidVariable_Invalid2()
    {
        _ = new Formula("1 - a");
    }

    /// <summary>
    ///   <para>
    ///     Make sure the constructor throws a FormulaFormatException for the last token being an invalid variable.
    ///   </para>
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(FormulaFormatException))]
    public void FormulaConstructor_TestLastTokenInvalidOperator_Invalid2()
    {
        _ = new Formula("1 - a+");
    }

    /// <summary>
    ///   <para>
    ///     Make sure the constructor throws a FormulaFormatException for the lat token being a opening parenthese.
    ///   </para>
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(FormulaFormatException))]
    public void FormulaConstructor_TestLastTokenOpeningParenthese_Invalid3()
    {
        _ = new Formula("1 + 1(");
    }

    // --- Tests for Parentheses/Operator Following Rule ---

    /// <summary>
    ///   <para>
    ///     Make sure the constructor works when trying to create a formula for a number following an open parenthese and operator.
    ///   </para>
    /// </summary>
    [TestMethod]
    public void FormulaConstructor_TestNumberFollowingOpenParenthisisOperator_Valid1()
    {
        _ = new Formula("(10 / 5)");
    }

    /// <summary>
    ///   <para>
    ///     Make sure the constructor works when trying to create a formula for a variable following an open parenthese and operator.
    ///   </para>
    /// </summary>
    [TestMethod]
    public void FormulaConstructor_TestVariableFollowingOpenParentheseOperator_Valid2()
    {
        _ = new Formula("(a10 / b10)");
    }

    /// <summary>
    ///   <para>
    ///     Make sure the constructor works when trying to create a formula for a opening parenthese following an open parenthese and operator.
    ///   </para>
    /// </summary>
    [TestMethod]
    public void FormulaConstructor_TestOpenFollowingOpen_Valid3()
    {
        _ = new Formula("((1) / b10)");
    }

    /// <summary>
    ///   <para>
    ///     Make sure the constructor throws a FormulaFormatException for a invalid token following an open parenthese.
    ///   </para>
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(FormulaFormatException))]
    public void FormulaConstructor_TestInvalidFollowingOpen_Invalid1()
    {
        _ = new Formula("(-10 - 10)");
    }

    /// <summary>
    ///   <para>
    ///     Make sure the constructor throws a FormulaFormatException for a invalid token following an operator.
    ///   </para>
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(FormulaFormatException))]
    public void FormulaConstructor_TestInvalidFollowingOperator_Invalid2()
    {
        _ = new Formula("1 +- 10)");
    }

    /// <summary>
    ///   <para>
    ///     Make sure the constructor throws a FormulaFormatException for a closing parenthese following an open parenthese.
    ///   </para>
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(FormulaFormatException))]
    public void FormulaConstructor_TestClosingFollowingOpen_Invalid3()
    {
        _ = new Formula("()1 + 10");
    }

    /// <summary>
    ///   <para>
    ///     Make sure the constructor throws a FormulaFormatException for a closing parenthese following an operator.
    ///   </para>
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(FormulaFormatException))]
    public void FormulaConstructor_TestClosingFollowingOperator_Invalid4()
    {
        _ = new Formula("(1 +) 10");
    }

    // --- Tests for Extra Following Rule ---

    /// <summary>
    ///   <para>
    ///     Make sure the constructor works when trying to create a formula for an operator following a number.
    ///   </para>
    /// </summary>
    [TestMethod]
    public void FormulaConstructor_TestOperatorFollowingNumber_Valid1()
    {
        _ = new Formula("1 * 4");
    }

    /// <summary>
    ///   <para>
    ///     Make sure the constructor works when trying to create a formula for an operator following a variable.
    ///   </para>
    /// </summary>
    [TestMethod]
    public void FormulaConstructor_TestOperatorFollowingVariable_Valid2()
    {
        _ = new Formula("1 * 4");
    }

    /// <summary>
    ///   <para>
    ///     Make sure the constructor works when trying to create a formula for an operator following a closing parenthese.
    ///   </para>
    /// </summary>
    [TestMethod]
    public void FormulaConstructor_TestOperatorFollowingClosing_Valid3()
    {
        _ = new Formula("(1) - 5");
    }


    /// <summary>
    ///   <para>
    ///     Make sure the constructor works when trying to create a formula for a closing parenthese following a number.
    ///   </para>
    /// </summary>
    [TestMethod]
    public void FormulaConstructor_TestClosingFollowingNumber_Valid4()
    {
        _ = new Formula("(1 * 4)");
    }


    /// <summary>
    ///   <para>
    ///     Make sure the constructor works when trying to create a formula for a closing parenthese following a variable.
    ///   </para>
    /// </summary>
    [TestMethod]
    public void FormulaConstructor_TestClosingFollowingVariable_Valid5()
    {
        _ = new Formula("(4 * a1)");
    }


    /// <summary>
    ///   <para>
    ///     Make sure the constructor works when trying to create a formula for a closing parenthese following a closing parenthese.
    ///   </para>
    /// </summary>
    [TestMethod]
    public void FormulaConstructor_TestClosingFollowingClosing_Valid6()
    {
        _ = new Formula("((1 + 1))");
    }


    /// <summary>
    ///   <para>
    ///     Make sure the constructor throws a FormulaFormatExceptionn for an invalid token following a number.
    ///   </para>
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(FormulaFormatException))]
    public void FormulaConstructor_TestInvalidFollowingNumber_Invalid1()
    {
        _ = new Formula("1 % 6");
    }

    /// <summary>
    ///   <para>
    ///     Make sure the constructor throws a FormulaFormatExceptionn for an invalid variable following a number.
    ///   </para>
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(FormulaFormatException))]
    public void FormulaConstructor_TestInvalidVariableFollowingNumber_Invalid2()
    {
        _ = new Formula("1 ab$ 6");
    }

    /// <summary>
    ///   <para>
    ///     Make sure the constructor throws a FormulaFormatException for an invalid token following a variable.
    ///   </para>
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(FormulaFormatException))]
    public void FormulaConstructor_TestInvalidFollowingVariable_Invalid3()
    {
        _ = new Formula("a1 % 6");
    }

    /// <summary>
    ///   <para>
    ///     Make sure the constructor throws a FormulaFormatException for an invalid variable following a variable.
    ///   </para>
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(FormulaFormatException))]
    public void FormulaConstructor_TestInvalidVariableFollowingVariable_Invalid4()
    {
        _ = new Formula("a1 a2o 6");
    }

    /// <summary>
    ///   <para>
    ///     Make sure the constructor throws a FormulaFormatException for an invalid token following a closing parenthese.
    ///   </para>
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(FormulaFormatException))]
    public void FormulaConstructor_TestInvalidFollowingClosing_Invalid5()
    {
        _ = new Formula("(3 * 4) % 1");
    }

    /// <summary>
    ///   <para>
    ///     Make sure the constructor throws a FormulaFormatException for an invalid variable following a closing parenthese.
    ///   </para>
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(FormulaFormatException))]
    public void FormulaConstructor_TestInvalidVariableFollowingClosing_Invalid6()
    {
        _ = new Formula("(3 * 4) b 1");
    }

    /// <summary>
    ///   <para>
    ///     Make sure the constructor throws a FormulaFormatException for an open parenthese following a number.
    ///   </para>
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(FormulaFormatException))]
    public void FormulaConstructor_TestOpeingFollowingNumber_Invalid7()
    {
        _ = new Formula("(1 + 1()");
    }

    /// <summary>
    ///   <para>
    ///     Make sure the constructor throws a FormulaFormatException for an open parenthese following a varibale.
    ///   </para>
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(FormulaFormatException))]
    public void FormulaConstructor_TestOpeningFollowingVariable_Invalid8()
    {
        _ = new Formula("a1(1 + 1)");
    }

    /// <summary>
    ///   <para>
    ///     Make sure the constructor throws a FormulaFormatException for an open parenthese following a closing parenthese.
    ///   </para>
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(FormulaFormatException))]
    public void FormulaConstructor_TestOpeningFollowingClosing_Invalid9()
    {
        _ = new Formula("(1 + 1)(");
    }

    // -- TESTS FOR GETVARIABLES --

    /// <summary>
    ///   <para>
    ///     Make sure the GetVariables method works for a single variable.
    ///   </para>
    /// </summary>
    [TestMethod]
    public void GetVariables_TestSingleVariable_Valid1()
    {
        Formula f = new ("aAbBcC1");
        ISet<string> result = f.GetVariables();

        HashSet<string> expected = new HashSet<string>() { "AABBCC1" };
        Assert.IsTrue(result.SetEquals(expected));
    }

    /// <summary>
    ///   <para>
    ///     Make sure the GetVariables method works for an expression with multiple variables and operators.
    ///   </para>
    /// </summary>
    [TestMethod]
    public void GetVariables_TestVariableAndOperators_Valid2()
    {
        Formula f = new ("(A1 + b2 / CE3)");
        ISet<string> result = f.GetVariables();

        HashSet<string> expected = new HashSet<string>() { "A1", "B2", "CE3" };
        Assert.IsTrue(result.SetEquals(expected));
    }

    /// <summary>
    ///   <para>
    ///     Make sure the GetVariables method works for duplicate variables with differnt capitalization.
    ///   </para>
    /// </summary>
    [TestMethod]
    public void GetVariables_TestDuplicateVariables_Valid3()
    {
        Formula f = new ("ab15 - ab3 / aB15 * Ab15");
        ISet<string> result = f.GetVariables();

        HashSet<string> expected = new HashSet<string>() { "AB15", "AB3" };
        Assert.IsTrue(result.SetEquals(expected));
    }

    /// <summary>
    ///   <para>
    ///     Make sure the GetVariables method works for an expression with no variables.
    ///   </para>
    /// </summary>
    [TestMethod]
    public void GetVariables_TestNoVariables_Valid4()
    {
        Formula f = new ("1 + 2e6 / 3");
        ISet<string> result = f.GetVariables();

        ISet<string> expected = new HashSet<string>() { };
        Assert.IsTrue(result.SetEquals(expected));
    }

    /// <summary>
    ///   <para>
    ///     Make sure the GetVariables method does not return a set with duplicate variables.
    ///   </para>
    /// </summary>
    [TestMethod]
    public void GetVariables_TestCaseSensitiveVariables_Invalid1()
    {
        Formula f = new("abc1 + Abc1 + aBc1 + abC1");
        ISet<string> result = f.GetVariables();

        HashSet<string> expected = new HashSet<string>() { "abc1", "Abc1", "aBc1", "abC1" };
        Assert.IsFalse(result.SetEquals(expected));
    }

    // -- TESTS FOR TOSTRING --

    /// <summary>
    ///   <para>
    ///     Make sure the ToString method works for an expression with a singular token.
    ///   </para>
    /// </summary>
    [TestMethod]
    public void ToString_TestSingleToken_Valid1()
    {
        Formula f = new("4");
        string result = f.ToString();

        string expected = "4";
        Assert.IsTrue(result.Equals(expected));
    }

    /// <summary>
    ///   <para>
    ///     Make sure the ToString method works for a normal expression.
    ///   </para>
    /// </summary>
    [TestMethod]
    public void ToString_TestNormal_Valid2()
    {
        Formula f = new("(1 + 1)");
        string result = f.ToString();

        string expected = "(1+1)";
        Assert.IsTrue(result.Equals(expected));
    }

    /// <summary>
    ///   <para>
    ///     Make sure the ToString method works for an expression with number tokens in many different forms.
    ///   </para>
    /// </summary>
    [TestMethod]
    public void ToString_TestNumberTokens_Valid3()
    {
        Formula f = new("4.92 + 4e2 + 1.000 + 009");
        string result = f.ToString();

        string expected = "4.92+400+1+9";
        Assert.IsTrue(result.Equals(expected));
    }

    /// <summary>
    ///   <para>
    ///     Make sure the ToString method works for an expression with variable tokens in many different forms.
    ///   </para>
    /// </summary>
    [TestMethod]
    public void ToString_TestVariableTokens_Valid4()
    {
        Formula f = new("a1 + aAbB2 + abc123");
        string result = f.ToString();

        string expected = "A1+AABB2+ABC123";
        Assert.IsTrue(result.Equals(expected));
    }

    /// <summary>
    ///   <para>
    ///     Make sure the ToString method works for an expression with lots of whitespace.
    ///   </para>
    /// </summary>
    [TestMethod]
    public void ToString_TestLargeSpaces_Valid5()
    {
        Formula f = new("1     +   1");
        string result = f.ToString();

        string expected = "1+1";
        Assert.IsTrue(result.Equals(expected));
    }

    /// <summary>
    ///   <para>
    ///     Make sure the ToString method works for an expression with all operators.
    ///   </para>
    /// </summary>
    [TestMethod]
    public void ToString_TestAllOperators_Valid6()
    {
        Formula f = new("(1 + 2 - 3 / 4 * 5)");
        string result = f.ToString();

        string expected = "(1+2-3/4*5)";
        Assert.IsTrue(result.Equals(expected));
    }

    /// <summary>
    ///   <para>
    ///     Make sure the ToString method doesn't keep whitespaces in an expression.
    ///   </para>
    /// </summary>
    [TestMethod]
    public void ToString_TestSpaces_Invalid1()
    {
        Formula f = new("1 + 2");
        string result = f.ToString();

        string expected = "1 + 2";
        Assert.IsFalse(result.Equals(expected));
    }

    /// <summary>
    ///   <para>
    ///     Make sure the ToString method normalizes all number tokens.
    ///   </para>
    /// </summary>
    [TestMethod]
    public void ToString_TestNumbers_Invalid2()
    {
        Formula f = new("1.0 + 1e2");
        string result = f.ToString();

        string expected = "1.0+1e2";
        Assert.IsFalse(result.Equals(expected));
    }

    /// <summary>
    ///   <para>
    ///     Make sure the ToString method uppercases and normales all variable tokens.
    ///   </para>
    /// </summary>
    [TestMethod]
    public void ToString_TestVariableCapitalization_Invalid()
    {
        Formula f = new("a1 + abc123");
        string result = f.ToString();

        string expected = "a1+abc123";
        Assert.IsFalse(result.Equals(expected));
    }

    /// --- Tests for GetVariables ---

    /// <summary>
    ///     Make sure the GetVariables method correctly returns an empty set for a formula with no variables
    /// </summary>
    [TestMethod]
    public void GetVariables_TestEmpty_Valid()
    {
        Formula f = new("1 + 1");
        HashSet<string> expected = new();

        Assert.IsTrue(expected.SetEquals(f.GetVariables()));
    }

    /// <summary>
    ///     Make sure the GetVariables method returns the correct set for a formula with only one variable
    /// </summary>
    [TestMethod]
    public void GetVariables_TestSingle_Valid()
    {
        Formula f = new("1 + a1");
        HashSet<string> expected = ["A1"];

        Assert.IsTrue(expected.SetEquals(f.GetVariables()));
    }

    /// <summary>
    ///     Make sure the GetVariables method returns the correct set for a formula with only many variables
    /// </summary>
    [TestMethod]
    public void GetVariables_TestLarge_Valid()
    {
        Formula f = new("a1 + B2 * c3 / D4 - E5 + f6");
        HashSet<string> expected = ["A1", "B2", "C3", "D4", "E5", "F6"];

        Assert.IsTrue(expected.SetEquals(f.GetVariables()));
    }

    /// <summary>
    ///     Make sure the GetVariables method returns the correct set for a formula with duplicate variables
    /// </summary>
    [TestMethod]
    public void GetVariables_TestDuplicates_Valid()
    {
        Formula f = new("A1 + A1 / A1");
        HashSet<string> expected = ["A1"];

        Assert.IsTrue(expected.SetEquals(f.GetVariables()));
    }

    /// <summary>
    ///     Make sure the GetVariables method returns the correct capitalized set for a formula with 
    ///     all variables in lowercase
    /// </summary>
    [TestMethod]
    public void GetVariables_TestAllLowerCase_Valid()
    {
        Formula f = new("a1 + b2 + c3");
        HashSet<string> expected = ["A1", "B2", "C3"];

        Assert.IsTrue(expected.SetEquals(f.GetVariables()));
    }

    /// --- Tests for ToString ---

    /// <summary>
    ///     Make sure the ToString method returns the correct canonical string representation
    ///     of a formula with a single token
    /// </summary>
    [TestMethod]
    public void ToString_TestSingle_Valid()
    {
        Formula f = new("A1");
        string expected = "A1";

        Assert.IsTrue(expected.Equals(f.ToString()));
    }

    /// <summary>
    ///     Make sure the ToString method returns the correct canonical string representation
    ///     of a formula with excess whitespaces removed
    /// </summary>
    [TestMethod]
    public void ToString_TestNoWhitespace_Valid()
    {
        Formula f = new("A1     + 3/  b2     *2");
        string expected = "A1+3/B2*2";

        Assert.IsTrue(expected.Equals(f.ToString()));
    }

    /// <summary>
    ///     Make sure the ToString method returns the correct canonical string representation
    ///     of a formula with variables that are capitalized
    /// </summary>
    [TestMethod]
    public void ToString_TestNormalizeVar_Valid()
    {
        Formula f = new("aabb1 + bbcc2 - ccdd3 / ddee4*eeff5");
        string expected = "AABB1+BBCC2-CCDD3/DDEE4*EEFF5";

        Assert.IsTrue(expected.Equals(f.ToString()));
    }

    /// <summary>
    ///     Make sure the ToString method returns the correct canonical string representation
    ///     of a formula with multiple forms of doubles normalized 
    /// </summary>
    [TestMethod]
    public void ToString_TestNormalizeDoubles_Valid()
    {
        Formula f = new("10 + 10.000 + 10e0");
        string expected = "10+10+10";

        Assert.IsTrue(expected.Equals(f.ToString()));
    }

    /// <summary>
    ///     Make sure the ToString method returns the correct canonical string representation
    ///     of a large formula
    /// </summary>
    [TestMethod]
    public void ToString_TestLarge_Valid()
    {
        Formula f = new("A1 + 1 - B2 / 334 * AaBb234 + 89 * YZ999");
        string expected = "A1+1-B2/334*AABB234+89*YZ999";

        Assert.IsTrue(expected.Equals(f.ToString()));
    }

    /// --- Tests for Evaluate ---
  
    /// <summary>
    ///     Make sure the Evaluate method returns the correct result for a formula with a single 
    ///     variable with no operators
    /// </summary>
    [TestMethod]
    public void Evaluate_TestSingleToken_Valid()
    {
        Formula f = new("A1");
        double expected = 1;
        Assert.IsTrue((double)f.Evaluate(x => 1.0) == expected);
    }

    /// <summary>
    ///     Make sure the Evaluate method returns a Formula Error for a formula with division by 0
    /// </summary>
    [TestMethod]
    public void Evaluate_TestDivision_Invalid()
    {
        Formula f = new("20 / (1 - 1)");
        FormulaError result = (FormulaError)f.Evaluate(x => 1.0);

        Assert.IsTrue(result is FormulaError);
    }
    /// <summary>
    ///     Make sure the Evaluate method returns a Formula Error for a formula with division by 0
    /// </summary>
    [TestMethod]
    public void Evaluate_TestDivisionNumber_Invalid()
    {
        Formula f = new("20 / 0 + 5 * 3");
        FormulaError result = (FormulaError) f.Evaluate(x => 1.0);

        Assert.IsTrue(result is FormulaError);
    }

    /// <summary>
    ///     Make sure the Evaluate method returns a Formula Error for a formula with division by 0
    ///     of a variable
    [TestMethod]
    public void Evaluate_TestDivisionVariable_Invalid()
    {
        Formula f = new("5 / A1");
        FormulaError result = (FormulaError) f.Evaluate(x => 0.0);

        Assert.IsTrue(result is FormulaError);
    }

    /// <summary>
    ///     Make sure the Evaluate method returns the correct result for a small formula with a simple
    ///     expression
    /// </summary>
    [TestMethod]
    public void Evaluate_TestSmall_Valid()
    {
        Formula f = new("(1 / 1)");
        double expected = 1.0;

        Assert.IsTrue((double)f.Evaluate(x => 1.0) == expected);
    }

    /// <summary>
    ///     Make sure the Evaluate method returns the correct result for a large formula
    /// </summary>
    [TestMethod]
    public void Evaluate_TestLarge_Valid()
    {
        Formula f = new("A1 + 1 - B2 / 5 * AaBb234 + 89 * YZ999 + (KA22 + 20) / 1");
        double expected = 471.0;

        Assert.IsTrue((double)f.Evaluate(x => 5.0) == expected);
    }

    /// <summary>
    ///     Make sure the Evaluate method returns the correct result for a small formula with a simple
    ///     expression
    /// </summary>
    [TestMethod]
    public void Evaluate_TestClosingParen_Valid()
    {
        Formula f = new("1 + (1 / 1)");
        double expected = 2.0;
        double result = (double)f.Evaluate(x => 1.0);

        Assert.IsTrue(result == expected);
    }

    /// <summary>
    ///     Make sure the Evaluate method returns the correct result for a formula with many parentheses
    /// </summary>
    [TestMethod]
    public void Evaluate_TestParentheses_Valid()
    {
        Formula f = new("((1 + 1) / (A1 - 4) + (B1 * 2))");
        double expected = 12.0;

        Assert.IsTrue((double)f.Evaluate(x => 5.0) == expected);
    }

    /// <summary>
    ///     Make sure the Evaluate method returns the correct double (not int) result for a formula
    ///     that does not have perfect mathmatical results
    /// </summary>
    [TestMethod]
    public void Evaluate_TestDoubleRounding_Valid()
    {
        Formula f = new("A1 / 3 + 4 / 9");
        double expected = 0.7778;
        double result = Math.Round((double)f.Evaluate(x => 1.0), 4);
        Assert.IsTrue(result == expected);
    }

    private static double SomeLookup(string s)
    {
        if (s == "A1")
            return 2.0;
        else
            throw new ArgumentException("The given variable has no value.");
    }

    /// <summary>
    ///     Make sure the Evaluate method returns a formula error for a formula with undeclared variables
    /// </summary>
    [TestMethod]
    public void Evaluate_TestLookupThrow_Valid()
    {
        Formula f = new("A1 + B1 * 2");
        object o = f.Evaluate(SomeLookup);

        Assert.IsInstanceOfType(o, typeof(FormulaError));
    }

    /// --- Tests for == Overriding Operator (and Equals implicitly) ---

    /// <summary>
    ///     Make sure the == Override Operator Method returns true for two single token Formulas
    ///     that are the same but are different references
    /// </summary>
    [TestMethod]
    public void OverrideEqual_TestSingleToken_Valid()
    {
        Formula f1 = new("A1");
        Formula f2 = new("A1");
        
        Assert.IsTrue(f1 == f2);
    }

    /// <summary>
    ///     Make sure the == Override Operator Method returns true for two small Formulas
    ///     that are the same but are different references
    /// </summary>
    [TestMethod]
    public void OverrideEqual_TestSmall_Valid()
    {
        Formula f1 = new("A1 + 5 / 45");
        Formula f2 = new("A1+5/45");

        Assert.IsTrue(f1 == f2);
    }

    /// <summary>
    ///     Make sure the == Override Operator Method returns true for two large Formulas
    ///     that are the same but are different references
    /// </summary>
    [TestMethod]
    public void OverrideEqual_TestLarge_Valid()
    {
        Formula f1 = new("A1 + 1 - B2 / 5 * AaBb234 + 89 * YZ999 + (KA22 + 20) / 1");
        Formula f2 = new("A1 + 1 - B2 / 5 * AaBb234 + 89 * YZ999 + (KA22 + 20) / 1");

        Assert.IsTrue(f1 == f2);
    }

    /// <summary>
    ///     Make sure the == Override Operator Method returns false when given
    ///     an object that is not a Formula
    /// </summary>
    [TestMethod]
    public void OverrideEqual_TestNotFormula_Invalid()
    {
        Formula f1 = new("1 + 1");
        Object f2 = new Object();

        Assert.IsFalse(f1.Equals(f2));
    }

    /// <summary>
    ///     Make sure the == Override Operator Method returnsfalse when given 
    ///     an object that is null
    /// </summary>
    [TestMethod]
    public void OverrideEqual_TestNull_Invalid()
    {
        Formula f1 = new("1 + 1");
        Formula f2 = null;

        Assert.IsFalse(f1.Equals(f2));
    }

    /// <summary>
    ///     Make sure the == Override Operator Method returns true for two Formula objects
    ///     that have the same reference
    /// </summary>
    [TestMethod]
    public void OverrideEqual_TestEqualReference_Valid()
    {
        Formula f1 = new("A1");
        Formula f2 = f1;

        Assert.IsTrue(f1 == f2);
    }

    /// <summary>
    ///     Make sure the == Override Operator Method returns false for two Formulas
    ///     that are slightly different
    /// </summary>
    [TestMethod]
    public void OverrideEqual_TestNotEqual_Invalid()
    {
        Formula f1 = new("(1 + 2)");
        Formula f2 = new("(1 - 3)");

        Assert.IsFalse(f1 == f2);
    }

    /// <summary>
    ///     Make sure the == Override Operator Method returns true for two Formulas
    ///     that are the same but in different order
    /// </summary>
    [TestMethod]
    public void OverrideEqual_TestSimilar_Invalid()
    {
        Formula f1 = new("1 + A1");
        Formula f2 = new("A1 + 1");

        Assert.IsFalse(f1 == f2);
    }

    /// --- Tests for != Overriding Operator (and Equals implicitly) ---

    /// <summary>
    ///     Make sure the != Override Operator Method returns true for two single token Formulas
    ///     that are different and have different references
    /// </summary>
    [TestMethod]
    public void OverrideNotEqual_TestSingleToken_Valid()
    {
        Formula f1 = new("A1");
        Formula f2 = new("B1");

        Assert.IsTrue(f1 != f2);
    }

    /// <summary>
    ///     Make sure the != Override Operator Method returns true for two small Formulas
    ///     that are slightly different
    /// </summary>
    [TestMethod]
    public void OverrideNotEqual_TestSmall_Valid()
    {
        Formula f1 = new("A1 + 5 / 45");
        Formula f2 = new("A1 + 5 / 46");

        Assert.IsTrue(f1 != f2);
    }

    /// <summary>
    ///     Make sure the != Override Operator Method returns true for two large Formulas
    ///     that are slightly different
    /// </summary>
    [TestMethod]
    public void OverrideNotEqual_TestLarge_Valid()
    {
        Formula f1 = new("A1 + 1 - B2 / 5 * AaBb234 + 89 * YZ999 + (KA22 + 20) / 1");
        Formula f2 = new("A1 + 1 - B2 / 5 * AaBb234 + 89 * YZ888 + (KA22 + 20) / 1");

        Assert.IsTrue(f1 != f2);
    }

    /// <summary>
    ///     Make sure the != Override Operator Method returns true when one Formula
    ///     is not a Formula reference
    /// </summary>
    [TestMethod]
    public void OverrideNotEqual_TestNotFormula_Invalid()
    {
        Formula f1 = new("1 + 1");
        Object f2 = new Object();

        Assert.IsFalse(f1.Equals(f2));
    }

    /// <summary>
    ///     Make sure the != Override Operator Method returns false for two Formulas
    ///     that have the same reference
    /// </summary>
    [TestMethod]
    public void OverrideNotEqual_TestSameReference_Valid()
    {
        Formula f1 = new("A1");
        Formula f2 = f1;

        Assert.IsFalse(f1 != f2);
    }

    /// <summary>
    ///     Make sure the != Override Operator Method returns true for two Formulas
    ///     that are not the same, but have the same var/nums in different ordering
    /// </summary>
    [TestMethod]
    public void OverrideNotEqual_TestSimilar_Valid()
    {
        Formula f1 = new("1 + A1");
        Formula f2 = new("A1 + 1");

        Assert.IsTrue(f1 != f2);
    }

    /// --- Tests for GetHashCode ---

    /// <summary>
    ///     Make sure the GetHashCode Method returns the same hashcode for two Formulas
    ///     with only a single token and that are equal
    /// </summary>
    [TestMethod]
    public void GetHashCode_TestSingle_Valid()
    {
        Formula f1 = new("A1");
        Formula f2 = new("A1");

        Assert.IsTrue(f1 == f2);
        Assert.IsTrue(f1.GetHashCode() == f2.GetHashCode());
    }

    /// <summary>
    ///     Make sure the GetHashCode Method returns the same hashcode for two small Formulas
    ///     that are equal
    /// </summary>
    [TestMethod]
    public void GetHashCode_TestSmall_Valid()
    {
        Formula f1 = new("(A1 + 20)");
        Formula f2 = new("(A1 + 20)");

        Assert.IsTrue(f1 == f2);
        Assert.IsTrue(f1.GetHashCode() == f2.GetHashCode());
    }

    /// <summary>
    ///     Make sure the GetHashCode Method returns the same hashcode for two large Formulas
    ///     that are equal
    /// </summary>
    [TestMethod]
    public void GetHashCode_TestLarge_Valid()
    {
        Formula f1 = new("A1 + 1 - B2 / 5 * AaBb234 + 89 * YZ999 + (KA22 + 20) / 1");
        Formula f2 = new("A1 + 1 - B2 / 5 * AaBb234 + 89 * YZ999 + (KA22 + 20) / 1");

        Assert.IsTrue(f1 == f2);
        Assert.IsTrue(f1.GetHashCode() == f2.GetHashCode());
    }

    /// <summary>
    ///     Make sure the GetHashCode Method returns different hashcodes for two Formulas
    ///     that similar but not equal
    /// </summary>
    [TestMethod]
    public void GetHashCode_TestSimilar_Invalid()
    {
        Formula f1 = new("(A1 + 20)");
        Formula f2 = new("(20 + A1)");

        Assert.IsTrue(f1 != f2);
        Assert.IsTrue(f1.GetHashCode() != f2.GetHashCode());
    }

    /// <summary>
    ///     Make sure the GetHashCode Method returns the same hashcode for two Formulas
    ///     that have the same reference
    /// </summary>
    [TestMethod]
    public void GetHashCode_TestSameReference_Valid()
    {
        Formula f1 = new("(A1 + 20)");
        Formula f2 = f1;

        Assert.IsTrue(f1 == f2);
        Assert.IsTrue(f1.GetHashCode() == f2.GetHashCode());
    }
}
