using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IPasserbyNpcFixIntervalSpawn : IPasserbyNpcSpawnBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IPasserbyNpcFixIntervalSpawn Instance;

	public override EPasserbyNpcSpawnType Type => (EPasserbyNpcSpawnType)Instance.Type;

	public override int MaxSpawnCount => Instance.MaxSpawnCount;

	public override int? MinDistance
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.MinDistance;
		}
	}

	public virtual float Interval => Instance.Interval;

	public static IPasserbyNpcFixIntervalSpawn Create(Aki.UniverseEditor.Interface.Fbs.Component.IPasserbyNpcFixIntervalSpawn? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPasserbyNpcFixIntervalSpawn
		{
			Instance = instance.Value
		};
	}
}
