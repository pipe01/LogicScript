using LogicScript.Compiling;

namespace LogicScript.Tests
{
    public record TestRunOptions(byte[]? Registers = null, bool RunStartup = true, Optimizations Optimizations = Optimizations.All, int? StatementLimit = null);

    public abstract class BaseTest
    {
        protected static void Run(string source, DummyMachine machine, TestRunOptions options)
        {
            var (script, errors) = Script.Parse(source);
            if (errors.Count > 0)
                throw new System.Exception("Script has parsing errors: " + string.Join(", ", errors));

            Run(script!, machine, options);
        }

        protected static void Run(string source, out DummyMachine machine, TestRunOptions options)
        {
            machine = new DummyMachine();

            Run(source, machine, options);
        }

        protected static void Run(Script script, DummyMachine machine, TestRunOptions options)
        {
            IDebugger? debugger = null;
            if (options.StatementLimit is int limit)
                debugger = new LimiterDebugger(limit);

            var instance = script.CreateInstance(machine, debugger != null, options.Optimizations);
            instance.DecodeRegisters(options.Registers);
            instance.HasRun = !options.RunStartup;
            instance.Debugger = debugger;
            instance.Run();
        }

        protected static void Run(Script script, out DummyMachine machine, TestRunOptions options)
        {
            machine = new DummyMachine();

            Run(script, machine, options);
        }
    }
}