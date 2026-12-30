namespace SubverseIM.Calculator
{
    internal interface ISkipEnumerator<T> : IEnumerator<T>
    {
        bool Skip(long count);
    }
}
