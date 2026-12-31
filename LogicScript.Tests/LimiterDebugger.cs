using System;
using LogicScript.Compiling;
using LogicScript.Parsing;

namespace LogicScript.Tests;

public class LimiterDebugger(int statementLimit) : IDebugger
{
    private int StatementsLeft = statementLimit;

    public void TraceStatement(IScriptInstance compiledScript, IMachine machine, NodeID id)
    {
        if (StatementsLeft == 0)
            throw new Exception($"Statement limit exceeded.");

        StatementsLeft--;
    }

    public void GotOutput(string line)
    {
    }

    public void PopFunctionCall()
    {
    }

    public void PopLocal(NodeID id)
    {
    }

    public void PushFunctionCall(NodeID functionId)
    {
    }

    public void PushLocal(NodeID id)
    {
    }

    public void SetLocal(NodeID id, ulong value)
    {
    }
}
