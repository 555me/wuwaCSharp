using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IDynamicPortalCreateMode
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IDynamicPortalCreateMode Instance;

	private IDynamicPortalConfig? _PortalACache;

	private bool _PortalAInited;

	private IDynamicPortalConfig? _PortalBCache;

	private bool _PortalBInited;

	private IPortalRenderConfig? _RenderConfigCache;

	private bool _RenderConfigInited;

	public virtual EDynamicPortalCreateType Type => (EDynamicPortalCreateType)Instance.Type;

	public virtual IDynamicPortalConfig PortalA
	{
		get
		{
			if (_PortalAInited)
			{
				return _PortalACache;
			}
			_PortalAInited = true;
			_PortalACache = IDynamicPortalConfig.Create(Instance.PortalA);
			return _PortalACache;
		}
	}

	public virtual IDynamicPortalConfig PortalB
	{
		get
		{
			if (_PortalBInited)
			{
				return _PortalBCache;
			}
			_PortalBInited = true;
			_PortalBCache = IDynamicPortalConfig.Create(Instance.PortalB);
			return _PortalBCache;
		}
	}

	public virtual EPortalModel? InitOpenPortal
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return (EPortalModel)Instance.InitOpenPortal;
		}
	}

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

	public static IDynamicPortalCreateMode Create(Aki.UniverseEditor.Interface.Fbs.Component.IDynamicPortalCreateMode? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDynamicPortalCreateMode
		{
			Instance = instance.Value
		};
	}
}
