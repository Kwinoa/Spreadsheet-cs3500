namespace CS3500.DevelopmentTests;
using CS3500.DependencyGraph;
/// <summary>
/// This is a test class for DependencyGraphTest and is intended
/// to contain all DependencyGraphTest Unit Tests
/// </summary>
[TestClass]
public class DependencyGraphTests
{
    /// <summary>
    /// This test tests the AddDependency, RemoveDependency, GetDependents, and GetDependees methods by adding a large
    /// quantity of variables to the dictionary and by repeatedly adding/removing. It then compares the dictionary to the 
    /// actual result
    /// </summary>
    [TestMethod]
    [Timeout(2000)] // 2 second run time limit
    public void StressTest()
    {
        DependencyGraph dg = new();
        // A bunch of strings to use
        const int SIZE = 200;
        string[] letters = new string[SIZE];
        for (int i = 0; i < SIZE; i++)
        {
            letters[i] = string.Empty + ((char)('a' + i));
        }
        // The correct answers
        HashSet<string>[] dependents = new HashSet<string>[SIZE];
        HashSet<string>[] dependees = new HashSet<string>[SIZE];
        for (int i = 0; i < SIZE; i++)
        {
            dependents[i] = [];
            dependees[i] = [];
        }
        // Add a bunch of dependencies
        for (int i = 0; i < SIZE; i++)
        {
            for (int j = i + 1; j < SIZE; j++)
            {
                dg.AddDependency(letters[i], letters[j]);
                dependents[i].Add(letters[j]);
                dependees[j].Add(letters[i]);
            }
        }
        // Remove a bunch of dependencies
        for (int i = 0; i < SIZE; i++)
        {
            for (int j = i + 4; j < SIZE; j += 4)
            {
                dg.RemoveDependency(letters[i], letters[j]);
                dependents[i].Remove(letters[j]);
                dependees[j].Remove(letters[i]);
            }
        }
        // Add some back
        for (int i = 0; i < SIZE; i++)
        {
            for (int j = i + 1; j < SIZE; j += 2)
            {
                dg.AddDependency(letters[i], letters[j]);
                dependents[i].Add(letters[j]);
                dependees[j].Add(letters[i]);
            }
        }
        // Remove some more
        for (int i = 0; i < SIZE; i += 2)
        {
            for (int j = i + 3; j < SIZE; j += 3)
            {
                dg.RemoveDependency(letters[i], letters[j]);
                dependents[i].Remove(letters[j]);
                dependees[j].Remove(letters[i]);
            }
        }
        // Make sure everything is right
        for (int i = 0; i < SIZE; i++)
        {
            Assert.IsTrue(dependents[i].SetEquals(new
            HashSet<string>(dg.GetDependents(letters[i]))));
            Assert.IsTrue(dependees[i].SetEquals(new
            HashSet<string>(dg.GetDependees(letters[i]))));
        }
    }

    // --- Tests for Constructor ---

    /// <summary>
    ///     This test makes sure that the constructor starts off with no key value pairs
    /// </summary>
    [TestMethod]
    public void DependencyGraphConstructor_TestNormal_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        Assert.IsTrue(d.Size == 0);
    }

    // --- Tests for Size ---

    /// <summary>
    ///     This test makes sure that the Size method returns 0 for an empty graph
    /// </summary>
    [TestMethod]
    public void Size_TestEmpty_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        Assert.IsTrue(d.Size == 0);
    }

    /// <summary>
    ///     This test makes sure that the Size method returns 1 for a graph with a single item added
    /// </summary>
    [TestMethod]
    public void Size_TestSingle_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        d.AddDependency("A1", "B1");

        Assert.IsTrue(d.Size == 1);
    }

    /// <summary>
    ///     This test makes sure that the Size method returns 3 for a small graph with 3 items added
    /// </summary>
    [TestMethod]
    public void Size_TestSmall_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        d.AddDependency("A1", "B1");
        d.AddDependency("A1", "C1");
        d.AddDependency("C1", "B1");

        Assert.IsTrue(d.Size == 3);
    }

    /// <summary>
    ///     This test makes sure that the Size method returns 9 for a large graph with 9 items added
    /// </summary>
    [TestMethod]
    public void Size_TestLarge_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        d.AddDependency("A1", "B1");
        d.AddDependency("B1", "C1");
        d.AddDependency("C1", "D1");
        d.AddDependency("D1", "E1");
        d.AddDependency("E1", "F1");
        d.AddDependency("F1", "G1");
        d.AddDependency("G1", "H1");
        d.AddDependency("H1", "I1");
        d.AddDependency("I1", "J1");

        Assert.IsTrue(d.Size == 9);
    }

    /// <summary>
    ///     This test makes sure that the Size method returns 2 for a graph that had a pair removed
    /// </summary>
    [TestMethod]
    public void Size_TestRemove_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        d.AddDependency("A1", "B1");
        d.AddDependency("A1", "C1");
        d.AddDependency("C1", "B1");

        Assert.IsTrue(d.Size == 3);

        d.RemoveDependency("A1", "B1");

        Assert.IsTrue(d.Size == 2);
    }

    /// <summary>
    ///     This test makes sure that the Size method returns 5 for a graph that had 
    ///     dependents and dependees replaced
    /// </summary>
    [TestMethod]
    public void Size_TestReplace_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        d.AddDependency("A1", "B1");
        d.AddDependency("B1", "C1");
        d.AddDependency("C1", "D1");

        Assert.IsTrue(d.Size == 3);

        d.ReplaceDependents("A1", ["C1", "D1"]);
        d.ReplaceDependees("B1", ["D1"]);

        Assert.IsTrue(d.Size == 5);
    }

    /// --- Tests for HasDependents ---

    /// <summary>
    ///     This test makes sure that the HasDependents method returns false for a graph with no pairs
    /// </summary>
    [TestMethod]
    public void HasDependents_TestEmpty_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        Assert.IsFalse(d.HasDependents("A1"));
    }

    /// <summary>
    ///     This test makes sure that the HasDependents method returns true for a graph that 
    ///     has a dependent for "A1"
    /// </summary>
    [TestMethod]
    public void HasDependents_TestSingle_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        d.AddDependency("A1", "B1");

        Assert.IsTrue(d.HasDependents("A1"));
    }

    /// <summary>
    ///     This test makes sure that the HasDependents method returns true for a small graph that 
    ///     has dependents for "A1", "B1", and "C1"
    /// </summary>
    [TestMethod]
    public void HasDependents_TestSmall_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        d.AddDependency("A1", "B1");
        d.AddDependency("B1", "C1");
        d.AddDependency("C1", "D1");

        Assert.IsTrue(d.HasDependents("A1"));
        Assert.IsTrue(d.HasDependents("B1"));
        Assert.IsTrue(d.HasDependents("C1"));
    }

    /// <summary>
    ///     This test makes sure that the HasDependents method returns true for a graph that 
    ///     has dependents for "A1" through "I1"
    /// </summary>
    [TestMethod]
    public void HasDependents_TestLarge_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        d.AddDependency("A1", "B1");
        d.AddDependency("B1", "C1");
        d.AddDependency("C1", "D1");
        d.AddDependency("D1", "E1");
        d.AddDependency("E1", "F1");
        d.AddDependency("F1", "G1");
        d.AddDependency("G1", "H1");
        d.AddDependency("H1", "I1");
        d.AddDependency("I1", "J1");

        Assert.IsTrue(d.HasDependents("A1"));
        Assert.IsTrue(d.HasDependents("B1"));
        Assert.IsTrue(d.HasDependents("C1"));
        Assert.IsTrue(d.HasDependents("D1"));
        Assert.IsTrue(d.HasDependents("E1"));
        Assert.IsTrue(d.HasDependents("F1"));
        Assert.IsTrue(d.HasDependents("G1"));
        Assert.IsTrue(d.HasDependents("H1"));
        Assert.IsTrue(d.HasDependents("I1"));
    }

    /// <summary>
    ///     This test makes sure that the HasDependents method returns true for a graph that 
    ///     has multiple dependents for "A1"
    /// </summary>
    [TestMethod]
    public void HasDependents_TestDuplicates_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        d.AddDependency("A1", "B1");
        d.AddDependency("A1", "C1");
        d.AddDependency("A1", "D1");

        Assert.IsTrue(d.HasDependents("A1"));
    }

    /// <summary>
    ///     This test makes sure that the HasDependents method returns true for a graph that initially 
    ///     has no dependents, but has dependents after adding pairs
    /// </summary>
    [TestMethod]
    public void HasDependents_TestAdd_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        Assert.IsFalse(d.HasDependents("A1"));

        d.AddDependency("A1", "B1");
        d.AddDependency("B1", "C1");
        d.AddDependency("C1", "D1");

        Assert.IsTrue(d.HasDependents("A1"));
        Assert.IsTrue(d.HasDependents("B1"));
        Assert.IsTrue(d.HasDependents("C1"));
    }

    /// <summary>
    ///     This test makes sure that the HasDependents method returns true for a graph that has a dependent for "A1"
    ///     but false after the pair is removed
    /// </summary>
    [TestMethod]
    public void HasDependents_TestRemove_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        d.AddDependency("A1", "B1");
        d.AddDependency("B1", "C1");
        d.AddDependency("C1", "D1");

        Assert.IsTrue(d.HasDependents("A1"));

        d.RemoveDependency("A1", "B1");

        Assert.IsFalse(d.HasDependents("A1"));
    }

    /// <summary>
    ///     This test makes sure that the HasDependents method returns true for a graph that has a dependent for "A1",
    ///     and true again once the dependents are replaced
    /// </summary>
    [TestMethod]
    public void HasDependents_TestReplaceDependent_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        d.AddDependency("A1", "B1");
        d.AddDependency("B1", "C1");
        d.AddDependency("C1", "D1");

        Assert.IsTrue(d.HasDependents("A1"));

        d.ReplaceDependents("A1", ["E1", "F1"]);

        Assert.IsTrue(d.HasDependents("A1"));
    }

    /// <summary>
    ///     This test makes sure that the HasDependents method returns true for a graph that has a dependent for "A1",
    ///     but false once the "A1" is replaced for "E1" and "F1"
    /// </summary>
    [TestMethod]
    public void HasDependents_TestReplaceDependee_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        d.AddDependency("A1", "B1");
        d.AddDependency("B1", "C1");
        d.AddDependency("C1", "D1");

        Assert.IsTrue(d.HasDependents("A1"));

        d.ReplaceDependees("B1", ["E1", "F1"]);

        Assert.IsFalse(d.HasDependents("A1"));
        Assert.IsTrue(d.HasDependents("E1"));
        Assert.IsTrue(d.HasDependents("F1"));
    }

    /// --- Tests for HasDependees ---
  
    /// <summary>
    ///     This test makes sure that the HasDependees method returns false for a graph that has no pairs
    /// </summary>
    [TestMethod]
    public void HasDependees_TestEmpty_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        Assert.IsFalse(d.HasDependees("A1"));
    }

    /// <summary>
    ///     This test makes sure that the HasDependees method returns true for a graph that 
    ///     has a dependee for "B1"
    /// </summary>
    [TestMethod]
    public void HasDependees_TestSingle_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        d.AddDependency("A1", "B1");

        Assert.IsTrue(d.HasDependees("B1"));
    }

    /// <summary>
    ///     This test makes sure that the HasDependees method returns true for a small graph that 
    ///     has dependees for "B1", "C1", and "F1"
    /// </summary>
    [TestMethod]
    public void HasDependees_TestSmall_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        d.AddDependency("A1", "B1");
        d.AddDependency("B1", "C1");
        d.AddDependency("C1", "D1");

        Assert.IsTrue(d.HasDependees("B1"));
        Assert.IsTrue(d.HasDependees("C1"));
        Assert.IsTrue(d.HasDependees("D1"));
    }

    /// <summary>
    ///     This test makes sure that the HasDependees method returns true for a largegraph that 
    ///     has a dependee for "B1" through "J1"
    /// </summary>
    [TestMethod]
    public void HasDependees_TestLarge_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        d.AddDependency("A1", "B1");
        d.AddDependency("B1", "C1");
        d.AddDependency("C1", "D1");
        d.AddDependency("D1", "E1");
        d.AddDependency("E1", "F1");
        d.AddDependency("F1", "G1");
        d.AddDependency("G1", "H1");
        d.AddDependency("H1", "I1");
        d.AddDependency("I1", "J1");

        Assert.IsTrue(d.HasDependees("B1"));
        Assert.IsTrue(d.HasDependees("C1"));
        Assert.IsTrue(d.HasDependees("D1"));
        Assert.IsTrue(d.HasDependees("E1"));
        Assert.IsTrue(d.HasDependees("F1"));
        Assert.IsTrue(d.HasDependees("G1"));
        Assert.IsTrue(d.HasDependees("H1"));
        Assert.IsTrue(d.HasDependees("I1"));
        Assert.IsTrue(d.HasDependees("J1"));
    }

    /// <summary>
    ///     This test makes sure that the HasDependees method returns true for a graph that 
    ///     has multiple dependees for "B1"
    /// </summary>
    [TestMethod]
    public void HasDependees_TestMultiple_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        d.AddDependency("A1", "B1");
        d.AddDependency("B1", "B1");
        d.AddDependency("C1", "B1");

        Assert.IsTrue(d.HasDependees("B1"));
    }

    /// <summary>
    ///     This test makes sure that the HasDependees method returns true for a graph that 
    ///     initially had no pairs, but true once pairs are added
    /// </summary>
    [TestMethod]
    public void HasDependees_TestAdd_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        Assert.IsFalse(d.HasDependees("B1"));

        d.AddDependency("A1", "B1");
        d.AddDependency("B1", "C1");
        d.AddDependency("C1", "D1");

        Assert.IsTrue(d.HasDependees("B1"));
        Assert.IsTrue(d.HasDependees("C1"));
        Assert.IsTrue(d.HasDependees("D1"));
    }

    /// <summary>
    ///     This test makes sure that the HasDependees method returns true for a graph that 
    ///     has a dependee for "B1", but false once that pair is removed
    /// </summary>
    [TestMethod]
    public void HasDependees_TestRemove_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        d.AddDependency("A1", "B1");
        d.AddDependency("B1", "C1");
        d.AddDependency("C1", "D1");

        Assert.IsTrue(d.HasDependees("B1"));

        d.RemoveDependency("A1", "B1");

        Assert.IsFalse(d.HasDependees("B1"));
    }

    /// <summary>
    ///     This test makes sure that the HasDependees method returns true for a graph that 
    ///     has a dependee for "B1", but false once the pair is replaced
    /// </summary>
    [TestMethod]
    public void HasDependees_TestReplaceDependent_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        d.AddDependency("A1", "B1");
        d.AddDependency("B1", "C1");
        d.AddDependency("C1", "D1");

        Assert.IsTrue(d.HasDependees("B1"));

        d.ReplaceDependents("A1", ["E1", "F1"]);

        Assert.IsFalse(d.HasDependees("B1"));
    }

    /// <summary>
    ///     This test makes sure that the HasDependees method returns true for a graph that 
    ///     has a dependee for "B1", and true again after "B1" dependees are replaced
    /// </summary>
    [TestMethod]
    public void HasDependees_TestReplaceDependee_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        d.AddDependency("A1", "B1");
        d.AddDependency("B1", "C1");
        d.AddDependency("C1", "D1");

        Assert.IsTrue(d.HasDependees("B1"));

        d.ReplaceDependees("B1", ["E1", "F1"]);

        Assert.IsTrue(d.HasDependees("B1"));
    }

    /// --- Tests for GetDpenedents ---

    /// <summary>
    ///     This test makes sure that the GetDependents method returns an empty dependents hashset for
    ///     a graph with no pairs
    /// </summary>
    [TestMethod]
    public void GetDepenedents_TestEmpty_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        Assert.IsTrue(new HashSet<string>().SetEquals(d.GetDependents("A1")));
    }

    /// <summary>
    ///     This test makes sure that the GetDependents method returns the right dependent hashset for
    ///     a graph with one pair
    /// </summary>
    [TestMethod]
    public void GetDepenedents_TestSingle_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        d.AddDependency("A1", "B1");

        Assert.IsTrue(new HashSet<string> { "B1" }.SetEquals(d.GetDependents("A1")));
    }

    /// <summary>
    ///     This test makes sure that the GetDependents method returns the right dependent hashset for
    ///     a small graph with dependees "A1", "B1", and "C1"
    /// </summary>
    [TestMethod]
    public void GetDepenedents_TestSmall_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        d.AddDependency("A1", "B1");
        d.AddDependency("B1", "C1");
        d.AddDependency("C1", "D1");

        Assert.IsTrue(new HashSet<string> { "B1" }.SetEquals(d.GetDependents("A1")));
        Assert.IsTrue(new HashSet<string> { "C1" }.SetEquals(d.GetDependents("B1")));
        Assert.IsTrue(new HashSet<string> { "D1" }.SetEquals(d.GetDependents("C1")));
    }

    /// <summary>
    ///     This test makes sure that the GetDependents method returns the right dependent hashset for
    ///     a large graph with dependees "A1" through "I1"
    /// </summary>
    [TestMethod]
    public void GetDepenedents_TestLarge_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        d.AddDependency("A1", "B1");
        d.AddDependency("B1", "C1");
        d.AddDependency("C1", "D1");
        d.AddDependency("D1", "E1");
        d.AddDependency("E1", "F1");
        d.AddDependency("F1", "G1");
        d.AddDependency("G1", "H1");
        d.AddDependency("H1", "I1");
        d.AddDependency("I1", "J1");

        Assert.IsTrue(new HashSet<string> { "B1" }.SetEquals(d.GetDependents("A1")));
        Assert.IsTrue(new HashSet<string> { "C1" }.SetEquals(d.GetDependents("B1")));
        Assert.IsTrue(new HashSet<string> { "D1" }.SetEquals(d.GetDependents("C1")));
        Assert.IsTrue(new HashSet<string> { "E1" }.SetEquals(d.GetDependents("D1")));
        Assert.IsTrue(new HashSet<string> { "F1" }.SetEquals(d.GetDependents("E1")));
        Assert.IsTrue(new HashSet<string> { "G1" }.SetEquals(d.GetDependents("F1")));
        Assert.IsTrue(new HashSet<string> { "H1" }.SetEquals(d.GetDependents("G1")));
        Assert.IsTrue(new HashSet<string> { "I1" }.SetEquals(d.GetDependents("H1")));
        Assert.IsTrue(new HashSet<string> { "J1" }.SetEquals(d.GetDependents("I1")));
    }

    /// <summary>
    ///     This test makes sure that the GetDependents method returns the right dependent hashset for
    ///     a graph where "A1" has multiple dependents
    /// </summary>
    [TestMethod]
    public void GetDepenedents_TestMultiple_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        d.AddDependency("A1", "B1");
        d.AddDependency("A1", "C1");
        d.AddDependency("A1", "D1");

        Assert.IsTrue(new HashSet<string> { "B1", "C1", "D1" }.SetEquals(d.GetDependents("A1")));
    }

    /// <summary>
    ///     This test makes sure that the GetDependents method returns the right dependent hashset for
    ///     a graph with duplicate pairs added
    /// </summary>
    [TestMethod]
    public void GetDepenedents_TestDuplicates_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        d.AddDependency("A1", "B1");
        d.AddDependency("A1", "B1");
        d.AddDependency("A1", "B1");

        Assert.IsTrue(new HashSet<string> { "B1" }.SetEquals(d.GetDependents("A1")));
        Assert.IsTrue(d.Size == 1);
    }

    /// <summary>
    ///     This test makes sure that the GetDependents method returns the right dependent hashset for
    ///     a graph with initially no pairs for "A1", then with 3 pairs added
    /// </summary>
    [TestMethod]
    public void GetDepenedents_TestAdd_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        Assert.IsTrue(new HashSet<string>().SetEquals(d.GetDependents("A1")));

        d.AddDependency("A1", "B1");
        d.AddDependency("B1", "C1");
        d.AddDependency("C1", "D1");

        Assert.IsTrue(new HashSet<string> { "B1" }.SetEquals(d.GetDependents("A1")));
    }

    /// <summary>
    ///     This test makes sure that the GetDependents method returns the right dependent hashset for
    ///     a graph with one pair for "A1", and then an empty hashset once "A1" dependent is removed
    /// </summary>
    [TestMethod]
    public void GetDepenedents_TestRemove_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        d.AddDependency("A1", "B1");
        d.AddDependency("B1", "C1");
        d.AddDependency("C1", "D1");

        Assert.IsTrue(new HashSet<string> { "B1" }.SetEquals(d.GetDependents("A1")));

        d.RemoveDependency("A1", "B1");

        Assert.IsFalse(new HashSet<string> { "B1" }.SetEquals(d.GetDependents("A1")));
        Assert.IsTrue(new HashSet<string>().SetEquals(d.GetDependents("A1")));

    }

    /// <summary>
    ///     This test makes sure that the GetDependents method returns the right dependent hashset for
    ///     "A1", and then a dependent hashset with multiple items once "A1" dependents are replaced
    /// </summary>
    [TestMethod]
    public void GetDepenedents_TestReplaceDependent_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        d.AddDependency("A1", "B1");
        d.AddDependency("B1", "C1");
        d.AddDependency("C1", "D1");

        Assert.IsTrue(new HashSet<string> { "B1" }.SetEquals(d.GetDependents("A1")));

        d.ReplaceDependents("A1", ["E1", "F1"]);

        Assert.IsTrue(new HashSet<string> { "E1", "F1" }.SetEquals(d.GetDependents("A1")));
    }

    /// <summary>
    ///     This test makes sure that the GetDependents method returns the right dependent hashset for
    ///     a graph where "B1" dependees are replaced
    /// </summary>
    [TestMethod]
    public void GetDepenedents_TestReplaceDependee_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        d.AddDependency("A1", "B1");
        d.AddDependency("B1", "C1");
        d.AddDependency("C1", "D1");

        Assert.IsTrue(new HashSet<string> { "B1" }.SetEquals(d.GetDependents("A1")));

        d.ReplaceDependees("B1", ["E1", "F1"]);

        Assert.IsTrue(new HashSet<string>().SetEquals(d.GetDependents("A1")));
        Assert.IsTrue(new HashSet<string> { "B1" }.SetEquals(d.GetDependents("E1")));
        Assert.IsTrue(new HashSet<string> { "B1" }.SetEquals(d.GetDependents("F1")));
    }

    /// --- Tests for GetDependees ---

    /// <summary>
    ///     This test makes sure that the GetDependees method returns a empty dependee hashset for
    ///     a graph with no pairs
    /// </summary>
    [TestMethod]
    public void GetDependees_TestEmpty_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        Assert.IsTrue(new HashSet<string>().SetEquals(d.GetDependees("A1")));
    }

    /// <summary>
    ///     This test makes sure that the GetDependees method returns the right dependee hashset for
    ///     a graph with one pair
    /// </summary>
    [TestMethod]
    public void GetDependees_TestSingle_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        d.AddDependency("A1", "B1");

        Assert.IsTrue(new HashSet<string> { "B1" }.SetEquals(d.GetDependents("A1")));
    }

    /// <summary>
    ///     This test makes sure that the GetDependees method returns the right dependee hashset for
    ///     a small graph with dependees for "B1", "C1", "D1"
    /// </summary>
    [TestMethod]
    public void GetDependees_TestSmall_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        d.AddDependency("A1", "B1");
        d.AddDependency("B1", "C1");
        d.AddDependency("C1", "D1");

        Assert.IsTrue(new HashSet<string> { "A1" }.SetEquals(d.GetDependees("B1")));
        Assert.IsTrue(new HashSet<string> { "B1" }.SetEquals(d.GetDependees("C1")));
        Assert.IsTrue(new HashSet<string> { "C1" }.SetEquals(d.GetDependees("D1")));
    }

    /// <summary>
    ///     This test makes sure that the GetDependees method returns the right dependee hashset for
    ///     a graph with dependees for "B1" through "J1"
    /// </summary>
    [TestMethod]
    public void GetDependees_TestLarge_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        d.AddDependency("A1", "B1");
        d.AddDependency("B1", "C1");
        d.AddDependency("C1", "D1");
        d.AddDependency("D1", "E1");
        d.AddDependency("E1", "F1");
        d.AddDependency("F1", "G1");
        d.AddDependency("G1", "H1");
        d.AddDependency("H1", "I1");
        d.AddDependency("I1", "J1");

        Assert.IsTrue(new HashSet<string> { "A1" }.SetEquals(d.GetDependees("B1")));
        Assert.IsTrue(new HashSet<string> { "B1" }.SetEquals(d.GetDependees("C1")));
        Assert.IsTrue(new HashSet<string> { "C1" }.SetEquals(d.GetDependees("D1")));
        Assert.IsTrue(new HashSet<string> { "D1" }.SetEquals(d.GetDependees("E1")));
        Assert.IsTrue(new HashSet<string> { "E1" }.SetEquals(d.GetDependees("F1")));
        Assert.IsTrue(new HashSet<string> { "F1" }.SetEquals(d.GetDependees("G1")));
        Assert.IsTrue(new HashSet<string> { "G1" }.SetEquals(d.GetDependees("H1")));
        Assert.IsTrue(new HashSet<string> { "H1" }.SetEquals(d.GetDependees("I1")));
        Assert.IsTrue(new HashSet<string> { "I1" }.SetEquals(d.GetDependees("J1")));
    }

    /// <summary>
    ///     This test makes sure that the GetDependees method returns the right dependee hashset for
    ///     a graph with multiple dependees for "B1"
    /// </summary>
    [TestMethod]
    public void GetDependees_TestMultiple_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        d.AddDependency("A1", "B1");
        d.AddDependency("B1", "B1");
        d.AddDependency("C1", "B1");

        Assert.IsTrue(new HashSet<string> { "A1", "B1", "C1" }.SetEquals(d.GetDependees("B1")));
    }

    /// <summary>
    ///     This test makes sure that the GetDependees method returns the right dependee hashset for
    ///     a graph with duplicate pairs
    /// </summary>
    [TestMethod]
    public void GetDependees_TestDuplicates_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        d.AddDependency("A1", "B1");
        d.AddDependency("A1", "B1");
        d.AddDependency("A1", "B1");

        Assert.IsTrue(new HashSet<string> { "A1" }.SetEquals(d.GetDependees("B1")));
    }

    /// <summary>
    ///     This test makes sure that the GetDependees method returns the right dependee hashset for
    ///     a graph with initially no pairs, then a graph with pairs added 
    /// </summary>
    [TestMethod]
    public void GetDependees_TestAdd_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        Assert.IsTrue(new HashSet<string>().SetEquals(d.GetDependees("B1")));

        d.AddDependency("A1", "B1");
        d.AddDependency("B1", "C1");
        d.AddDependency("C1", "D1");

        Assert.IsTrue(new HashSet<string> { "A1" }.SetEquals(d.GetDependees("B1")));
        Assert.IsTrue(new HashSet<string> { "B1" }.SetEquals(d.GetDependees("C1")));
        Assert.IsTrue(new HashSet<string> { "C1" }.SetEquals(d.GetDependees("D1")));
    }

    /// <summary>
    ///     This test makes sure that the GetDependees method returns the right dependee hashset for
    ///     a graph with a pair that was removed
    /// </summary>
    [TestMethod]
    public void GetDepenedees_TestRemove_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        d.AddDependency("A1", "B1");
        d.AddDependency("B1", "C1");
        d.AddDependency("C1", "D1");

        Assert.IsTrue(new HashSet<string> { "A1" }.SetEquals(d.GetDependees("B1")));

        d.RemoveDependency("A1", "B1");

        Assert.IsFalse(new HashSet<string> { "A1" }.SetEquals(d.GetDependees("B1")));
        Assert.IsTrue(new HashSet<string>().SetEquals(d.GetDependees("B1")));

    }

    /// <summary>
    ///     This test makes sure that the GetDependents method returns the right dependee hashset for
    ///     a graph with dependents of "A1" that were replaced
    /// </summary>
    [TestMethod]
    public void GetDepenedees_TestReplaceDependent_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        d.AddDependency("A1", "B1");
        d.AddDependency("B1", "C1");
        d.AddDependency("C1", "D1");

        Assert.IsTrue(new HashSet<string> { "A1" }.SetEquals(d.GetDependees("B1")));

        d.ReplaceDependents("A1", ["E1", "F1"]);

        Assert.IsTrue(new HashSet<string>().SetEquals(d.GetDependees("B1")));
        Assert.IsTrue(new HashSet<string> { "A1" }.SetEquals(d.GetDependees("E1")));
        Assert.IsTrue(new HashSet<string> { "A1" }.SetEquals(d.GetDependees("F1")));
    }

    /// <summary>
    ///     This test makes sure that the GetDependees method returns the right dependee hashset for
    ///     a graph with dependees of "B1" that were replaced
    /// </summary>
    [TestMethod]
    public void GetDepenedees_TestReplaceDependee_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        d.AddDependency("A1", "B1");
        d.AddDependency("B1", "C1");
        d.AddDependency("C1", "D1");

        Assert.IsTrue(new HashSet<string> { "A1" }.SetEquals(d.GetDependees("B1")));

        d.ReplaceDependees("B1", ["E1", "F1"]);

        Assert.IsFalse(new HashSet<string> { "A1" }.SetEquals(d.GetDependees("B1")));
        Assert.IsTrue(new HashSet<string> { "E1", "F1" }.SetEquals(d.GetDependees("B1")));
    }

    /// --- Tests for AddDependency ---

    /// <summary>
    ///     This test makes sure that the AddDependency method correctly adds a single pair and increments size
    /// </summary>
    [TestMethod]
    public void AddDependency_TestSingle_Valid()
    {
        DependencyGraph d = new DependencyGraph();
        Assert.IsFalse(d.HasDependents("A1"));
        d.AddDependency("A1", "B1");
        Assert.IsTrue(d.HasDependents("A1"));
        Assert.IsTrue(d.HasDependees("B1"));
        Assert.IsTrue(d.Size == 1);
    }

    /// <summary>
    ///     This test makes sure that the AddDependency method correctly adds three items to a graph
    /// </summary>
    [TestMethod]
    public void AddDependency_TestSmall_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        d.AddDependency("A1", "B1");
        d.AddDependency("B1", "C1");
        d.AddDependency("C1", "D1");

        Assert.IsTrue(d.HasDependents("A1"));
        Assert.IsTrue(d.HasDependees("B1"));
        Assert.IsTrue(d.HasDependents("B1"));
        Assert.IsTrue(d.HasDependees("C1"));
        Assert.IsTrue(d.HasDependents("C1"));
        Assert.IsTrue(d.HasDependees("D1"));
        Assert.IsTrue(d.Size == 3);
    }

    /// <summary>
    ///     This test makes sure that the AddDependency method correctly adds seven items to a graph
    /// </summary>
    [TestMethod]
    public void AddDependency_TestLarge_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        d.AddDependency("A1", "B1");
        d.AddDependency("B1", "C1");
        d.AddDependency("C1", "D1");
        d.AddDependency("D1", "E1");
        d.AddDependency("E1", "F1");
        d.AddDependency("F1", "G1");
        d.AddDependency("G1", "H1");

        Assert.IsTrue(new HashSet<string> { "B1" }.SetEquals(d.GetDependents("A1")));
        Assert.IsTrue(new HashSet<string> { "C1" }.SetEquals(d.GetDependents("B1")));
        Assert.IsTrue(new HashSet<string> { "D1" }.SetEquals(d.GetDependents("C1")));
        Assert.IsTrue(new HashSet<string> { "E1" }.SetEquals(d.GetDependents("D1")));
        Assert.IsTrue(new HashSet<string> { "F1" }.SetEquals(d.GetDependents("E1")));
        Assert.IsTrue(new HashSet<string> { "G1" }.SetEquals(d.GetDependents("F1")));
        Assert.IsTrue(new HashSet<string> { "H1" }.SetEquals(d.GetDependents("G1")));
        Assert.IsTrue(d.Size == 7);
    }

    /// <summary>
    ///     This test makes sure that the AddDependency method correctly adds pairs with the same dependee
    ///     to a graph
    /// </summary>
    [TestMethod]
    public void AddDependency_TestMultipleDependents_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        d.AddDependency("A1", "B1");
        d.AddDependency("A1", "C1");
        d.AddDependency("A1", "D1");

        Assert.IsTrue(new HashSet<string> { "B1", "C1", "D1" }.SetEquals(d.GetDependents("A1")));
    }

    /// <summary>
    ///     This test makes sure that the AddDependency method correctly adds pairs with the same dependent
    ///     to a graph
    /// </summary>
    [TestMethod]
    public void AddDependency_TestMultipleDependees_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        d.AddDependency("A1", "B1");
        d.AddDependency("B1", "B1");
        d.AddDependency("C1", "B1");

        Assert.IsTrue(new HashSet<string> { "A1", "B1", "C1" }.SetEquals(d.GetDependees("B1")));
    }

    /// <summary>
    ///     This test makes sure that the AddDependency method correctly adds duplicate items to a graph
    /// </summary>
    [TestMethod]
    public void AddDependency_TestDuplicates_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        d.AddDependency("A1", "B1");
        d.AddDependency("A1", "B1");
        d.AddDependency("A1", "B1");
        d.AddDependency("A1", "C1");

        Assert.IsTrue(new HashSet<string> { "B1", "C1" }.SetEquals(d.GetDependents("A1")));
        Assert.IsTrue(d.Size == 2);
    }

    /// <summary>
    ///     This test makes sure that the AddDependency method correctly add a pair with
    ///     a dependee and dependent that already exist
    /// </summary>
    [TestMethod]
    public void AddDependency_TestAlreadyExists_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        d.AddDependency("A1", "B1");
        d.AddDependency("B1", "C1");
        d.AddDependency("C1", "D1");

        Assert.IsTrue(d.Size == 3);

        d.AddDependency("B1", "D1");

        Assert.IsTrue(new HashSet<string> { "C1", "D1" }.SetEquals(d.GetDependents("B1")));
        Assert.IsTrue(d.Size == 4);
    }

    /// <summary>
    ///     This test makes sure that the AddDependency method correctly adds a pair with same
    ///     dependee and dependent to a graph
    /// </summary>
    [TestMethod]
    public void AddDependency_TestAddSame_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        d.AddDependency("A1", "A1");

        Assert.IsTrue(new HashSet<string> { "A1" }.SetEquals(d.GetDependents("A1")));
        Assert.IsTrue(new HashSet<string> { "A1" }.SetEquals(d.GetDependees("A1")));
    }

    /// --- Tests for RemoveDependency ---

    /// <summary>
    ///     This test makes sure that the RemoveDependency method does nothing when removing a pair
    ///     that doesn't exist
    /// </summary>
    [TestMethod]
    public void RemoveDependency_TestRemoveEmpty_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        d.RemoveDependency("A1", "B1");

        Assert.IsFalse(d.HasDependents("A1"));
        Assert.IsTrue(d.Size == 0);
    }

    /// <summary>
    ///     This test makes sure that the RemoveDependency method correctly removes a single 
    ///     pair from the graph
    /// </summary>
    [TestMethod]
    public void RemoveDependency_TestSingle_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        d.AddDependency("A1", "B1");

        Assert.IsTrue(d.HasDependents("A1"));
        Assert.IsTrue(d.HasDependees("B1"));

        d.RemoveDependency("A1", "B1");

        Assert.IsFalse(d.HasDependents("A1"));
        Assert.IsFalse(d.HasDependees("B1"));
        Assert.IsTrue(d.Size == 0);
    }

    /// <summary>
    ///     This test makes sure that the RemoveDependency method correctly removes a pair
    ///     from a small graph
    /// </summary>
    [TestMethod]
    public void RemoveDependency_TestSmall_Valid()
    {
        DependencyGraph d = new DependencyGraph();
        d.AddDependency("A1", "B1");
        d.AddDependency("B1", "C1");
        d.AddDependency("C1", "D1");

        d.RemoveDependency("A1", "B1");

        Assert.IsFalse(d.HasDependents("A1"));
        Assert.IsFalse(d.HasDependees("B1"));
        Assert.IsTrue(d.Size == 2);
    }

    /// <summary>
    ///     This test makes sure that the RemoveDependency method correctly removes two pairs
    ///     from a large graph
    /// </summary>
    [TestMethod]
    public void RemoveDependency_TestLarge_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        d.AddDependency("A1", "B1");
        d.AddDependency("B1", "C1");
        d.AddDependency("C1", "D1");
        d.AddDependency("D1", "E1");
        d.AddDependency("E1", "F1");
        d.AddDependency("F1", "G1");
        d.AddDependency("G1", "H1");

        d.RemoveDependency("A1", "B1");
        d.RemoveDependency("G1", "H1");

        Assert.IsFalse(d.HasDependents("A1"));
        Assert.IsFalse(d.HasDependents("G1"));
        Assert.IsTrue(d.Size == 5);
    }

    /// <summary>
    ///     This test makes sure that the RemoveDependency method correctly removes the same
    ///     pair twice from a graph, doing nothing when removing the pair a second time
    /// </summary>
    [TestMethod]
    public void RemoveDependency_TestRemoveSame_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        d.AddDependency("A1", "B1");
        d.AddDependency("B1", "C1");
        d.AddDependency("C1", "D1");

        d.RemoveDependency("A1", "B1");
        d.RemoveDependency("A1", "B1");

        Assert.IsFalse(d.HasDependents("A1"));
        Assert.IsTrue(d.Size == 2);
    }

    /// <summary>
    ///     This test makes sure that the RemoveDependency method that correctly does nothing when
    ///     removing a nonexistent pair from a graph
    /// </summary>
    [TestMethod]
    public void RemoveDependency_TestRemoveNonExisting_Valid()
    {
        DependencyGraph d = new DependencyGraph();
        d.AddDependency("A1", "B1");
        d.AddDependency("B1", "C1");
        d.AddDependency("C1", "D1");

        d.RemoveDependency("D1", "E1");

        Assert.IsTrue(d.Size == 3);
    }

    /// --- Tests for ReplaceDependents ---

    /// <summary>
    ///     This test makes sure that the ReplaceDependents method correctly replaces a nonexistent
    ///     dependent from a empty graph with a new pair
    /// </summary>
    [TestMethod]
    public void ReplaceDependents_TestEmpty_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        d.ReplaceDependents("A1", ["B1"]);

        Assert.IsTrue(new HashSet<string> { "B1" }.SetEquals(d.GetDependents("A1")));
        Assert.IsTrue(d.Size == 1);
    }

    /// <summary>
    ///     This test makes sure that the ReplaceDependents method correctly replaces single pair with
    ///     two pairs where "A1" is the dependee
    /// </summary>
    [TestMethod]
    public void ReplaceDependents_TestSingle_Valid()
    {
        DependencyGraph d = new DependencyGraph();
        d.AddDependency("A1", "B1");

        d.ReplaceDependents("A1", ["C1", "D1"]);

        Assert.IsTrue(new HashSet<string> { "C1", "D1" }.SetEquals(d.GetDependents("A1")));
        Assert.IsTrue(d.Size == 2);
    }

    /// <summary>
    ///     This test makes sure that the ReplaceDependents method correctly replaces multiple pairs with
    ///     for a small graph, adding one to the size
    /// </summary>
    [TestMethod]
    public void ReplaceDependents_TestSmall_Valid()
    {
        DependencyGraph d = new DependencyGraph();
        d.AddDependency("A1", "B1");
        d.AddDependency("B1", "C1");
        d.AddDependency("C1", "D1");

        d.ReplaceDependents("A1", ["D1", "E1"]);
        d.ReplaceDependents("B1", ["F1"]);
        d.ReplaceDependents("C1", ["G1"]);

        Assert.IsTrue(new HashSet<string> { "D1", "E1" }.SetEquals(d.GetDependents("A1")));
        Assert.IsTrue(new HashSet<string> { "F1" }.SetEquals(d.GetDependents("B1")));
        Assert.IsTrue(new HashSet<string> { "G1" }.SetEquals(d.GetDependents("C1")));
        Assert.IsTrue(d.Size == 4);
    }

    /// <summary>
    ///     This test makes sure that the ReplaceDependents method correctly replaces multiple pairs with
    ///     for a large graph
    /// </summary>
    [TestMethod]
    public void ReplaceDependents_TestLarge_Valid()
    {
        DependencyGraph d = new DependencyGraph();
        d.AddDependency("A1", "B1");
        d.AddDependency("B1", "C1");
        d.AddDependency("C1", "D1");
        d.AddDependency("D1", "E1");
        d.AddDependency("E1", "F1");
        d.AddDependency("F1", "G1");
        d.AddDependency("G1", "H1");
        d.AddDependency("H1", "I1");

        d.ReplaceDependents("A1", ["C1", "F1"]);
        d.ReplaceDependents("E1", ["K1", "T1"]);
        d.ReplaceDependents("H1", ["A1"]);

        Assert.IsTrue(new HashSet<string> { "C1", "F1" }.SetEquals(d.GetDependents("A1")));
        Assert.IsTrue(new HashSet<string> { "K1", "T1" }.SetEquals(d.GetDependents("E1")));
        Assert.IsTrue(new HashSet<string> { "A1" }.SetEquals(d.GetDependents("H1")));
        Assert.IsTrue(d.Size == 10);
    }

    /// <summary>
    ///     This test makes sure that the ReplaceDependents method correctly replaces a pair with
    ///     the same dependee and dependent, which does nothing
    /// </summary>
    [TestMethod]
    public void ReplaceDependents_TestReplaceExisting_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        d.AddDependency("A1", "B1");
        d.AddDependency("B1", "C1");
        d.AddDependency("C1", "D1");

        d.ReplaceDependents("A1", ["B1"]);

        Assert.IsTrue(new HashSet<string> { "B1" }.SetEquals(d.GetDependents("A1")));
        Assert.IsTrue(d.Size == 3);
    }

    /// <summary>
    ///     This test makes sure that the ReplaceDependents method correctly replaces a pair with another pair
    ///     with the same variable for the dependent and dependees
    /// </summary>
    [TestMethod]
    public void ReplaceDependents_TestReplaceSame_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        d.AddDependency("A1", "B1");
        d.AddDependency("B1", "C1");
        d.AddDependency("C1", "D1");

        d.ReplaceDependents("B1", ["B1"]);

        Assert.IsTrue(new HashSet<string> { "B1" }.SetEquals(d.GetDependents("B1")));
        Assert.IsTrue(d.Size == 3);
    }

    /// <summary>
    ///     This test makes sure that the ReplaceDependents method correctly replaces a pair with
    ///     multiple pairs where "A1" is the dependee
    /// </summary>
    [TestMethod]
    public void ReplaceDependents_TestLargeList_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        d.AddDependency("A1", "B1");
        d.AddDependency("B1", "C1");
        d.AddDependency("C1", "D1");

        d.ReplaceDependents("A1", ["B1", "C1", "D1", "E1", "F1", "G1"]);

        Assert.IsTrue(new HashSet<string> { "B1", "C1", "D1", "E1", "F1", "G1" }.SetEquals(d.GetDependents("A1")));
        Assert.IsTrue(d.Size == 8);
    }

    /// <summary>
    ///     This test makes sure that the ReplaceDependents method correctly replaces multiple pairs with dependee "A1" 
    ///     with less pairs
    /// </summary>
    [TestMethod]
    public void ReplaceDependents_TestLessDependents_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        d.AddDependency("A1", "B1");
        d.AddDependency("A1", "C1");
        d.AddDependency("A1", "D1");
        d.AddDependency("B1", "E1");
        d.AddDependency("C1", "F1");

        d.ReplaceDependents("A1", ["G1"]);

        Assert.IsTrue(new HashSet<string> { "G1" }.SetEquals(d.GetDependents("A1")));
        Assert.IsTrue(d.Size == 3);
    }

    /// --- Tests for ReplaceDependees ---

    /// <summary>
    ///     This test makes sure that the ReplaceDependees method correctly replaces a nonexistent pair
    ///     for a new one
    /// </summary>
    [TestMethod]
    public void ReplaceDependees_TestEmpty_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        d.ReplaceDependees("B1", ["A1"]);

        Assert.IsTrue(new HashSet<string> { "B1" }.SetEquals(d.GetDependents("A1")));
        Assert.IsTrue(d.Size == 1);
    }

    /// <summary>
    ///     This test makes sure that the ReplaceDependees method correctly replaces an existing pair 
    ///     and adds two new ones
    /// </summary>
    [TestMethod]
    public void ReplaceDependees_TestSingle_Valid()
    {
        DependencyGraph d = new DependencyGraph();
        d.AddDependency("A1", "B1");

        d.ReplaceDependees("B1", ["C1", "D1"]);

        Assert.IsTrue(new HashSet<string> { "C1", "D1" }.SetEquals(d.GetDependees("B1")));
        Assert.IsTrue(d.Size == 2);
    }

    /// <summary>
    ///     This test makes sure that the ReplaceDependees method correctly replaces multiple dependees
    ///     for a small graph
    /// </summary>
    [TestMethod]
    public void ReplaceDependees_TestSmall_Valid()
    {
        DependencyGraph d = new DependencyGraph();
        d.AddDependency("A1", "B1");
        d.AddDependency("B1", "C1");
        d.AddDependency("C1", "D1");

        d.ReplaceDependees("B1", ["C1", "D1"]);
        d.ReplaceDependees("C1", ["E1"]);
        d.ReplaceDependees("D1", ["F1"]);

        Assert.IsTrue(new HashSet<string> { "C1", "D1" }.SetEquals(d.GetDependees("B1")));
        Assert.IsTrue(new HashSet<string> { "E1" }.SetEquals(d.GetDependees("C1")));
        Assert.IsTrue(new HashSet<string> { "F1" }.SetEquals(d.GetDependees("D1")));
        Assert.IsTrue(d.Size == 4);
    }

    /// <summary>
    ///     This test makes sure that the ReplaceDependees method correctly replaces multiple dependees
    ///     for a large graph
    /// </summary>
    [TestMethod]
    public void ReplaceDependees_TestLarge_Valid()
    {
        DependencyGraph d = new DependencyGraph();
        d.AddDependency("A1", "B1");
        d.AddDependency("B1", "C1");
        d.AddDependency("C1", "D1");
        d.AddDependency("D1", "E1");
        d.AddDependency("E1", "F1");
        d.AddDependency("F1", "G1");
        d.AddDependency("G1", "H1");
        d.AddDependency("H1", "I1");

        d.ReplaceDependees("B1", ["D1", "F1"]);
        d.ReplaceDependees("F1", ["K1", "T1"]);
        d.ReplaceDependees("I1", ["A1"]);

        Assert.IsTrue(new HashSet<string> { "D1", "F1" }.SetEquals(d.GetDependees("B1")));
        Assert.IsTrue(new HashSet<string> { "K1", "T1" }.SetEquals(d.GetDependees("F1")));
        Assert.IsTrue(new HashSet<string> { "A1" }.SetEquals(d.GetDependees("I1")));
        Assert.IsTrue(d.Size == 10);
    }

    /// <summary>
    ///     This test makes sure that the ReplaceDependees method correctly replaces an existing pair
    ///     with itself
    /// </summary>
    [TestMethod]
    public void ReplaceDependees_TestReplaceExisting_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        d.AddDependency("A1", "B1");
        d.AddDependency("B1", "C1");
        d.AddDependency("C1", "D1");

        d.ReplaceDependees("B1", ["A1"]);

        Assert.IsTrue(new HashSet<string> { "A1" }.SetEquals(d.GetDependees("B1")));
        Assert.IsTrue(d.Size == 3);
    }

    /// <summary>
    ///     This test makes sure that the ReplaceDependees method correctly replaces a pair with
    ///     a new pair with the same variable as the dependee and dependent
    /// </summary>
    [TestMethod]
    public void ReplaceDependees_TestReplaceSame_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        d.AddDependency("A1", "B1");
        d.AddDependency("B1", "C1");
        d.AddDependency("C1", "D1");

        d.ReplaceDependees("B1", ["B1"]);

        Assert.IsTrue(new HashSet<string> { "B1" }.SetEquals(d.GetDependees("B1")));
        Assert.IsTrue(d.Size == 3);
    }

    /// <summary>
    ///     This test makes sure that the ReplaceDependees method correctly replaces a single pair with multiple 
    ///     pairs where the dependent is "B1"
    /// </summary>
    [TestMethod]
    public void ReplaceDependees_TestLargeList_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        d.AddDependency("A1", "B1");
        d.AddDependency("B1", "C1");
        d.AddDependency("C1", "D1");

        d.ReplaceDependees("B1", ["C1", "D1", "E1", "F1", "G1", "H1"]);

        Assert.IsTrue(new HashSet<string> { "C1", "D1", "E1", "F1", "G1", "H1" }.SetEquals(d.GetDependees("B1")));
        Assert.IsTrue(d.Size == 8);
    }

    /// <summary>
    ///     This test makes sure that the ReplaceDependees method correctly replaces multiple pairs for dependee "B1" 
    ///     with a single one
    /// </summary>
    [TestMethod]
    public void ReplaceDependees_TestLessDependees_Valid()
    {
        DependencyGraph d = new DependencyGraph();

        d.AddDependency("A1", "B1");
        d.AddDependency("B1", "B1");
        d.AddDependency("C1", "B1");
        d.AddDependency("D1", "E1");
        d.AddDependency("E1", "F1");

        d.ReplaceDependees("B1", ["G1"]);

        Assert.IsTrue(new HashSet<string> { "G1" }.SetEquals(d.GetDependees("B1")));
        Assert.IsTrue(d.Size == 3);
    }
}