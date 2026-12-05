using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IMotorAutoEjectNextHookConfig : IMotorAutoEjectConfigBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IMotorAutoEjectNextHookConfig Instance;

	public override EMotorAutoEjectType Type => (EMotorAutoEjectType)Instance.Type;

	public virtual int EntityId => Instance.EntityId;

	public static IMotorAutoEjectNextHookConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IMotorAutoEjectNextHookConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMotorAutoEjectNextHookConfig
		{
			Instance = instance.Value
		};
	}
}
