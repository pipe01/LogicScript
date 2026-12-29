using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using LogicScript.Data;
using LogicScript.Parsing.Structures;

namespace LogicScript.Testing.Results
{
    /// <summary>
    /// The result of running a test case.
    /// </summary>
    public abstract class CaseResult
    {
        /// <summary>
        /// The test case that was run.
        /// </summary>
        public TestCase TestCase { get; }

        /// <summary>
        /// The text printed by the script while running the test case.
        /// </summary>
        public IReadOnlyCollection<string> PrintedLines { get; }

        /// <summary>
        /// Whether the test case passed.
        /// </summary>
        public abstract bool Success { get; }

        internal CaseResult(TestCase testCase, IReadOnlyCollection<string> printedLines)
        {
            this.TestCase = testCase;
            this.PrintedLines = printedLines;
        }
    }

    /// <summary>
    /// The result of a test case in which all steps passed.
    /// </summary>
    public sealed class SuccessStepResult : CaseResult
    {
        /// <inheritdoc/>
        public override bool Success => true;

        internal SuccessStepResult(TestCase testCase, IReadOnlyCollection<string> printedLines) : base(testCase, printedLines)
        {
        }
    }

    /// <summary>
    /// The result of a test case in which a step's outputs didn't match the expected ones.
    /// </summary>
    public sealed class FailedStepCaseResult : CaseResult
    {
        /// <inheritdoc/>
        public override bool Success => false;

        /// <summary>
        /// The number of the step that failed, starting from 1.
        /// </summary>
        public int StepIndex { get; }

        /// <summary>
        /// The step that failed.
        /// </summary>
        public CaseStep Step { get; }

        /// <summary>
        /// The source code of the step that failed.
        /// </summary>
        public string StepSource { get; }

        /// <summary>
        /// The expected values for all of the outputs and registers that the step checks.
        /// </summary>
        public IDictionary<MachinePortInfo, BitsValue[]> ExpectedOutputs { get; }

        /// <summary>
        /// The actual values of the outputs and registers that didn't match the expected ones.
        /// </summary>
        public IDictionary<MachinePortInfo, BitsValue[]> MismatchedOutputs { get; }

        internal FailedStepCaseResult(TestCase testCase, IReadOnlyCollection<string> printedLines, int stepIndex, CaseStep step, string stepSource, IDictionary<MachinePortInfo, BitsValue[]> expectedOutputs, IDictionary<MachinePortInfo, BitsValue[]> mismatchedOutputs) : base(testCase, printedLines)
        {
            this.StepIndex = stepIndex;
            this.Step = step;
            this.StepSource = stepSource;
            this.ExpectedOutputs = expectedOutputs;
            this.MismatchedOutputs = mismatchedOutputs;
        }

        /// <summary>
        /// Returns a multiline message that describes the failure, including the expected and actual values.
        /// </summary>
        public string GetFailureString()
        {
            if (Success) throw new InvalidOperationException("Test was successful");

            var msg = new StringBuilder();
            msg.AppendLine($"Failed on step {StepIndex} at {Step.Span.Start.FileName}:{Step.Span.Start}");

            var mismatches = MismatchedOutputs.Keys.ToArray();

            msg.AppendLine($"            Step: {StepSource.Trim()}");
            msg.AppendLine($" Expected output: {FormatIO(ExpectedOutputs, mismatches)}");
            msg.AppendLine($"      Got output: {FormatIO(MismatchedOutputs, mismatches)}");

            return msg.ToString();

            static string FormatIO(IDictionary<MachinePortInfo, BitsValue[]> values, IEnumerable<MachinePortInfo> keys)
            {
                return string.Join(' ', keys.Select(k => $"{k.Name}({string.Join(", ", values[k])})").ToArray());
            }
        }
    }

    /// <summary>
    /// The result of a test case that was stopped because it reached an execution limit.
    /// </summary>
    public sealed class LimitReachedCaseResult : CaseResult
    {
        /// <inheritdoc/>
        public override bool Success => false;

        /// <summary>
        /// The number of steps that were run before reaching the limit.
        /// </summary>
        public int StepsRan { get; }

        internal LimitReachedCaseResult(TestCase testCase, IReadOnlyCollection<string> printedLines, int stepsRan) : base(testCase, printedLines)
        {
            this.StepsRan = stepsRan;
        }
    }
}