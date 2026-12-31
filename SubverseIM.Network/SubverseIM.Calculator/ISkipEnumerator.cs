
using System.Collections;

namespace SubverseIM.Calculator;

internal interface ISkipEnumerator :
    IEnumerator
{
    bool Skip(long count);
}

internal interface ISkipEnumerator<T> :
    IEnumerator<T>, ISkipEnumerator
{
}
