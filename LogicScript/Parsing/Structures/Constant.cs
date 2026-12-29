using System.Collections.Generic;
using LogicScript.Data;
using LogicScript.Parsing.Structures.Expressions;

namespace LogicScript.Parsing.Structures
{
    /// <summary>
    /// A constant declared in a script.
    /// </summary>
    public readonly struct Constant : ICodeNode, IPortInfo
    {
        /// <summary>
        /// The constant's value.
        /// </summary>
        public BitsValue Value { get; }
        internal Expression Expression { get; }

        /// <summary>
        /// The location of the constant's name in its declaration.
        /// </summary>
        public SourceSpan Span { get; }

        /// <summary>
        /// The size of the constant's value, in bits.
        /// </summary>
        public int BitSize => Expression.BitSize;

        internal Constant(BitsValue value, Expression expression, SourceSpan nameSpan)
        {
            this.Value = value;
            this.Expression = expression;
            this.Span = nameSpan;
        }

        /// <inheritdoc/>
        public IEnumerable<ICodeNode> GetChildren()
        {
            yield return Expression;
        }

        /// <summary>
        /// Returns whether <paramref name="other"/> is a constant with the same value and location.
        /// </summary>
        public bool Equals(IPortInfo? other) => other is Constant c && c.Value.Equals(Value) && c.Span.Equals(Span);
    }
}