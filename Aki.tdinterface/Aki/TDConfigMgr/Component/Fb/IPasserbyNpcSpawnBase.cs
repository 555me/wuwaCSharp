using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IPasserbyNpcSpawnBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IPasserbyNpcSpawnBase Instance;

	public virtual EPasserbyNpcSpawnType Type => (EPasserbyNpcSpawnType)Instance.Type;

	public virtual int MaxSpawnCount => Instance.MaxSpawnCount;

	public virtual int? MinDistance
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

	public static IPasserbyNpcSpawnBase Create(Aki.UniverseEditor.Interface.Fbs.Component.IPasserbyNpcSpawnBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPasserbyNpcSpawnBase
		{
			Instance = instance.Value
		};
	}
}
