namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPasserbyNpcSpawnBaseT
{
	public EPasserbyNpcSpawnType Type { get; set; }

	public int MaxSpawnCount { get; set; }

	public int MinDistance { get; set; }

	public byte NullMask { get; set; }

	public IPasserbyNpcSpawnBaseT()
	{
		Type = EPasserbyNpcSpawnType.FixInterval;
		MaxSpawnCount = 0;
		MinDistance = 0;
		NullMask = 0;
	}
}
