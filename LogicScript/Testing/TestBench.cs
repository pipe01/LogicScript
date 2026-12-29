using System.Collections.Generic;
using System.Linq;
using Antlr4.Runtime;
using LogicScript.Compiling;
using LogicScript.Parsing;
using LogicScript.Parsing.Visitors;
using LogicScript.Testing.Results;

namespace LogicScript.Testing
{
    /// <summary>
    /// A collection of test cases that is declared separately from the script that it tests.
    /// </summary>
    public class TestBench
    {
        private readonly IList<TestCase> Cases;

        /// <summary>
        /// The number of test cases.
        /// </summary>
        public int CaseCount => Cases.Count;

        /// <summary>
        /// The name of each test case, or null for those that don't have one.
        /// </summary>
        public IReadOnlyCollection<string?> CaseNames => Cases.Select(o => o.Name).ToArray();

        internal TestBench(IList<TestCase> cases)
        {
            this.Cases = cases;
        }

        /// <summary>
        /// Runs all of the test cases in order, each on a new instance of a script.
        /// </summary>
        /// <param name="script">The script to test.</param>
        /// <param name="debugger">The debugger to use, or null to run without one.</param>
        /// <returns>The result of each test case, as they finish running.</returns>
        public async IAsyncEnumerable<CaseResult> Run(Script script, IDebugger? debugger)
        {
            var machine = new TestingMachine(script.RegisteredInputLength, script.RegisteredOutputLength);

            if (debugger != null)
                machine.LineOutput += debugger.GotOutput;

            foreach (var @case in Cases)
            {
                machine.Reset();

                var instance = script.CreateInstance(machine, debugger != null);
                instance.Debugger = debugger;

                yield return await @case.Run(instance, script, machine);
            }
        }

        /// <summary>
        /// Parses a test bench.
        /// </summary>
        /// <param name="source">The test bench's source code.</param>
        /// <returns>The parsed test bench and the errors that were found.</returns>
        public static (TestBench? Bench, IReadOnlyList<Error> Errors) Parse(string source)
        {
            var errors = new ErrorSink();

            var input = new AntlrInputStream(source.Replace("\r\n", "\n") + "\n");
            var lexer = new LogicScriptLexer(input);
            var stream = new CommonTokenStream(lexer);
            var parser = new LogicScriptParser(stream);
            parser.AddErrorListener(new ErrorListener(errors));

            var visitor = new TestBenchVisitor(errors);

            return (visitor.VisitTest_bench(parser.test_bench()), errors);
        }
    }
}