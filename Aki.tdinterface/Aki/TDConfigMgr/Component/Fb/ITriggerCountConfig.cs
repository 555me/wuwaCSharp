using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ITriggerCountConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ITriggerCountConfig Instance;

	public virtual int TriggerCount => Instance.TriggerCount;

	public virtual float TriggerInterval => Instance.TriggerInterval;

	public static ITriggerCountConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.ITriggerCountConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITriggerCountConfig
		{
			Instance = instance.Value
		};
	}
}
