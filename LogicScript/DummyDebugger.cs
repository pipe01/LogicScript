using LogicScript.Compiling;
using LogicScript.Parsing;

namespace LogicScript;

/// <summary>
/// A debugger that ignores all callbacks.
/// </summary>
public sealed class DummyDebugger : IDebugger
{
    /// <summary>
    /// The only instance of this class.
    /// </summary>
    public static readonly DummyDebugger Instance = new();

    private DummyDebugger() { }

    /// <inheritdoc/>
    public void GotOutput(string line)
    {
    }

    /// <inheritdoc/>
    public void PushFunctionCall(NodeID id)
    {
    }

    /// <inheritdoc/>
    public void PopFunctionCall()
    {
    }

    /// <inheritdoc/>
    public void PopLocal(NodeID id)
    {
    }

    /// <inheritdoc/>
    public void PushLocal(NodeID id)
    {
    }

    /// <inheritdoc/>
    public void SetLocal(NodeID id, ulong value)
    {
    }

    /// <inheritdoc/>
    public void TraceStatement(IScriptInstance compiledScript, IMachine machine, NodeID id)
    {
    }
}
