using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IPasserbyNpcSelfSpawnCenterPos : IPasserbyNpcSpawnCenterPosBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IPasserbyNpcSelfSpawnCenterPos Instance;

	public override EPasserbyNpcSpawnCenterPosType Type => (EPasserbyNpcSpawnCenterPosType)Instance.Type;

	public static IPasserbyNpcSelfSpawnCenterPos Create(Aki.UniverseEditor.Interface.Fbs.Component.IPasserbyNpcSelfSpawnCenterPos? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPasserbyNpcSelfSpawnCenterPos
		{
			Instance = instance.Value
		};
	}
}
