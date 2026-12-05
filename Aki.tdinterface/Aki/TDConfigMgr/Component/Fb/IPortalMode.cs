using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IPortalMode
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IPortalMode Instance;

	private IPortalRenderConfig? _RenderConfigCache;

	private bool _RenderConfigInited;

	public virtual EPortalType Type => (EPortalType)Instance.Type;

	public virtual EPortalModel PortalModel => (EPortalModel)Instance.PortalModel;

	public virtual IPortalRenderConfig? RenderConfig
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

	public static IPortalMode Create(Aki.UniverseEditor.Interface.Fbs.Component.IPortalMode? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPortalMode
		{
			Instance = instance.Value
		};
	}
}
