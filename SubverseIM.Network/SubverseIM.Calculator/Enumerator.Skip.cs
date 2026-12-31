
using System.Collections;

namespace SubverseIM.Calculator;

public static partial class EnumeratorExtensions
{
    public static bool Skip(this IEnumerator enumerator, long count)
    {
        if (enumerator is ISkipEnumerator skipEnumerator)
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
