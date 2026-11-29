using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IMotorAutoEjectPositionEntityConfig : IMotorAutoEjectConfigBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IMotorAutoEjectPositionEntityConfig Instance;

	public override EMotorAutoEjectType Type => (EMotorAutoEjectType)Instance.Type;

	public virtual int EntityId => Instance.EntityId;

	public static IMotorAutoEjectPositionEntityConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IMotorAutoEjectPositionEntityConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMotorAutoEjectPositionEntityConfig
		{
			Instance = instance.Value
		};
	}
}
