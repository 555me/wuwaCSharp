using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IStaticPortal : IPortalMode
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IStaticPortal Instance;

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

	public virtual int LinkPortalEntityId => Instance.LinkPortalEntityId;

	public virtual bool? IsStreamSource
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsStreamSource;
		}
	}

	public static IStaticPortal Create(Aki.UniverseEditor.Interface.Fbs.Component.IStaticPortal? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IStaticPortal
		{
			Instance = instance.Value
		};
	}
}
