using System.Collections.Generic;

namespace LogicScript.Parsing.Structures.Statements
{
    /// <summary>
    /// Base class for all statements.
    /// </summary>
    /// <param name="id">The ID of the statement.</param>
    /// <param name="span">The section of the source code that the statement represents.</param>
    public abstract class Statement(NodeID id, SourceSpan span) : IIdentifiableCodeNode
    {
        /// <inheritdoc/>
        public SourceSpan Span { get; } = span;

        /// <summary>
        /// Identifies this statement within its script.
        /// </summary>
        public NodeID ID { get; } = id;

        /// <inheritdoc/>
        public virtual IEnumerable<ICodeNode> GetChildren()
        {
            yield break;
        }
    }
}
