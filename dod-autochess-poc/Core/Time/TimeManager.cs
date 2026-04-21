namespace dod_autochess_poc.Core.Time;

public class TimeManager : ITime
{
    public float DeltaTime { get; private set; }
    public float TotalTime { get; private set; }
    public uint FrameCount { get; private set; }

    private DateTime _lastTick = DateTime.UtcNow;
    
    public void Tick()
    {
        DateTime now = DateTime.UtcNow;
        DeltaTime = (float)(now - _lastTick).TotalSeconds;
        TotalTime += DeltaTime;
        FrameCount++;
        _lastTick = now;
    }
}