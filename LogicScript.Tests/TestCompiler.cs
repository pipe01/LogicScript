using System.Linq;
using LogicScript.Compiling;
using NUnit.Framework;

namespace LogicScript.Tests
{
    [TestFixture(Optimizations.All)]
    [TestFixture(Optimizations.None)]
    internal class TestCompiler(Optimizations Optimizations) : BaseTest
    {
        private readonly TestRunOptions RunOptions = new(Optimizations: Optimizations);

        /// <summary>
        /// Evaluates an expression that can use the registers a = 0x100000000, b = 0x200000000 (40 bits),
        /// c = 0xFFFFFFFF (32 bits), d = 2 (8 bits) and e = 0xFFFFFFFFFFFFFFF0 (64 bits). Unlike literals, registers are never constant folded.
        /// </summary>
        private void AssertRegisterExpression(string expr, ulong expected)
        {
            Run($@"
            reg'40 a
            reg'40 b
            reg'32 c
            reg'8 d
            reg'64 e

            startup
                a = 0x100000000
                b = 0x200000000
                c = 0xFFFFFFFF
                d = 2
                e = 0xFFFFFFFFFFFFFFF0
                @print {expr}
            end
            ", out var machine, RunOptions);

            machine.AssertPrinted(expected.ToString());
        }

        [Test]
        [TestCase("a == 0", 0UL)]
        [TestCase("a == a", 1UL)]
        [TestCase("a == b", 0UL)]
        [TestCase("a != 0", 1UL)]
        [TestCase("a != b", 1UL)]
        [TestCase("b > a", 1UL)]
        [TestCase("a > b", 0UL)]
        [TestCase("a < b", 1UL)]
        [TestCase("b < a", 0UL)]
        [TestCase("a > d", 1UL)]
        [TestCase("d < a", 1UL)]
        public void ComparisonsUseAllOperandBits(string expr, ulong expected)
        {
            AssertRegisterExpression(expr, expected);
        }

        [Test]
        [TestCase("c % 10", 5UL)]
        [TestCase("0xFFFFFFFF % 10", 5UL)]
        [TestCase("0xFFFFFFFFFFFFFFFF % 10", 5UL)]
        public void ModulusIsUnsigned(string expr, ulong expected)
        {
            AssertRegisterExpression(expr, expected);
        }

        [Test]
        [TestCase("1 && d", 1UL)]
        [TestCase("d && d", 1UL)]
        [TestCase("d && 0", 0UL)]
        [TestCase("0 || d", 1UL)]
        [TestCase("d || 0", 1UL)]
        [TestCase("0 || 0", 0UL)]
        [TestCase("(1 && d) == 1", 1UL)]
        [TestCase("1 && a", 1UL)]
        [TestCase("0 || a", 1UL)]
        public void LogicalOperatorsReturnSingleBit(string expr, ulong expected)
        {
            AssertRegisterExpression(expr, expected);
        }

        [Test]
        [TestCase("c + 1", 0x100000000UL)]
        [TestCase("c + c", 0x1FFFFFFFEUL)]
        [TestCase("0xFFFFFFFF + 1", 0x100000000UL)]
        public void AdditionKeepsCarryPast32Bits(string expr, ulong expected)
        {
            AssertRegisterExpression(expr, expected);
        }

        [Test]
        [TestCase("(a)'8", 0UL)]
        [TestCase("(a + 5)'8", 5UL)]
        [TestCase("(d)'40", 2UL)]
        [TestCase("(5)'64", 5UL)]
        [TestCase("(5)'40 + 1", 6UL)]
        [TestCase("a{0,8}", 0UL)]
        [TestCase("a{32,1}", 1UL)]
        [TestCase("0xFFFFFFFFFF{4,4}", 15UL)]
        [TestCase("d ? a : 1", 0x100000000UL)]
        [TestCase("d ? 1 : a", 1UL)]
        public void MixedIntegerSizes(string expr, ulong expected)
        {
            AssertRegisterExpression(expr, expected);
        }

        [Test]
        public void ForLoopToZeroDoesNotRun()
        {
            Run(@"
            startup
                for $i to 0
                    @print $i
                end
                @print 123
            end
            ", out var machine, RunOptions);

            machine.AssertPrinted("123");
        }

        [Test]
        public void ForLoopWithLongVariable()
        {
            Run(@"
            startup
                local $j'64 = 0
                for $i from 0x1_0000_0000 - 10 to 0x1_0000_0000
                    $j = $i
                end
                @print $j
            end
            ", out var machine, RunOptions with { StatementLimit = 1000 });

            machine.AssertPrinted("4294967295");
        }

        [Test]
        [TestCase(2)]
        [TestCase(3)]
        [TestCase(4)]
        [TestCase(8)]
        public void ForLoopVariableCanIndexWholeVector(int length)
        {
            Run($@"
            reg'8 v[{length}]

            startup
                for $i to {length}
                    v[$i] = $i
                    @print v[$i]
                end
            end
            ", out var machine, RunOptions);

            machine.AssertPrinted(Enumerable.Range(0, length).Select(i => i.ToString()).ToArray());
        }

        [Test]
        public void ForLoopVariableFitsLargestValue()
        {
            Run(@"
            reg'3 v

            startup
                for $i to 8
                    v = $i
                end
                @print v
            end
            ", out var machine, RunOptions);

            machine.AssertPrinted("7");
        }

        [Test]
        [TestCase("a % 10", 6UL)]
        [TestCase("(a + 7) % 10", 3UL)]
        [TestCase("0x100000000 % 10", 6UL)]
        [TestCase("d % a", 2UL)]
        public void ModulusUsesAllOperandBits(string expr, ulong expected)
        {
            AssertRegisterExpression(expr, expected);
        }

        [Test]
        [TestCase("e + 1", 0xFFFFFFFFFFFFFFF1UL)]
        [TestCase("e + 16", 0UL)]
        [TestCase("(e + 1)'64", 0xFFFFFFFFFFFFFFF1UL)]
        [TestCase("e * 1", 0xFFFFFFFFFFFFFFF0UL)]
        [TestCase("e * 2", 0xFFFFFFFFFFFFFFE0UL)]
        [TestCase("a * a", 0UL)]
        public void ArithmeticWrapsAt64Bits(string expr, ulong expected)
        {
            AssertRegisterExpression(expr, expected);
        }

        [Test]
        [TestCase("$x'40", 40, "$x", "f(3)", 3UL)]
        [TestCase("$x'40", 40, "$x", "f(d)", 2UL)]
        [TestCase("$x'40", 40, "$x", "f(a)", 0x100000000UL)]
        [TestCase("$x'8, $y'40", 48, "$x + $y", "f(d, 3)", 5UL)]
        [TestCase("$x'8, $y'40", 48, "$x + $y", "f(3, a)", 0x100000003UL)]
        [TestCase("$x'8", 40, "$x", "f(3)", 3UL)]
        [TestCase("$x'8", 40, "$x", "f(d)", 2UL)]
        [TestCase("$x'8", 40, "$x", "f(d) + a", 0x100000002UL)]
        [TestCase("", 40, "5", "f()", 5UL)]
        [TestCase("$x'8", 8, "$x", "f(d)", 2UL)]
        public void FunctionCallsConvertIntegerSizes(string parameters, int resultSize, string result, string call, ulong expected)
        {
            Run($@"
            reg'40 a
            reg'8 d

            def'{resultSize} f({parameters})
                return {result}
            end

            startup
                a = 0x100000000
                d = 2
                @print {call}
            end
            ", out var machine, RunOptions);

            machine.AssertPrinted(expected.ToString());
        }

        [Test]
        [TestCase("3", "3")]
        [TestCase("8", "3")]
        [TestCase("0x100000000", "3")]
        [TestCase("0x100000001", "3")]
        [TestCase("a", "3")]
        [TestCase("a", "d")]
        public void ForLoopStartingPastEndDoesNotRun(string from, string to)
        {
            Run($@"
            reg'40 a
            reg'8 d

            startup
                a = 0x100000000
                d = 2
                for $i from {from} to {to}
                    @print $i
                end
                @print 123
            end
            ", out var machine, RunOptions);

            machine.AssertPrinted("123");
        }

        [Test]
        public void ForLoopWithShortStartAndLongEnd()
        {
            Run(@"
            reg'40 a
            reg'32 c

            startup
                a = 0x100000000
                c = 0xFFFFFFFE
                for $i from c to a
                    @print $i
                end
            end
            ", out var machine, RunOptions);

            machine.AssertPrinted("4294967294", "4294967295");
        }
    }

    internal class TestConstantFolding : BaseTest
    {
        [Test]
        [TestCase("5 - 6")]
        [TestCase("0xFFFFFFFF + 1")]
        [TestCase("0xFFFFFFFF * 2")]
        [TestCase("0xFFFFFFFF * 0xFFFFFFFF")]
        public void FoldingDoesNotChangeResult(string expr)
        {
            var source = $@"
            startup
                @print {expr}
            end
            ";

            Run(source, out var folded, new(Optimizations: Optimizations.All));
            Run(source, out var computed, new(Optimizations: Optimizations.None));

            Assert.AreEqual(computed.Printed, folded.Printed);
        }
    }
}
