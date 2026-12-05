using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IMechascoutExplosiveBarrelTriggerConfig : ITeleCtrlTriggerConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IMechascoutExplosiveBarrelTriggerConfig Instance;

	public override ETeleCtrlTriggerType Type => (ETeleCtrlTriggerType)Instance.Type;

	public static IMechascoutExplosiveBarrelTriggerConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IMechascoutExplosiveBarrelTriggerConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMechascoutExplosiveBarrelTriggerConfig
		{
			Instance = instance.Value
		};
	}
}
