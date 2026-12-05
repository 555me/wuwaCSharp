using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IResumeGiantDeliveryRewardPopup : IResumeSystemRewardPopupType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IResumeGiantDeliveryRewardPopup Instance;

	public override ESystemType Type => (ESystemType)Instance.Type;

	public static IResumeGiantDeliveryRewardPopup Create(Aki.UniverseEditor.Interface.Fbs.Action.IResumeGiantDeliveryRewardPopup? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IResumeGiantDeliveryRewardPopup
		{
			Instance = instance.Value
		};
	}
}
