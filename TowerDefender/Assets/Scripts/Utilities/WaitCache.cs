using System.Collections.Generic;
using UnityEngine;

// Shared WaitForSeconds instances. `yield return new WaitForSeconds(x)` allocates every time;
// in loops that run per shot, per spawn or per spell tick that garbage adds up to GC stutters.
// A WaitForSeconds holds no state while waiting, so one instance can serve any number of coroutines.
public static class WaitCache
{
    private static readonly Dictionary<float, WaitForSeconds> _waits = new Dictionary<float, WaitForSeconds>();

    public static WaitForSeconds Seconds(float seconds)
    {
        if (!_waits.TryGetValue(seconds, out WaitForSeconds wait))
        {
            wait = new WaitForSeconds(seconds);
            _waits[seconds] = wait;
        }
        return wait;
    }
}
