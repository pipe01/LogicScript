using LogicScript.Parsing.Structures;

namespace LogicScript.Parsing
{
    /// <summary>
    /// How serious an <see cref="Error"/> is.
    /// </summary>
    public enum Severity
    {
        /// <summary>
        /// The code is valid but likely contains a mistake.
        /// </summary>
        Warning,

        /// <summary>
        /// The code is not valid.
        /// </summary>
        Error
    }

    /// <summary>
    /// A problem found while parsing a script or test bench.
    /// </summary>
    /// <param name="code">A number that identifies the kind of error, see <see cref="ErrorCodes"/>.</param>
    /// <param name="message">A description of the error.</param>
    /// <param name="span">The section of the source code that caused the error.</param>
    /// <param name="severity">How serious the error is.</param>
    /// <param name="isANTLR">Whether the error was reported by the ANTLR parser.</param>
    /// <param name="data">Additional data specific to the kind of error.</param>
    public class Error(int code, string message, SourceSpan span, Severity severity, bool isANTLR, object? data = null)
    {
        /// <summary>
        /// A number that identifies the kind of error, see <see cref="ErrorCodes"/>. It is 0 for errors that have no specific code, like syntax errors.
        /// </summary>
        public int Code { get; } = code;

        /// <summary>
        /// A description of the error.
        /// </summary>
        public string Message { get; } = message;

        /// <summary>
        /// The section of the source code that caused the error.
        /// </summary>
        public SourceSpan Span { get; } = span;

        /// <summary>
        /// How serious the error is.
        /// </summary>
        public Severity Severity { get; } = severity;

        /// <summary>
        /// Additional data specific to the kind of error. For example, the maximum bit size on some <see cref="ErrorCodes.ExpressionTooLarge"/> errors.
        /// </summary>
        public object? Data { get; } = data;

        internal ICodeNode? Node { get; }
        internal bool IsANTLR { get; } = isANTLR;

        internal Error(int code, string message, ICodeNode node, Severity severity, bool isANTLR, object? data = null) : this(code, message, node.Span, severity, isANTLR, data)
        {
            this.Node = node;
            this.IsANTLR = isANTLR;
        }

        /// <summary>
        /// Returns the error's message and the location at which it starts.
        /// </summary>
        public override string ToString() => $"{Message} at {Span.Start}";
    }
}
