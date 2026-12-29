using Antlr4.Runtime;
using Antlr4.Runtime.Misc;
using LogicScript.Compiling;
using LogicScript.Parsing;
using LogicScript.Parsing.Structures;
using LogicScript.Parsing.Structures.Blocks;
using LogicScript.Parsing.Structures.Expressions;
using LogicScript.Parsing.Structures.Statements;
using LogicScript.Parsing.Visitors;
using LogicScript.Testing;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace LogicScript
{
    /// <summary>
    /// A parsed script, which can be run by creating an instance of it with <see cref="CreateInstance"/>.
    /// </summary>
    public class Script : IDisposable
    {
        /// <summary>
        /// The inputs declared in the script, by name.
        /// </summary>
        public IDictionary<string, MachinePortInfo> Inputs { get; } = new Dictionary<string, MachinePortInfo>();

        /// <summary>
        /// The outputs declared in the script, by name.
        /// </summary>
        public IDictionary<string, MachinePortInfo> Outputs { get; } = new Dictionary<string, MachinePortInfo>();

        /// <summary>
        /// The registers declared in the script, by name.
        /// </summary>
        public IDictionary<string, MachinePortInfo> Registers { get; } = new Dictionary<string, MachinePortInfo>();

        /// <summary>
        /// The constants declared in the script, by name.
        /// </summary>
        public IDictionary<string, Constant> Constants { get; } = new Dictionary<string, Constant>();
        internal IDictionary<string, FunctionBlock> Functions { get; } = new Dictionary<string, FunctionBlock>();

        /// <summary>
        /// The test cases declared in the script, in order.
        /// </summary>
        public IList<TestCase> TestCases { get; } = [];

        internal int RegisteredInputLength => Inputs.Values.Sum(o => o.BitSize * o.VectorLength);
        internal int RegisteredOutputLength => Outputs.Values.Sum(o => o.BitSize * o.VectorLength);

        internal IList<Block> Blocks { get; } = [];

        /// <summary>
        /// The source code that the script was parsed from.
        /// </summary>
        public string Source { get; }

        /// <summary>
        /// The name of the file that the script was parsed from.
        /// </summary>
        public string FileName { get; }

        /// <summary>
        /// The errors and warnings found while parsing the script.
        /// </summary>
        public IReadOnlyList<Error> Errors { get; }

        /// <summary>
        /// Whether any errors were found while parsing the script.
        /// </summary>
        public bool HasErrors => Errors.Any(e => e.Severity == Severity.Error);

        private record CompilationOptions(bool Debug, Optimizations Optimizations);
        private readonly Dictionary<CompilationOptions, ICompiledScript> Compiled = new();

        internal Script(string source, string fileName, IReadOnlyList<Error> errors)
        {
            this.Source = source;
            this.FileName = fileName;
            this.Errors = errors;
        }

        // For tests
        internal Script() : this("", "", [])
        {
        }

        /// <summary>
        /// Enumerates all of the nodes in the script's blocks, test cases, constants and functions.
        /// </summary>
        /// <param name="depthFirst">If true, children are returned before their parent. Otherwise, they are returned after it.</param>
        public IEnumerable<ICodeNode> VisitAll(bool depthFirst = true)
        {
            return Blocks.Cast<ICodeNode>()
                .Concat(TestCases.Cast<ICodeNode>())
                .Concat(Constants.Values.Cast<ICodeNode>())
                .Concat(Functions.Values.Cast<ICodeNode>())
                .SelectMany(o => o.GetDescendants(depthFirst));
        }

        /// <summary>
        /// Finds a port of a specific kind by its name.
        /// </summary>
        /// <param name="name">The name of the port.</param>
        /// <param name="ports">The kind of port to search for.</param>
        /// <param name="portInfo">The port, if it was found.</param>
        /// <returns>Whether the port was found.</returns>
        public bool TryGetPort(string name, MachinePorts ports, [MaybeNullWhen(false)] out MachinePortInfo portInfo)
        {
            switch (ports)
            {
                case MachinePorts.Input:
                    return Inputs.TryGetValue(name, out portInfo);
                case MachinePorts.Output:
                    return Outputs.TryGetValue(name, out portInfo);
                case MachinePorts.Register:
                    return Registers.TryGetValue(name, out portInfo);
                default:
                    portInfo = default;
                    return false;
            }
        }

        /// <summary>
        /// Finds an input, output or register by its name.
        /// </summary>
        /// <param name="name">The name of the port.</param>
        /// <param name="portInfo">The port, if it was found.</param>
        /// <returns>Whether the port was found.</returns>
        public bool TryGetPort(string name, [MaybeNullWhen(false)] out MachinePortInfo portInfo)
        {
            return Inputs.TryGetValue(name, out portInfo)
                || Outputs.TryGetValue(name, out portInfo)
                || Registers.TryGetValue(name, out portInfo);
        }

        internal ICodeNode? GetNodeAt(SourceLocation loc, Type[]? types = null, bool depthFirst = true)
        {
            foreach (var node in VisitAll(depthFirst))
            {
                var nodeType = node.GetType();

                if ((types == null || types.Any(t => t.IsAssignableFrom(nodeType))) && node.Span.Contains(loc))
                    return node;
            }

            return null;
        }

        internal IEnumerable<LocalInfo> GetAvailableLocalsAt(SourceLocation location)
        {
            return VisitAll()
                .Where(node => node.Span.Contains(location))
                .SelectMany(node =>
                {
                    if (node is BlockStatement blockStatement)
                        return blockStatement.Locals;
                    if (node is FunctionBlock functionBlock)
                        return functionBlock.Parameters;
                    return [];
                });
        }

        /// <summary>
        /// Creates a new instance of this script, with its own registers.
        /// </summary>
        /// <remarks>The script is compiled the first time this method is called for each combination of <paramref name="debug"/> and <paramref name="optimizations"/>.</remarks>
        /// <param name="machine">The machine that the instance will run on.</param>
        /// <param name="debug">Whether to call the instance's <see cref="IScriptInstance.Debugger"/> while it runs. This makes the script slower, even if no debugger is set.</param>
        /// <param name="optimizations">The optimizations to apply when compiling the script.</param>
        /// <exception cref="Exception">The script has not been compiled yet and <see cref="HasErrors"/> is true.</exception>
        public IScriptInstance CreateInstance(IMachine machine, bool debug = false, Optimizations optimizations = Optimizations.All)
        {
            var opts = new CompilationOptions(debug, optimizations);

            if (!Compiled.TryGetValue(opts, out var compiledScript))
            {
                Compiled[opts] = compiledScript = Compiler.Compile(this, debug, optimizations);
            }

            return compiledScript.Instantiate(machine);
        }

        /// <summary>
        /// Parses a script.
        /// </summary>
        /// <param name="source">The script's source code.</param>
        /// <param name="fileName">The name of the file that contains the source code, used for error locations.</param>
        /// <param name="addNewline">Whether to add a line terminator at the end of the source code, which the parser requires.</param>
        /// <returns>The parsed script, or null if it could not be parsed at all, and the errors that were found. The script may be returned even if there are errors.</returns>
        public static (Script? Script, IReadOnlyList<Error> Errors) Parse(string source, string fileName = "<script>", bool addNewline = true)
        {
            var errors = new ErrorSink();

            var normSource = source.Replace("\r\n", "\n");
            if (addNewline)
                normSource += "\n";

            var input = new AntlrInputStream(normSource)
            {
                name = fileName
            };
            var lexer = new LogicScriptLexer(input);
            var stream = new CommonTokenStream(lexer);
            var parser = new LogicScriptParser(stream);
            parser.AddErrorListener(new ErrorListener(errors));

            Script? script = null;

            try
            {
                var scriptCtx = parser.script();

                if (scriptCtx == null)
                {
                    throw new ParseException("Expected script file", new());
                }
                else
                {
                    script = new ScriptVisitor(errors, source).Visit(scriptCtx);
                }
            }
            catch (ParseException ex)
            {
                errors.AddError(ex.Message, ex.Span);
            }
            catch (ParseCanceledException)
            {
            }
            catch (Exception e)
            {
                if (errors.Count == 0)
                    errors.AddError($"Exception while parsing: {e.GetType().FullName}", new SourceSpan());

                Debug.WriteLine($"Unhandled exception while parsing script: {e}");
            }

            return (script, errors);
        }

        internal (Expression? Parsed, IReadOnlyCollection<Error> Errors) ParseExpression(string expression, IEnumerable<LocalInfo> locals)
        {
            var errors = new ErrorSink();
            var scriptContext = new ScriptContext(this, errors);
            var blockContext = new BlockContext(scriptContext);

            foreach (var local in locals)
            {
                blockContext.Locals.Add(local);
            }

            var input = new AntlrInputStream(expression.Replace("\r\n", "\n") + "\n")
            {
                name = "<expression>"
            };
            var lexer = new LogicScriptLexer(input);
            var stream = new CommonTokenStream(lexer);
            var parser = new LogicScriptParser(stream);
            parser.AddErrorListener(new ErrorListener(errors));

            Expression? parsed = null;

            try
            {
                parsed = new ExpressionVisitor(blockContext).Visit(parser.expression());
            }
            catch (ParseException ex)
            {
                errors.AddError(ex.Message, ex.Span);
            }
            catch (ParseCanceledException)
            {
            }

            return (parsed, errors);
        }

        /// <summary>
        /// Releases all of the compiled versions of this script.
        /// </summary>
        public void Dispose()
        {
            foreach (var compiled in Compiled)
            {
                compiled.Value.Dispose();
            }
        }
    }

    /// <summary>
    /// An instance of a compiled script that can be run and that holds the value of its registers.
    /// </summary>
    public interface IScriptInstance : IRegistersInstance
    {
        /// <summary>
        /// Whether the script's <c>startup</c> blocks have already run, in which case they will be skipped. This is only updated by scripts that contain a <c>startup</c> block.
        /// </summary>
        bool HasRun { get; set; }

        /// <summary>
        /// The machine that the script runs on.
        /// </summary>
        IMachine Machine { get; set; }

        /// <summary>
        /// The debugger to notify while the script runs. It is only used if the instance was created with debugging enabled.
        /// </summary>
        IDebugger? Debugger { get; set; }

        /// <summary>
        /// Runs all of the script's blocks once.
        /// </summary>
        void Run();
    }

    /// <summary>
    /// Provides access to the registers of a script instance.
    /// </summary>
    public interface IRegistersInstance
    {
        /// <summary>
        /// Sum of the size in bytes of all registers.
        /// </summary>
        int RegistersSize { get; }

        /// <summary>
        /// Sets all registers to 0.
        /// </summary>
        void ResetRegisters();

        /// <summary>
        /// Loads the value of all registers from data written by <see cref="EncodeRegisters"/>.
        /// </summary>
        /// <param name="data">The data to read from. If it is shorter than <see cref="RegistersSize"/>, no registers will be changed.</param>
        void DecodeRegisters(ReadOnlySpan<byte> data);

        /// <summary>
        /// Saves the value of all registers.
        /// </summary>
        /// <param name="data">The span to write to. If it is shorter than <see cref="RegistersSize"/>, nothing will be written.</param>
        void EncodeRegisters(Span<byte> data);

        /// <summary>
        /// Gets the value of a register.
        /// </summary>
        /// <param name="index">The index of the register, see <see cref="MachinePortInfo.StartIndex"/>.</param>
        /// <param name="vectorIndex">The index of the element to get, ignored if the register is not a vector.</param>
        /// <exception cref="IndexOutOfRangeException">The register or element does not exist.</exception>
        ulong GetRegister(int index, int vectorIndex);

        /// <summary>
        /// Sets the value of a register.
        /// </summary>
        /// <remarks>The value is not truncated to the register's bit size, so it must already fit in it.</remarks>
        /// <param name="index">The index of the register, see <see cref="MachinePortInfo.StartIndex"/>.</param>
        /// <param name="vectorIndex">The index of the element to set, ignored if the register is not a vector.</param>
        /// <param name="value">The new value.</param>
        /// <exception cref="IndexOutOfRangeException">The register or element does not exist.</exception>
        void SetRegister(int index, int vectorIndex, ulong value);
    }

    /// <summary>
    /// A compiled script that can be instantiated multiple times.
    /// </summary>
    public interface ICompiledScript : IDisposable
    {
        /// <summary>
        /// Creates a new instance of the script, with its own registers.
        /// </summary>
        /// <param name="machine">The machine that the instance will run on.</param>
        IScriptInstance Instantiate(IMachine machine);
    }
}
