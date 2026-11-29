using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IWuWaGoEndGrid : IWuWaGoEntityBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IWuWaGoEndGrid Instance;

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

	public static IWuWaGoEndGrid Create(Aki.UniverseEditor.Interface.Fbs.Component.IWuWaGoEndGrid? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IWuWaGoEndGrid
		{
			Instance = instance.Value
		};
	}
}
