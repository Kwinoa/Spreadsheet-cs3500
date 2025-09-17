// Skeleton implementation written by Joe Zachary for CS 3500, September 2013
// Version 1.1 - Joe Zachary
// (Fixed error in comment for RemoveDependency)
// Version 1.2 - Daniel Kopta Fall 2018
// (Clarified meaning of dependent and dependee)
// (Clarified names in solution/project structure)
// Version 1.3 - H. James de St. Germain Fall 2024
// Version 1.4 - Kalina Tran Spring 2025
namespace CS3500.DependencyGraph;
/// <summary>
/// <para>
/// (s1,t1) is an ordered pair of strings, meaning t1 depends on s1.
/// (in other words: s1 must be evaluated before t1.)
/// </para>
/// <para>
/// A DependencyGraph can be modeled as a set of ordered pairs of strings.
/// Two ordered pairs (s1,t1) and (s2,t2) are considered equal if and only
/// if s1 equals s2 and t1 equals t2.
/// </para>
/// <remarks>
/// Recall that sets never contain duplicates.
/// If an attempt is made to add an element to a set, and the element is already
/// in the set, the set remains unchanged.
/// </remarks>
/// <para>
/// Given a DependencyGraph DG:
/// </para>
/// <list type="number">
/// <item>
/// If s is a string, the set of all strings t such that (s,t) is in DG is called dependents(s).
/// (The set of things that depend on s.)
/// </item>
/// <item>
/// If s is a string, the set of all strings t such that (t,s) is in DG is called dependees(s).
/// (The set of things that s depends on.)
/// </item>
/// </list>
/// <para>
/// For example, suppose DG = {("a", "b"), ("a", "c"), ("b", "d"), ("d", "d")}.
/// </para>
/// <code>
/// dependents("a") = {"b", "c"}
/// dependents("b") = {"d"}
/// dependents("c") = {}
/// dependents("d") = {"d"}
/// dependees("a") = {}
/// dependees("b") = {"a"}
/// dependees("c") = {"a"}
/// dependees("d") = {"b", "d"}
/// </code>
/// </summary>
public class DependencyGraph
{
    /// <summary>
    /// Create dictionary for (dependee, dependents)
    /// </summary>
    private Dictionary<String, HashSet<string>> dependentGraph;

    /// <summary>
    /// Create dictionary for (dependent, dependees)
    /// </summary>
    private Dictionary<string, HashSet<string>> dependeeGraph;

    /// <summary>
    /// Keeps track of number of pairs in the dictionary
    /// </summary>
    private int count;

    /// <summary>
    /// Initializes a new instance of the <see cref="DependencyGraph"/> class.
    /// The initial DependencyGraph is empty.
    /// </summary>
    public DependencyGraph()
    {
        dependentGraph = new Dictionary<string, HashSet<string>>();
        dependeeGraph = new Dictionary<string, HashSet<string>>();
    }

    /// <summary>
    /// The number of ordered pairs in the DependencyGraph.
    /// </summary>
    public int Size
    {
        get { return count; }
    }

    /// <summary>
    /// Reports whether the given node has dependents (i.e., other nodes depend on it).
    /// </summary>
    /// <param name="nodeName"> The name of the node.</param>
    /// <returns> true if the node has dependents. </returns>
    public bool HasDependents(string nodeName)
    {
        if (dependentGraph.ContainsKey(nodeName))
            return true;
        else
            return false;
    }

    /// <summary>
    /// Reports whether the given node has dependees (i.e., depends on one or more other nodes).
    /// </summary>
    /// <returns> true if the node has dependees.</returns>
    /// <param name="nodeName">The name of the node.</param>
    public bool HasDependees(string nodeName)
    {
        if (dependeeGraph.ContainsKey(nodeName))
            return true;
        else
            return false;
    }

    /// <summary>
    /// <para>
    /// Returns the dependents of the node with the given name.
    /// </para>
    /// </summary>
    /// <param name="nodeName"> The node we are looking at.</param>
    /// <returns> The dependents of nodeName. </returns>
    public IEnumerable<string> GetDependents(string nodeName)
    {
        // Initialize set to store dependents
        HashSet<string>? result;
        // Attempts to retrieve depedent list and sets result to it
        if (dependentGraph.TryGetValue(nodeName, out result))
            return result;
        else
            return new HashSet<string>(); // Empty set if the key has no value
    }

    /// <summary>
    /// <para>
    /// Returns the dependees of the node with the given name.
    /// </para>
    /// </summary>
    /// <param name="nodeName"> The node we are looking at.</param>
    /// <returns> The dependees of nodeName. </returns>
    public IEnumerable<string> GetDependees(string nodeName)
    {
        // Initialize set to store dependees
        HashSet<string>? result;
        // Attempts to retrieve depedee list and sets result to it
        if (dependeeGraph.TryGetValue(nodeName, out result))
            return result;
        else
            return new HashSet<string>(); // Empty set if the key has no value
    }

    /// <summary>
    /// <para>Adds the ordered pair (dependee, dependent), if it doesn't exist.</para>
    ///
    /// <para>
    /// This can be thought of as: dependee must be evaluated before dependent
    /// </para>
    /// </summary>
    /// <param name="dependee"> the name of the node that must be evaluated first</param>
    /// <param name="dependent"> the name of the node that cannot be evaluated until after dependee</param>
    public void AddDependency(string dependee, string dependent)
    {
        // Initialize boolean for whether either a new dependee or a new dependent was added
        bool dependentAdded;
        bool dependeeAdded;

        // If the dependee doesnt exist then create a new one with an empty dependent set
        if (!dependentGraph.ContainsKey(dependee))
            dependentGraph.Add(dependee, new HashSet<string>());
        // Else adds the dependent to the set
        dependentAdded = dependentGraph[dependee].Add(dependent);

        // If the dependent doesnt exist then create a new one with an empty dependee set
        if (!dependeeGraph.ContainsKey(dependent))
            dependeeGraph.Add(dependent, new HashSet<string>());
        // Else adds the dpendee to the set
        dependeeAdded = dependeeGraph[dependent].Add(dependee);

        // If a dependent or dpeendee was added, increment count
        if (dependentAdded || dependeeAdded)
            count++;
    }

    /// <summary>
    /// <para>
    /// Removes the ordered pair (dependee, dependent), if it exists.
    /// </para>
    /// </summary>
    /// <param name="dependee"> The name of the node that must be evaluated first</param>
    /// <param name="dependent"> The name of the node that cannot be evaluated until after dependee</param>
    public void RemoveDependency(string dependee, string dependent)
    {
        // If the ordered pair exists
        if (dependentGraph.ContainsKey(dependee) && dependeeGraph.ContainsKey(dependent))
        {
            // Initialize integers holding the count of values in each dependee/dependents set
            int dependentSize = dependentGraph[dependee].Count;
            int dependeeSize = dependeeGraph[dependent].Count;

            // If deleting the last dependent removes the whole dependee
            if (dependentSize == 1)
                dependentGraph.Remove(dependee);
            // If not the last dependent, removes it from the set
            else if (dependentSize > 1)
                dependentGraph[dependee].Remove(dependent);

            // If deleting the last dependee, removes the whole dependent
            if (dependeeSize == 1)
                dependeeGraph.Remove(dependent);
            // If not the last dependee, removes it from the set
            else if (dependeeSize > 1)
                dependeeGraph[dependent].Remove(dependee);

            // Decrements count because we already know that the pair exists
            count--;
        }
    }

    /// <summary>
    /// Removes all existing ordered pairs of the form (nodeName, *). Then, for each
    /// t in newDependents, adds the ordered pair (nodeName, t).
    /// </summary>
    /// <param name="nodeName"> The name of the node who's dependents are being replaced</param>
    /// <param name="newDependents"> The new dependents for nodeName</param>
    public void ReplaceDependents(string nodeName, IEnumerable<string> newDependents)
    {
        // Retrieves the set of dependents
        IEnumerable<string> DependentsSet = GetDependents(nodeName);

        // Loops through the set of dependents and deletes pairs that have nodeName as its dependee
        foreach (string dependent in DependentsSet)
            RemoveDependency(nodeName, dependent);
        // Loops through the set of given dependents and adds pairs with nodename as its dependee and a dependent from the list as its dependent
        foreach (string dependent in newDependents)
            AddDependency(nodeName, dependent);
    }

    /// <summary>
    /// <para>
    /// Removes all existing ordered pairs of the form (*, nodeName). Then, for each
    /// t in newDependees, adds the ordered pair (t, nodeName).
    /// </para>
    /// </summary>
    /// <param name="nodeName"> The name of the node who's dependees are being replaced</param>
    /// <param name="newDependees"> The new dependees for nodeName</param>
    public void ReplaceDependees(string nodeName, IEnumerable<string> newDependees)
    {
        // Retrieves the set of dependees
        IEnumerable<string> DependeeSet = GetDependees(nodeName);

        // Loops through the set of dependees and deletes pairs that have nodeName as its dependent
        foreach (string dependee in DependeeSet)
            RemoveDependency(dependee, nodeName);
        // Loops through the set of given dependees and adds pairs with nodename as its dependent and a dependee from the list as its dependee
        foreach (string dependee in newDependees)
            AddDependency(dependee, nodeName);
    }
}
