using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ISkyboxDistanceTrigger : ISkyboxTrigger
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ISkyboxDistanceTrigger Instance;

	public override ETriggerMode Type => (ETriggerMode)Instance.Type;

	public virtual float Distance => Instance.Distance;

	public static ISkyboxDistanceTrigger Create(Aki.UniverseEditor.Interface.Fbs.Component.ISkyboxDistanceTrigger? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISkyboxDistanceTrigger
		{
			Instance = instance.Value
		};
	}
}
