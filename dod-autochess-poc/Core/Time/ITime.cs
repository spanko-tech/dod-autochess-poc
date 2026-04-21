namespace dod_autochess_poc.Core.Time;

public interface ITime
{
    float DeltaTime { get; }
    float TotalTime { get; }
    uint FrameCount { get; }
}