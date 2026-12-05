using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISlideRailRTPCParams
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISlideRailRTPCParams Instance;

	public virtual string RTPCName => Instance.RTPCName;

	public static ISlideRailRTPCParams Create(Aki.UniverseEditor.Interface.Fbs.Action.ISlideRailRTPCParams? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISlideRailRTPCParams
		{
			Instance = instance.Value
		};
	}
}
