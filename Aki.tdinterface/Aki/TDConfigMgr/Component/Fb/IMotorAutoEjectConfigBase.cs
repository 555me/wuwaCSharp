using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IMotorAutoEjectConfigBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IMotorAutoEjectConfigBase Instance;

	public virtual EMotorAutoEjectType Type => (EMotorAutoEjectType)Instance.Type;

	public static IMotorAutoEjectConfigBase Create(Aki.UniverseEditor.Interface.Fbs.Component.IMotorAutoEjectConfigBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMotorAutoEjectConfigBase
		{
			Instance = instance.Value
		};
	}
}
