using System.Collections.Generic;

namespace LogicScript.Parsing.Structures
{
    /// <summary>
    /// A node in a script's syntax tree.
    /// </summary>
    public interface ICodeNode
    {
        /// <summary>
        /// The section of the source code that this node represents.
        /// </summary>
        SourceSpan Span { get; }

        /// <summary>
        /// Gets the nodes that are directly contained in this one.
        /// </summary>
        IEnumerable<ICodeNode> GetChildren();
    }

    internal interface IIdentifiableCodeNode : ICodeNode
    {
        NodeID ID { get; }
    }

    internal interface IHasNameSpan : ICodeNode
    {
        SourceSpan NameSpan { get; }
    }
}
