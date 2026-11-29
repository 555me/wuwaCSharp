using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IDynamicLevelPlayTypeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IDynamicLevelPlayTypeBase Instance;

	public virtual EDynamicLevelPlayType Type => (EDynamicLevelPlayType)Instance.Type;

	public static IDynamicLevelPlayTypeBase Create(Aki.UniverseEditor.Interface.Fbs.Component.IDynamicLevelPlayTypeBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDynamicLevelPlayTypeBase
		{
			Instance = instance.Value
		};
	}
}
