using System;
using LogicScript.Data;

namespace LogicScript
{
    /// <summary>
    /// The environment that a script runs on, which provides its inputs and receives its outputs.
    /// </summary>
    public interface IMachine
    {
        /// <summary>
        /// The total number of input bits.
        /// </summary>
        int InputCount { get; }

        /// <summary>
        /// The total number of output bits.
        /// </summary>
        int OutputCount { get; }

        /// <summary>
        /// Reads a range of input bits.
        /// </summary>
        /// <param name="startIndex">The index of the first bit to read.</param>
        /// <param name="count">The number of bits to read.</param>
        /// <returns>The value of the bits, where the one at <paramref name="startIndex"/> is the least significant one.</returns>
        BitsValue ReadInputs(int startIndex, int count);

        /// <summary>
        /// Reads a single input bit.
        /// </summary>
        /// <param name="index">The index of the bit.</param>
        bool ReadInput(int index);

        /// <summary>
        /// Writes to a range of output bits.
        /// </summary>
        /// <param name="startIndex">The index of the first bit to write to.</param>
        /// <param name="value">The bits to write, whose least significant bit goes to <paramref name="startIndex"/>. The number of bits to write is determined by its length.</param>
        void WriteOutputs(int startIndex, BitsValue value);

        /// <summary>
        /// Writes to a single output bit.
        /// </summary>
        /// <param name="index">The index of the bit.</param>
        /// <param name="value">The value to write.</param>
        void WriteOutput(int index, bool value);


        /// <summary>
        /// Prints text as is, without adding a line terminator.
        /// </summary>
        /// <param name="msg">The text to print.</param>
        void Print(string msg);

        /// <summary>
        /// Prints text followed by a line terminator.
        /// </summary>
        /// <param name="msg">The text to print.</param>
        void PrintLine(string msg) { Print(msg + "\n"); }

        /// <summary>
        /// Called when a script requests to be run again through the <c>@queueUpdate</c> task.
        /// </summary>
        /// <exception cref="NotImplementedException">The machine does not support queueing updates. This is the default behavior.</exception>
        void QueueUpdate() => throw new NotImplementedException("This machine cannot queue updates");
    }
}
