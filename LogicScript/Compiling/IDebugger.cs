using LogicScript.Parsing;

namespace LogicScript.Compiling
{
    /// <summary>
    /// Receives callbacks from a running script, allowing its execution to be inspected and paused.
    /// </summary>
    /// <remarks>The execution callbacks are only invoked by instances created with debugging enabled, see <see cref="Script.CreateInstance"/>.</remarks>
    public interface IDebugger
    {
        /// <summary>
        /// Called when a local variable or function parameter enters scope.
        /// </summary>
        /// <param name="id">The ID of the local.</param>
        void PushLocal(NodeID id);

        /// <summary>
        /// Called when a local variable or function parameter is given a value.
        /// </summary>
        /// <param name="id">The ID of the local.</param>
        /// <param name="value">The local's new value.</param>
        void SetLocal(NodeID id, ulong value);

        /// <summary>
        /// Called when a local variable goes out of scope.
        /// </summary>
        /// <remarks>This isn't guaranteed to be called for locals inside a function, all of the function's locals must be discarded when <see cref="PopFunctionCall"/> is called.</remarks>
        /// <param name="id">The ID of the local.</param>
        void PopLocal(NodeID id);

        /// <summary>
        /// Called when a function is entered, before its parameters are pushed as locals.
        /// </summary>
        /// <param name="functionId">The ID of the function being called.</param>
        void PushFunctionCall(NodeID functionId);

        /// <summary>
        /// Called when the function that was last entered is about to return.
        /// </summary>
        void PopFunctionCall();

        /// <summary>
        /// Called right before a statement is executed. The script won't continue running until this method returns.
        /// </summary>
        /// <param name="compiledScript">The script instance that is running.</param>
        /// <param name="machine">The machine that the script is running on.</param>
        /// <param name="id">The ID of the statement about to be executed.</param>
        void TraceStatement(IScriptInstance compiledScript, IMachine machine, NodeID id);

        /// <summary>
        /// Called when a script that is being run by a test case prints text.
        /// </summary>
        /// <param name="line">The text that was printed.</param>
        void GotOutput(string line);
    }
}