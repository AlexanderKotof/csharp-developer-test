namespace CSharpDeveloperTest.Task_2.Implementation;

/// <summary>
/// Реализация через встроенный механизм ReaderWriterLockSlim, обладающий нужным функционалом
/// (читатели не блочат друг друга, писатели блокируют объект для всех остальных)
/// </summary>
public static class CounterServer
{
    private static int _count = 0;
    private static readonly ReaderWriterLockSlim Locker = new ReaderWriterLockSlim();

    public static int GetCount()
    {
        Locker.EnterReadLock();
        try
        {
            return _count;
        }
        finally
        {
            Locker.ExitReadLock();
        }
    }

    public static void AddToCount(int value)
    {
        Locker.EnterWriteLock();
        try
        {
            _count += value;
        }
        finally
        {
            Locker.ExitWriteLock();
        }
    }
}
