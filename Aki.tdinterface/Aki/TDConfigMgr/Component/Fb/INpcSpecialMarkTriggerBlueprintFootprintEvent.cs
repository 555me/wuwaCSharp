using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class INpcSpecialMarkTriggerBlueprintFootprintEvent : INpcSpecialMarkBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.INpcSpecialMarkTriggerBlueprintFootprintEvent Instance;

	public override ESpecialNpcMarkType Type => (ESpecialNpcMarkType)Instance.Type;

	public virtual string ConfigDa => Instance.ConfigDa;

	public static INpcSpecialMarkTriggerBlueprintFootprintEvent Create(Aki.UniverseEditor.Interface.Fbs.Component.INpcSpecialMarkTriggerBlueprintFootprintEvent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INpcSpecialMarkTriggerBlueprintFootprintEvent
		{
			Instance = instance.Value
		};
	}
}
