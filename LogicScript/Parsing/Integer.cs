namespace LogicScript.Parsing
{
    internal enum Integer
    {
        Int,
        Long,
    }

    internal static class IntegerExtensions
    {
        public static Integer Largest(this Integer a, Integer b) => a == Integer.Long || b == Integer.Long ? Integer.Long : Integer.Int;
    }
}