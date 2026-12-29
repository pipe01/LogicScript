using System;

namespace LogicScript.Parsing
{
    /// <summary>
    /// Identifies a node, such as a statement, local or function, within a script.
    /// </summary>
    /// <remarks>This ID should never be compared across different scripts.</remarks>
    public readonly struct NodeID
    {
        internal readonly int ID;

        internal NodeID(int id)
        {
            this.ID = id;
        }

        /// <inheritdoc/>
        public override int GetHashCode() => HashCode.Combine(ID);

        /// <inheritdoc/>
        public override bool Equals(object? obj) => obj is NodeID other && this.ID == other.ID;

        /// <summary>
        /// Returns the ID's number.
        /// </summary>
        public override string ToString() => ID.ToString();

        /// <summary>
        /// Returns whether two IDs are equal.
        /// </summary>
        public static bool operator ==(NodeID a, NodeID b) => a.ID == b.ID;

        /// <summary>
        /// Returns whether two IDs are different.
        /// </summary>
        public static bool operator !=(NodeID a, NodeID b) => a.ID != b.ID;
    }
}
