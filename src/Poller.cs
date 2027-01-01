using System;
using System.Threading.Tasks;

namespace WindowsIsland
{
    // Reads something slow (the disk, the registry, the process list) off the window's thread and hands the answer back to
    // it, so a sleeping disk never stalls the animation. One read at a time; an answer that arrives after Cancel is dropped.
    // Run and Cancel are called on the window's thread.
    sealed class Poller
    {
        int generation;
        bool busy;

        public void Cancel()
        {
            generation++;
        }

        public async void Run<T>(Func<T> read, Action<T> apply)
        {
            if (busy) return;
            busy = true;
            int mine = generation;
            try
            {
                T result = await Task.Run(read);
                if (mine == generation) apply(result);
            }
            catch (Exception ex)
            {
                Diagnostics.LogThrottled("Background reading", ex); // Tried again on the next tick
            }
            finally
            {
                busy = false;
            }
        }
    }
}
