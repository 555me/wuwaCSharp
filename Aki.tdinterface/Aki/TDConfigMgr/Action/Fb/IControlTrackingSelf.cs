using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IControlTrackingSelf : IControlTrackingType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IControlTrackingSelf Instance;

	public override EControlTrackingType Type => (EControlTrackingType)Instance.Type;

	public static IControlTrackingSelf Create(Aki.UniverseEditor.Interface.Fbs.Action.IControlTrackingSelf? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IControlTrackingSelf
		{
			Instance = instance.Value
		};
	}
}
