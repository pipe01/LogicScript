using Antlr4.Runtime;
using System;

namespace LogicScript.Parsing
{
    /// <summary>
    /// A position within a source file.
    /// </summary>
    public readonly struct SourceLocation : IEquatable<SourceLocation>
    {
        /// <summary>
        /// The name of the file.
        /// </summary>
        public string FileName { get; }

        /// <summary>
        /// The line number, starting from 1.
        /// </summary>
        public int Line { get; }

        /// <summary>
        /// The column number, starting from 1.
        /// </summary>
        public int Column { get; }

        /// <summary>
        /// Creates a location.
        /// </summary>
        /// <param name="fileName">The name of the file.</param>
        /// <param name="line">The line number, starting from 1.</param>
        /// <param name="column">The column number, starting from 1.</param>
        public SourceLocation(string fileName, int line, int column)
        {
            this.FileName = fileName;
            this.Line = line;
            this.Column = column;
        }
        internal SourceLocation(IToken token) : this(token.TokenSource.SourceName, token.Line, token.Column + 1)
        {
        }

        /// <summary>
        /// Returns the location as <c>line:column</c>.
        /// </summary>
        public override string ToString() => $"{Line}:{Column}";

        /// <summary>
        /// Returns whether <paramref name="obj"/> is a location with the same line and column, regardless of its file.
        /// </summary>
        public override bool Equals(object? obj) => obj is SourceLocation other && Equals(other);

        /// <summary>
        /// Returns whether another location has the same line and column, regardless of its file.
        /// </summary>
        public bool Equals(SourceLocation other)
            => other.Line == Line && other.Column == Column;

        /// <inheritdoc/>
        public override int GetHashCode() => HashCode.Combine(FileName, Line, Column);

        /// <summary>
        /// Returns whether two locations have the same line and column, regardless of their file.
        /// </summary>
        public static bool operator ==(SourceLocation left, SourceLocation right) => left.Equals(right);

        /// <summary>
        /// Returns whether two locations have a different line or column, regardless of their file.
        /// </summary>
        public static bool operator !=(SourceLocation left, SourceLocation right) => !(left == right);
    }
}
