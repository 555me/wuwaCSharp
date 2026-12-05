using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IWuWaGoSpikeTrap : IWuWaGoEntityBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IWuWaGoSpikeTrap Instance;

	private IWuWaGoGridLinkData? _LinkDataCache;

	private bool _LinkDataInited;

	public override EWuWaGoEntityType Type => (EWuWaGoEntityType)Instance.Type;

	public virtual IWuWaGoGridLinkData LinkData
	{
		get
		{
			if (_LinkDataInited)
			{
				return _LinkDataCache;
			}
			_LinkDataInited = true;
			_LinkDataCache = IWuWaGoGridLinkData.Create(Instance.LinkData);
			return _LinkDataCache;
		}
	}

	public static IWuWaGoSpikeTrap Create(Aki.UniverseEditor.Interface.Fbs.Component.IWuWaGoSpikeTrap? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IWuWaGoSpikeTrap
		{
			Instance = instance.Value
		};
	}
}
