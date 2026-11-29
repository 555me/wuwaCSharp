using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IPasserbyNpcSpawnCenterPosBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IPasserbyNpcSpawnCenterPosBase Instance;

	public virtual EPasserbyNpcSpawnCenterPosType Type => (EPasserbyNpcSpawnCenterPosType)Instance.Type;

	public static IPasserbyNpcSpawnCenterPosBase Create(Aki.UniverseEditor.Interface.Fbs.Component.IPasserbyNpcSpawnCenterPosBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPasserbyNpcSpawnCenterPosBase
		{
			Instance = instance.Value
		};
	}
}
