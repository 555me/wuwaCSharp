using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IDynamicPortalByBullet : IDynamicPortalCreateMode
{
	protected new Aki.TDConfigMgr.Component.Fb.IDynamicPortalByBullet? FbInstance;

	protected new IDynamicPortalByBullet_SetValue? PocoInterface;

	private IDynamicPortalConfig _PortalACache;

	private bool _PortalAInited;

	private IDynamicPortalConfig _PortalBCache;

	private bool _PortalBInited;

	private IPortalRenderConfig _RenderConfigCache;

	private bool _RenderConfigInited;

	private IDynamicBulletConfig _TypeACache;

	private bool _TypeAInited;

	private IDynamicBulletConfig _TypeBCache;

	private bool _TypeBInited;

	public override EDynamicPortalCreateType Type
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

	public override IDynamicPortalConfig PortalA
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

	public override IDynamicPortalConfig PortalB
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

	public override EPortalModel? InitOpenPortal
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

	public override IPortalRenderConfig? RenderConfig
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

	public virtual IDynamicBulletConfig TypeA
	{
		get
		{
			if (_TypeAInited)
			{
				return _TypeACache;
			}
			_TypeAInited = true;
			if (FbInstance != null)
			{
				_TypeACache = IDynamicBulletConfig.Create(FbInstance.TypeA);
			}
			else
			{
				_TypeACache = PocoInterface?.TypeA;
			}
			return _TypeACache;
		}
		set
		{
			GetOrCreatePoco().TypeA = value;
			_TypeAInited = false;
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
			if (FbInstance != null)
			{
				_TypeBCache = IDynamicBulletConfig.Create(FbInstance.TypeB);
			}
			else
			{
				_TypeBCache = PocoInterface?.TypeB;
			}
			return _TypeBCache;
		}
		set
		{
			GetOrCreatePoco().TypeB = value;
			_TypeBInited = false;
		}
	}

	private IDynamicPortalByBullet_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDynamicPortalByBullet 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDynamicPortalByBullet_SetValue());
	}

	public static IDynamicPortalByBullet Create(Aki.TDConfigMgr.Component.Fb.IDynamicPortalByBullet? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDynamicPortalByBullet
		{
			FbInstance = instance
		};
	}

	public static IDynamicPortalByBullet CreateFromSetValue(IDynamicPortalByBullet_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDynamicPortalByBullet
		{
			PocoInterface = value
		};
	}

	public new IDynamicPortalByBullet_SetValue ToSetValue()
	{
		return new IDynamicPortalByBullet_SetValue
		{
			Type = Type,
			PortalA = PortalA,
			PortalB = PortalB,
			InitOpenPortal = InitOpenPortal,
			RenderConfig = RenderConfig,
			TypeA = TypeA,
			TypeB = TypeB
		};
	}
}
