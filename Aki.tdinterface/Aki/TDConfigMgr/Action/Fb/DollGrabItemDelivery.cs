using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class DollGrabItemDelivery : ActionParams
{
	private IDollGrabItemDelivery Instance;

	public virtual int ShowcaseId => Instance.ShowcaseId;

	public static DollGrabItemDelivery Create(IDollGrabItemDelivery? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new DollGrabItemDelivery
		{
			Instance = instance.Value
		};
	}
}
