using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ISystemModuleDataSyncData
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ISystemModuleDataSyncData Instance;

	public virtual ESyncDataSystemType Type => (ESyncDataSystemType)Instance.Type;

	public static ISystemModuleDataSyncData Create(Aki.UniverseEditor.Interface.Fbs.Component.ISystemModuleDataSyncData? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISystemModuleDataSyncData
		{
			Instance = instance.Value
		};
	}
}
