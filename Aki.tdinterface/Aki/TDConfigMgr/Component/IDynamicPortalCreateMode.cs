using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IDynamicPortalCreateMode
{
	protected Aki.TDConfigMgr.Component.Fb.IDynamicPortalCreateMode? FbInstance;

	protected IDynamicPortalCreateMode_SetValue? PocoInterface;

	private IDynamicPortalConfig _PortalACache;

	private bool _PortalAInited;

	private IDynamicPortalConfig _PortalBCache;

	private bool _PortalBInited;

	private IPortalRenderConfig _RenderConfigCache;

	private bool _RenderConfigInited;

	public virtual EDynamicPortalCreateType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EDynamicPortalCreateType.Bullet;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual IDynamicPortalConfig PortalA
	{
		get
		{
			if (_PortalAInited)
			{
				return _PortalACache;
			}
			_PortalAInited = true;
			if (FbInstance != null)
			{
				_PortalACache = IDynamicPortalConfig.Create(FbInstance.PortalA);
			}
			else
			{
				_PortalACache = PocoInterface?.PortalA;
			}
			return _PortalACache;
		}
		set
		{
			GetOrCreatePoco().PortalA = value;
			_PortalAInited = false;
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
			if (FbInstance != null)
			{
				_PortalBCache = IDynamicPortalConfig.Create(FbInstance.PortalB);
			}
			else
			{
				_PortalBCache = PocoInterface?.PortalB;
			}
			return _PortalBCache;
		}
		set
		{
			GetOrCreatePoco().PortalB = value;
			_PortalBInited = false;
		}
	}

	public virtual EPortalModel? InitOpenPortal
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.InitOpenPortal;
			}
			return PocoInterface?.InitOpenPortal;
		}
		set
		{
			GetOrCreatePoco().InitOpenPortal = value;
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
			if (FbInstance != null)
			{
				_RenderConfigCache = IPortalRenderConfig.Create(FbInstance.RenderConfig);
			}
			else
			{
				_RenderConfigCache = PocoInterface?.RenderConfig;
			}
			return _RenderConfigCache;
		}
		set
		{
			GetOrCreatePoco().RenderConfig = value;
			_RenderConfigInited = false;
		}
	}

	private IDynamicPortalCreateMode_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDynamicPortalCreateMode 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDynamicPortalCreateMode_SetValue());
	}

	public static IDynamicPortalCreateMode Create(Aki.TDConfigMgr.Component.Fb.IDynamicPortalCreateMode? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDynamicPortalCreateMode
		{
			FbInstance = instance
		};
	}

	public static IDynamicPortalCreateMode CreateFromSetValue(IDynamicPortalCreateMode_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDynamicPortalCreateMode
		{
			PocoInterface = value
		};
	}

	public IDynamicPortalCreateMode_SetValue ToSetValue()
	{
		return new IDynamicPortalCreateMode_SetValue
		{
			Type = Type,
			PortalA = PortalA,
			PortalB = PortalB,
			InitOpenPortal = InitOpenPortal,
			RenderConfig = RenderConfig
		};
	}
}
