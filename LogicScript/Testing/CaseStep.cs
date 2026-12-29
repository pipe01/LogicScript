using System.Collections.Generic;
using System.Linq;
using LogicScript.Data;
using LogicScript.Parsing;
using LogicScript.Parsing.Structures;

namespace LogicScript.Testing
{
    /// <summary>
    /// A single value given to a port in a test case step.
    /// </summary>
    /// <param name="Value">The value.</param>
    /// <param name="Span">The location of the value in the source code.</param>
    public readonly record struct PortValue(BitsValue Value, SourceSpan Span) : ICodeNode
    {
        /// <inheritdoc/>
        public readonly IEnumerable<ICodeNode> GetChildren()
        {
            yield break;
        }

        /// <summary>
        /// Returns the numeric value in decimal.
        /// </summary>
        public override string ToString() => Value.ToString();
    }

    /// <summary>
    /// The values given to a port in a test case step, or the ones expected from it.
    /// </summary>
    /// <param name="Span">The location in the source code of the list of ports that this one belongs to.</param>
    /// <param name="Name">The name of the port.</param>
    /// <param name="Ports">Whether the port is on the input or output side of the step. Registers can be on either side.</param>
    /// <param name="Offset">The index of the vector element that the first value corresponds to, or null to start from the first one.</param>
    /// <param name="Values">The values for each consecutive vector element, or a single value if the port is not a vector.</param>
    /// <param name="NameSpan">The location of the port's name in the source code.</param>
    public readonly record struct PortValues(SourceSpan Span, string Name, MachinePorts Ports, uint? Offset, PortValue[] Values, SourceSpan NameSpan) : ICodeNode
    {
        /// <summary>
        /// The location in the source code of all of the values.
        /// </summary>
        public SourceSpan ValuesSpan => new(Values[0].Span.Start, Values[^1].Span.End);

        /// <inheritdoc/>
        public IEnumerable<ICodeNode> GetChildren()
        {
            return Values.Cast<ICodeNode>();
        }

        /// <summary>
        /// Returns the port as <c>name@offset(values)</c>.
        /// </summary>
        public override string ToString() => $"{Name}{(Offset != null ? "@" + Offset : "")}({string.Join(", ", Values)})";
    }

    /// <summary>
    /// A step in a test case, which sets some inputs, runs the script once and checks its outputs.
    /// </summary>
    /// <param name="Inputs">The values to set on inputs and registers before running the script.</param>
    /// <param name="Assertions">The values that outputs and registers are expected to have after running the script.</param>
    /// <param name="Span">The location of the step in the source code.</param>
    public record CaseStep(IList<PortValues> Inputs, IList<PortValues> Assertions, SourceSpan Span) : ICodeNode
    {
        /// <inheritdoc/>
        public IEnumerable<ICodeNode> GetChildren()
        {
            return Inputs.Concat(Assertions).Cast<ICodeNode>();
        }

        /// <summary>
        /// Returns the step as <c>inputs =&gt; outputs</c>.
        /// </summary>
        public override string ToString() => $"{string.Join(' ', Inputs)} => {string.Join(' ', Assertions)}";
    }
}
