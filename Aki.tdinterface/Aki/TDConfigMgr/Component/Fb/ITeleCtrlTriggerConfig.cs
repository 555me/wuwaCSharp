using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ITeleCtrlTriggerConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ITeleCtrlTriggerConfig Instance;

	public virtual ETeleCtrlTriggerType Type => (ETeleCtrlTriggerType)Instance.Type;

	public static ITeleCtrlTriggerConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.ITeleCtrlTriggerConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITeleCtrlTriggerConfig
		{
			Instance = instance.Value
		};
	}
}
