using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ISkyboxGlobalTrigger : ISkyboxTrigger
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ISkyboxGlobalTrigger Instance;

	public override ETriggerMode Type => (ETriggerMode)Instance.Type;

	public static ISkyboxGlobalTrigger Create(Aki.UniverseEditor.Interface.Fbs.Component.ISkyboxGlobalTrigger? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISkyboxGlobalTrigger
		{
			Instance = instance.Value
		};
	}
}
