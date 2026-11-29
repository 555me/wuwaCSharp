using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IDynamicPortal : IPortalMode
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IDynamicPortal Instance;

	private IPortalRenderConfig? _RenderConfigCache;

	private bool _RenderConfigInited;

	public override EPortalType Type => (EPortalType)Instance.Type;

	public override EPortalModel PortalModel => (EPortalModel)Instance.PortalModel;

	public override IPortalRenderConfig? RenderConfig
	{
		get
		{
			if (_RenderConfigInited)
			{
				return _RenderConfigCache;
			}
			_RenderConfigInited = true;
			_RenderConfigCache = IPortalRenderConfig.Create(Instance.RenderConfig);
			return _RenderConfigCache;
		}
	}

	public static IDynamicPortal Create(Aki.UniverseEditor.Interface.Fbs.Component.IDynamicPortal? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDynamicPortal
		{
			Instance = instance.Value
		};
	}
}
