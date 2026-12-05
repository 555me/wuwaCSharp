using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IPasserbyNpcSpawnCountOverride
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IPasserbyNpcSpawnCountOverride Instance;

	public virtual int? PcSpawnCount
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.PcSpawnCount;
		}
	}

	public virtual int? MobileSpawnCount
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.MobileSpawnCount;
		}
	}

	public static IPasserbyNpcSpawnCountOverride Create(Aki.UniverseEditor.Interface.Fbs.Component.IPasserbyNpcSpawnCountOverride? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPasserbyNpcSpawnCountOverride
		{
			Instance = instance.Value
		};
	}
}
