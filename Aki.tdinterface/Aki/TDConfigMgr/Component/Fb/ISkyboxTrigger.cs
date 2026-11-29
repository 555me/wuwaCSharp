using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ISkyboxTrigger
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ISkyboxTrigger Instance;

	public virtual ETriggerMode Type => (ETriggerMode)Instance.Type;

	public static ISkyboxTrigger Create(Aki.UniverseEditor.Interface.Fbs.Component.ISkyboxTrigger? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISkyboxTrigger
		{
			Instance = instance.Value
		};
	}
}
