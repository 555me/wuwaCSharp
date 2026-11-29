namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPasserbyNpcOnceOnConditionMetSpawnT
{
	public EPasserbyNpcSpawnType Type { get; set; }

	public int MaxSpawnCount { get; set; }

	public int MinDistance { get; set; }

	public IPasserbyNpcRandomStandGenerateT SpawnPos { get; set; }

	public byte NullMask { get; set; }

	public IPasserbyNpcOnceOnConditionMetSpawnT()
	{
		Type = EPasserbyNpcSpawnType.FixInterval;
		MaxSpawnCount = 0;
		MinDistance = 0;
		SpawnPos = null;
		NullMask = 0;
	}
}
