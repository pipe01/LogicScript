using Antlr4.Runtime.Misc;
using LogicScript.Data;
using LogicScript.Parsing.Structures;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace LogicScript.Parsing
{
    /// <summary>
    /// The values that <see cref="Error.Code"/> can have.
    /// </summary>
    public static class ErrorCodes
    {
        /// <summary>
        /// A port's vector length is zero.
        /// </summary>
        public const int VectorLengthGreaterZero = 1;

        /// <summary>
        /// A constant or port uses a name that is already taken by a constant.
        /// </summary>
        public const int DuplicateConstant = 2;

        /// <summary>
        /// A constant's value is not a constant expression.
        /// </summary>
        public const int ConstValueRequired = 3;

        /// <summary>
        /// A <c>when</c> block has no condition.
        /// </summary>
        public const int WhenConditionMissing = 4;

        /// <summary>
        /// An <c>assign</c> block does not contain an assignment.
        /// </summary>
        public const int AssignmentRequired = 5;

        /// <summary>
        /// A function does not return a value.
        /// </summary>
        public const int FunctionReturnRequired = 6;

        /// <summary>
        /// A port declaration has no name.
        /// </summary>
        public const int PortNameMissing = 7;

        /// <summary>
        /// A port uses a name that is already taken by another port.
        /// </summary>
        public const int DuplicateDeclaration = 8;

        /// <summary>
        /// There is already a function with the same name.
        /// </summary>
        public const int FunctionAlreadyDefined = 9;

        /// <summary>
        /// The target of an assignment cannot be written to, e.g. an input.
        /// </summary>
        public const int AssignmentTargetNotWritable = 10;

        /// <summary>
        /// A loop never ends. This is reported as a warning.
        /// </summary>
        public const int InfiniteLoop = 11;

        /// <summary>
        /// A local is declared with neither a size nor an initial value.
        /// </summary>
        public const int LocalSizeOrValueRequired = 12;

        /// <summary>
        /// There is already a local with the same name in the same block.
        /// </summary>
        public const int DuplicateLocal = 13;

        /// <summary>
        /// A <c>break</c> statement is used outside of a loop.
        /// </summary>
        public const int BreakOutsideLoop = 14;

        /// <summary>
        /// A <c>return</c> statement is used outside of a function.
        /// </summary>
        public const int ReturnOutsideFunction = 15;

        /// <summary>
        /// A <c>return</c> statement has no value.
        /// </summary>
        public const int ReturnValueMissing = 16;

        /// <summary>
        /// An expression has more bits than its target can hold, or a bit size is outside of the allowed range.
        /// </summary>
        public const int ExpressionTooLarge = 17;

        /// <summary>
        /// A constant expression references something other than a constant.
        /// </summary>
        public const int ConstantReferenceRequired = 18;

        /// <summary>
        /// An expression references a port that cannot be read from, e.g. an output.
        /// </summary>
        public const int ExpressionReferenceNotReadable = 19;

        /// <summary>
        /// A slice has no offset.
        /// </summary>
        public const int IndexerOffsetMissing = 20;

        /// <summary>
        /// A slice has a length of zero.
        /// </summary>
        public const int SliceLengthZero = 21;

        /// <summary>
        /// A slice starts past the end of its operand.
        /// </summary>
        public const int SliceOffsetOutOfBounds = 22;

        /// <summary>
        /// A slice ends past the end of its operand, or a port that is not a vector is being indexed.
        /// </summary>
        public const int SliceOutOfBounds = 23;

        /// <summary>
        /// A built-in function is called without an operand.
        /// </summary>
        public const int OperandRequired = 24;

        /// <summary>
        /// A built-in function that takes a single parameter is called with more than one.
        /// </summary>
        public const int SingleParameterRequired = 25;

        /// <summary>
        /// The operator is not implemented yet.
        /// </summary>
        public const int OperatorNotImplemented = 26;

        /// <summary>
        /// The function being called does not exist.
        /// </summary>
        public const int FunctionNotFound = 27;

        /// <summary>
        /// A function is called with the wrong number of arguments.
        /// </summary>
        public const int FunctionArgumentCountMismatch = 28;

        /// <summary>
        /// There is no port with the given name.
        /// </summary>
        public const int UnknownPort = 29;

        /// <summary>
        /// A vector port is used without an index.
        /// </summary>
        public const int VectoredPortRequiresIndex = 30;

        /// <summary>
        /// The local being referenced has not been declared.
        /// </summary>
        public const int LocalNotDeclared = 31;

        /// <summary>
        /// A test case step sets an input or register that does not exist.
        /// </summary>
        public const int UnknownInputPort = 32;

        /// <summary>
        /// A test case step checks an output or register that does not exist.
        /// </summary>
        public const int UnknownOutputPort = 33;

        /// <summary>
        /// A test case step has fewer values than the port's vector length.
        /// </summary>
        public const int PortVectorTooShort = 34;

        /// <summary>
        /// A test case step has more values than the port's vector can hold.
        /// </summary>
        public const int PortVectorTooLong = 35;

        /// <summary>
        /// A value in a test case step has more bits than its port.
        /// </summary>
        public const int PortValueTooLarge = 36;

        /// <summary>
        /// The first step in a test case is a repetition, so there is no previous step to repeat.
        /// </summary>
        public const int FirstStepCannotRepeat = 37;

        /// <summary>
        /// A test case step does not declare its outputs.
        /// </summary>
        public const int OutputsMissing = 38;

        /// <summary>
        /// A port in a test case step has no value.
        /// </summary>
        public const int PortValueMissing = 39;

        /// <summary>
        /// A test case step contains the same port more than once.
        /// </summary>
        public const int DuplicatePort = 40;

        /// <summary>
        /// An input, output or register is declared after a code block.
        /// </summary>
        public const int WrongIODeclarationOrder = 41;
    }

    internal class ErrorSink : IReadOnlyList<Error>
    {
        public Error this[int index] => Errors[index];

        public int Count => Errors.Count;

        internal bool HasANTLRError = false;

        private readonly IList<Error> Errors = [];

        public void AddError(string msg, SourceSpan span, bool isFatal = false, bool isANTLR = false, Severity severity = Severity.Error, object? data = null)
            => AddError(0, msg, span, isFatal, isANTLR, severity, data);

        public void AddError(int code, string msg, SourceSpan span, bool isFatal = false, bool isANTLR = false, Severity severity = Severity.Error, object? data = null)
        {
            if (isANTLR)
            {
                if (!HasANTLRError)
                    HasANTLRError = true;
                else
                    goto exit;
            }

            Errors.Add(new Error(code, msg, span, severity, isANTLR, data));

        exit:
            if (isFatal)
                throw new ParseCanceledException();
        }

        public void AddError(string msg, ICodeNode node, bool isFatal = false, bool isANTLR = false, Severity severity = Severity.Error, object? data = null)
            => AddError(0, msg, node, isFatal, isANTLR, severity, data);

        public void AddError(int code, string msg, ICodeNode node, bool isFatal = false, bool isANTLR = false, Severity severity = Severity.Error, object? data = null)
        {
            if (isANTLR)
            {
                if (!HasANTLRError)
                    HasANTLRError = true;
                else
                    goto exit;
            }

            if (!Errors.Any(o => o.Node == node))
            {
                Errors.Add(new Error(code, msg, node, severity, isANTLR, data));
            }

        exit:
            if (isFatal)
                throw new ParseCanceledException();
        }

        public IEnumerator<Error> GetEnumerator() => Errors.GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => Errors.GetEnumerator();

        public void AddVectorLengthGreaterZero(SourceSpan span) => AddError(ErrorCodes.VectorLengthGreaterZero, "Vector length must be greater than zero", span);
        public void AddDuplicateConstant(string name, int previousLine, SourceSpan span) => AddError(ErrorCodes.DuplicateConstant, $"The name '{name}' is already taken by previous constant at line {previousLine}", span);
        public void AddConstValueRequired(ICodeNode node) => AddError(ErrorCodes.ConstValueRequired, "Const declarations must have a constant value", node);
        public void AddWhenConditionMissing(SourceSpan span) => AddError(ErrorCodes.WhenConditionMissing, "Missing 'when' condition", span);
        public void AddAssignmentRequired(SourceSpan span) => AddError(ErrorCodes.AssignmentRequired, "Assignment block must contain an assignment", span);
        public void AddFunctionReturnRequired(SourceSpan span) => AddError(ErrorCodes.FunctionReturnRequired, "Function must return a value", span);
        public void AddPortNameMissing(SourceSpan span) => AddError(ErrorCodes.PortNameMissing, "Missing port name", span);
        public void AddDuplicateDeclaration(string name, int previousLine, SourceSpan span) => AddError(ErrorCodes.DuplicateDeclaration, $"The name '{name}' is already taken by previous declaration at line {previousLine}", span);
        public void AddFunctionAlreadyDefined(string name, SourceSpan span) => AddError(ErrorCodes.FunctionAlreadyDefined, $"Function \"{name}\" already defined", span);
        public void AddAssignmentTargetNotWritable(SourceSpan span) => AddError(ErrorCodes.AssignmentTargetNotWritable, "The left hand side of an assignment must be writable", span);
        public void AddInfiniteLoop(SourceSpan span) => AddError(ErrorCodes.InfiniteLoop, "Infinite loop detected", span, severity: Severity.Warning);
        public void AddLocalSizeOrValueRequired(SourceSpan span) => AddError(ErrorCodes.LocalSizeOrValueRequired, "You must specify a local's size or initialize it", span, isFatal: true);
        public void AddDuplicateLocal(string name, int previousLine, SourceSpan span) => AddError(ErrorCodes.DuplicateLocal, $"Identifier {name} already taken by declaration at line {previousLine}", span);
        public void AddBreakOutsideLoop(SourceSpan span) => AddError(ErrorCodes.BreakOutsideLoop, "Break statements can only be used inside loops", span);
        public void AddReturnOutsideFunction(SourceSpan span) => AddError(ErrorCodes.ReturnOutsideFunction, "Cannot return outside of a function", span);
        public void AddReturnValueMissing(SourceSpan span) => AddError(ErrorCodes.ReturnValueMissing, "Missing return value", span);
        public void AddExpressionTooLarge(int expressionSize, int maxSize, ICodeNode node, Severity severity) => AddError(ErrorCodes.ExpressionTooLarge, $"Cannot implicitly truncate a {expressionSize} bits long number into {maxSize} bits", node, data: maxSize, severity: severity);
        public void AddConstantReferenceRequired(SourceSpan span) => AddError(ErrorCodes.ConstantReferenceRequired, "You can only reference constants from other constants", span, isFatal: true);
        public void AddExpressionReferenceNotReadable(SourceSpan span) => AddError(ErrorCodes.ExpressionReferenceNotReadable, "An identifier in an expression must be readable", span);
        public void AddIndexerOffsetMissing(SourceSpan span) => AddError(ErrorCodes.IndexerOffsetMissing, "Missing indexer offset", span);
        public void AddSliceLengthZero(SourceSpan span) => AddError(ErrorCodes.SliceLengthZero, "Slice length cannot be zero", span);
        public void AddSliceOffsetOutOfBounds(SourceSpan span) => AddError(ErrorCodes.SliceOffsetOutOfBounds, "Offset is out of bounds", span);
        public void AddSliceOutOfBounds(SourceSpan span) => AddError(ErrorCodes.SliceOutOfBounds, "Slice is out of bounds", span);
        public void AddOperandRequired(string name, SourceSpan span) => AddError(ErrorCodes.OperandRequired, $"{name} requires an operand", span);
        public void AddSingleParameterRequired(string name, SourceSpan span) => AddError(ErrorCodes.SingleParameterRequired, $"{name} takes a single parameter", span);
        public void AddOperatorNotImplemented(string operatorName, SourceSpan span) => AddError(ErrorCodes.OperatorNotImplemented, $"The {operatorName} operator is not yet implemented", span);
        public void AddFunctionNotFound(string name, SourceSpan span) => AddError(ErrorCodes.FunctionNotFound, $"Function \"{name}\" not found", span);
        public void AddFunctionArgumentCountMismatch(string name, int expected, int actual, SourceSpan span) => AddError(ErrorCodes.FunctionArgumentCountMismatch, $"Function \"{name}\" takes {expected} parameter(s) but {actual} were given", span);
        public void AddUnknownPort(string name, SourceSpan span) => AddError(ErrorCodes.UnknownPort, $"Unknown port '{name}'", span);
        public void AddVectoredPortRequiresIndex(SourceSpan span) => AddError(ErrorCodes.VectoredPortRequiresIndex, "Vectored port must be indexed", span);
        public void AddLocalNotDeclared(string name, SourceSpan span) => AddError(ErrorCodes.LocalNotDeclared, $"Local variable {name} is not declared", span);
        public void AddUnknownInputPort(string name, SourceSpan span) => AddError(ErrorCodes.UnknownInputPort, $"Unknown input port '{name}'", span);
        public void AddUnknownOutputPort(string name, SourceSpan span) => AddError(ErrorCodes.UnknownOutputPort, $"Unknown output port '{name}'", span);
        public void AddPortVectorTooShort(SourceSpan span) => AddError(ErrorCodes.PortVectorTooShort, "Not enough values to fill port vector", span);
        public void AddPortVectorTooLong(SourceSpan span) => AddError(ErrorCodes.PortVectorTooLong, "Too many values for port vector", span);
        public void AddPortValueTooLarge(SourceSpan span) => AddError(ErrorCodes.PortValueTooLarge, "Value doesn't fit in port", span);
        public void AddFirstStepCannotRepeat(SourceSpan span) => AddError(ErrorCodes.FirstStepCannotRepeat, "The first step on a case must not be a repetition", span);
        public void AddOutputsMissing(SourceSpan span) => AddError(ErrorCodes.OutputsMissing, "Missing outputs declaration", span);
        public void AddPortValueMissing(SourceSpan span) => AddError(ErrorCodes.PortValueMissing, "Missing port value", span);
        public void AddDuplicatePort(SourceSpan span) => AddError(ErrorCodes.DuplicatePort, "Duplicate port", span);
        public void AddBitLengthTooSmall(int bitLength, SourceSpan span) => AddError(ErrorCodes.ExpressionTooLarge, $"All bit lengths {bitLength} must be more than zero", span);
        public void AddBitLengthTooLarge(int bitLength, SourceSpan span) => AddError(ErrorCodes.ExpressionTooLarge, $"All bit lengths {bitLength} must be less than or equal to {BitsValue.BitSize}", span);
        public void AddCannotIndexNonVector(SourceSpan span) => AddError(ErrorCodes.SliceOutOfBounds, "Cannot index into non-vector port", span);
        public void AddWrongIODeclarationOrder(SourceSpan span) => AddError(ErrorCodes.WrongIODeclarationOrder, "Inputs, outputs and registers must be declared before any code blocks", span);
    }
}
