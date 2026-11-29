using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IMechascoutJavelinTriggerConfig : ITeleCtrlTriggerConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IMechascoutJavelinTriggerConfig Instance;

	public override ETeleCtrlTriggerType Type => (ETeleCtrlTriggerType)Instance.Type;

	public static IMechascoutJavelinTriggerConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IMechascoutJavelinTriggerConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMechascoutJavelinTriggerConfig
		{
			Instance = instance.Value
		};
	}
}
