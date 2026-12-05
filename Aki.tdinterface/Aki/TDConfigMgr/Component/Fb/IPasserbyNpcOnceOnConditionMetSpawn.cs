using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IPasserbyNpcOnceOnConditionMetSpawn : IPasserbyNpcSpawnBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IPasserbyNpcOnceOnConditionMetSpawn Instance;

	private IPasserbyNpcRandomStandGenerate? _SpawnPosCache;

	private bool _SpawnPosInited;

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

	public virtual IPasserbyNpcRandomStandGenerate SpawnPos
	{
		get
		{
			if (_SpawnPosInited)
			{
				return _SpawnPosCache;
			}
			_SpawnPosInited = true;
			_SpawnPosCache = IPasserbyNpcRandomStandGenerate.Create(Instance.SpawnPos);
			return _SpawnPosCache;
		}
	}

	public static IPasserbyNpcOnceOnConditionMetSpawn Create(Aki.UniverseEditor.Interface.Fbs.Component.IPasserbyNpcOnceOnConditionMetSpawn? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPasserbyNpcOnceOnConditionMetSpawn
		{
			Instance = instance.Value
		};
	}
}
