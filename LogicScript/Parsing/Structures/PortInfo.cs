using System;
using System.Collections.Generic;
using LogicScript.Parsing.Structures.Expressions;

namespace LogicScript.Parsing.Structures
{
    /// <summary>
    /// Something that can be referenced by name in a script and that has a size, like a port, a constant or a local.
    /// </summary>
    public interface IPortInfo : ICodeNode, IEquatable<IPortInfo>
    {
        /// <summary>
        /// The size of the value, in bits. For vectors, this is the size of each element.
        /// </summary>
        int BitSize { get; }
    }

    /// <summary>
    /// The kinds of ports that a script can have.
    /// </summary>
    public enum MachinePorts
    {
        /// <summary>
        /// Used in place of a port that doesn't exist, for partial parsing.
        /// </summary>
        Placeholder,

        /// <summary>
        /// A value that is read from the machine.
        /// </summary>
        Input,

        /// <summary>
        /// A value that is written to the machine.
        /// </summary>
        Output,

        /// <summary>
        /// A value that is stored in the script instance and persists between runs.
        /// </summary>
        Register,
    }

    /// <summary>
    /// An input, output or register declared in a script.
    /// </summary>
    public readonly struct MachinePortInfo : IPortInfo
    {
        /// <summary>
        /// The port's name.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// The kind of port.
        /// </summary>
        public MachinePorts Target { get; }
        /// <summary>
        /// On Inputs and Outputs, this value represents the bit at which the Input/Output vector starts.
        /// On Registers, this value represents the index of the register without taking into account vectors, i.e.
        /// the first register is at 0, the second at 1, the third at 2, etc no matter what their vector length is.
        /// </summary>
        public int StartIndex { get; }

        /// <summary>
        /// The size of the port in bits, or the size of each element if the port is a vector.
        /// </summary>
        public int BitSize { get; }

        internal Expression? VectorLengthExpression { get; }
        /// <summary>
        /// Same as <see cref="VectorLength"/>'s constant value.
        /// </summary>
        public int VectorLength { get; }

        /// <summary>
        /// The location of the port's name in its declaration.
        /// </summary>
        public SourceSpan Span { get; }

        internal MachinePortInfo(string name, MachinePorts target, int index, int bitSize, int vectorLength, Expression? lengthExpression, SourceSpan span)
        {
            if (vectorLength <= 0)
                throw new ArgumentOutOfRangeException(nameof(vectorLength), "Vector length must be one or greater.");

            this.Name = name;
            this.Target = target;
            this.StartIndex = index;
            this.BitSize = bitSize;
            this.VectorLength = vectorLength;
            this.VectorLengthExpression = lengthExpression;
            this.Span = span;
        }

        IEnumerable<ICodeNode> ICodeNode.GetChildren()
        {
            if (VectorLengthExpression != null)
                yield return VectorLengthExpression;
        }

        /// <inheritdoc/>
        public override bool Equals(object? obj) => obj is IPortInfo other && Equals(other);

        /// <summary>
        /// Returns whether <paramref name="other"/> is a port of the same kind with the same index, size and location.
        /// </summary>
        public bool Equals(IPortInfo? other)
        {
            return other is MachinePortInfo port
                && port.Target == Target
                && port.StartIndex == StartIndex
                && port.BitSize == BitSize
                && port.Span.Equals(Span);
        }

        /// <inheritdoc/>
        public override int GetHashCode() => HashCode.Combine(Target, StartIndex, BitSize, Span);
    }
}
