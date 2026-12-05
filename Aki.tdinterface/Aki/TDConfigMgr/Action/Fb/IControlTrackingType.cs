using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IControlTrackingType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IControlTrackingType Instance;

	public virtual EControlTrackingType Type => (EControlTrackingType)Instance.Type;

	public static IControlTrackingType Create(Aki.UniverseEditor.Interface.Fbs.Action.IControlTrackingType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IControlTrackingType
		{
			Instance = instance.Value
		};
	}
}
