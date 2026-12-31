using LogicScript.Compiling;
using NUnit.Framework;

namespace LogicScript.Tests
{
    [TestFixture(Optimizations.All)]
    [TestFixture(Optimizations.None)]
    internal class TestCompiler(Optimizations Optimizations) : BaseTest
    {
        /// <summary>
        /// Evaluates an expression that can use the registers a = 0x100000000, b = 0x200000000 (40 bits),
        /// c = 0xFFFFFFFF (32 bits) and d = 2 (8 bits). Unlike literals, registers are never constant folded.
        /// </summary>
        private void AssertRegisterExpression(string expr, ulong expected)
        {
            Run($@"
            reg'40 a
            reg'40 b
            reg'32 c
            reg'8 d

            startup
                a = 0x100000000
                b = 0x200000000
                c = 0xFFFFFFFF
                d = 2
                @print {expr}
            end
            ", out var machine, optimizations: Optimizations);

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
            ", out var machine, optimizations: Optimizations);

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
            ", out var machine, optimizations: Optimizations);

            machine.AssertPrinted("4294967295");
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

            Run(source, out var folded, optimizations: Optimizations.All);
            Run(source, out var computed, optimizations: Optimizations.None);

            Assert.AreEqual(computed.Printed, folded.Printed);
        }
    }
}
