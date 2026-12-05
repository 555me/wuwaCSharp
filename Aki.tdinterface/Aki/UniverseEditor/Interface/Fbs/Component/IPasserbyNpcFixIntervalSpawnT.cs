namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPasserbyNpcFixIntervalSpawnT
{
	public EPasserbyNpcSpawnType Type { get; set; }

	public int MaxSpawnCount { get; set; }

	public int MinDistance { get; set; }

	public float Interval { get; set; }

	public byte NullMask { get; set; }

	public IPasserbyNpcFixIntervalSpawnT()
	{
		Type = EPasserbyNpcSpawnType.FixInterval;
		MaxSpawnCount = 0;
		MinDistance = 0;
		Interval = 0f;
		NullMask = 0;
	}
}
