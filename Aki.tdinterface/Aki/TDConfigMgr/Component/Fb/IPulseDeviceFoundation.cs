using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IPulseDeviceFoundation : IItemFoundationType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IPulseDeviceFoundation Instance;

	public override EItemFoundation Type => (EItemFoundation)Instance.Type;

	public static IPulseDeviceFoundation Create(Aki.UniverseEditor.Interface.Fbs.Component.IPulseDeviceFoundation? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPulseDeviceFoundation
		{
			Instance = instance.Value
		};
	}
}
