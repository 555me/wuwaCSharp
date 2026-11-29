using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IDynamicPortalByBullet : IDynamicPortalCreateMode
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IDynamicPortalByBullet Instance;

	private IDynamicPortalConfig? _PortalACache;

	private bool _PortalAInited;

	private IDynamicPortalConfig? _PortalBCache;

	private bool _PortalBInited;

	private IPortalRenderConfig? _RenderConfigCache;

	private bool _RenderConfigInited;

	private IDynamicBulletConfig? _TypeACache;

	private bool _TypeAInited;

	private IDynamicBulletConfig? _TypeBCache;

	private bool _TypeBInited;

	public override EDynamicPortalCreateType Type => (EDynamicPortalCreateType)Instance.Type;

	public override IDynamicPortalConfig PortalA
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

	public override IDynamicPortalConfig PortalB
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

	public override EPortalModel? InitOpenPortal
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

	public virtual IDynamicBulletConfig TypeA
	{
		get
		{
			if (_TypeAInited)
			{
				return _TypeACache;
			}
			_TypeAInited = true;
			_TypeACache = IDynamicBulletConfig.Create(Instance.TypeA);
			return _TypeACache;
		}
	}

	public virtual IDynamicBulletConfig TypeB
	{
		get
		{
			if (_TypeBInited)
			{
				return _TypeBCache;
			}
			_TypeBInited = true;
			_TypeBCache = IDynamicBulletConfig.Create(Instance.TypeB);
			return _TypeBCache;
		}
	}

	public static IDynamicPortalByBullet Create(Aki.UniverseEditor.Interface.Fbs.Component.IDynamicPortalByBullet? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDynamicPortalByBullet
		{
			Instance = instance.Value
		};
	}
}
