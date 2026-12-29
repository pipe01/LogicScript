using System.Threading;
using LogicScript.Compiling;
using LogicScript.Parsing;

namespace LogicScript.Testing
{
    internal class CancellableDebugger : IDebugger
    {
        private readonly IDebugger? Inner;
        private readonly CancellationToken CancellationToken;

        public CancellableDebugger(IDebugger? inner, CancellationToken cancellationToken)
        {
            Inner = inner;
            CancellationToken = cancellationToken;
        }

        public void GotOutput(string line)
        {
            Inner?.GotOutput(line);
        }

        public void PopFunctionCall()
        {
            Inner?.PopFunctionCall();
        }

        public void PopLocal(NodeID id)
        {
            Inner?.PopLocal(id);
        }

        public void PushFunctionCall(NodeID functionId)
        {
            Inner?.PushFunctionCall(functionId);
        }

        public void PushLocal(NodeID id)
        {
            Inner?.PushLocal(id);
        }

        public void SetLocal(NodeID id, ulong value)
        {
            Inner?.SetLocal(id, value);
        }

        public void TraceStatement(IScriptInstance compiledScript, IMachine machine, NodeID id)
        {
            CancellationToken.ThrowIfCancellationRequested();
            Inner?.TraceStatement(compiledScript, machine, id);
        }
    }
}
