namespace CSharpScript.Game.Module.AdventureGuide;

public class DetectionRecord<T> where T : struct
{
	private readonly T? ConfInternal;

	public bool IsLock;

	public long? RefreshTime = 0L;

	public bool IsTargeting;

	public T Conf => ConfInternal.Value;

	public DetectionRecord(in T conf, bool isLock, long? refreshTime)
	{
		IsLock = isLock;
		RefreshTime = refreshTime;
		ConfInternal = conf;
	}
}
