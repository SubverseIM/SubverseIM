
namespace SubverseIM.Calculator;

public static partial class EnumeratorExtensions
{
    public static bool Skip<T>(this IEnumerator<T> enumerator, long count)
    {
        if (enumerator is ISkipEnumerator<T> skipEnumerator) 
        {
            return skipEnumerator.Skip(count);
        }

        for (long i = 0; i < count; i++)
        {
            if (!enumerator.MoveNext())
            {
                return false;
            }
        }

        return true;
    }
}