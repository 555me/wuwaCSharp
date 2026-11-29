using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IWuWaGoGridLinkData
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IWuWaGoGridLinkData Instance;

	public virtual EWuWaGoGridLinkType GridLinkType => (EWuWaGoGridLinkType)Instance.GridLinkType;

	public virtual EWuWaGoGridRotationType RotationType => (EWuWaGoGridRotationType)Instance.RotationType;

	public static IWuWaGoGridLinkData Create(Aki.UniverseEditor.Interface.Fbs.Component.IWuWaGoGridLinkData? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IWuWaGoGridLinkData
		{
			Instance = instance.Value
		};
	}
}
