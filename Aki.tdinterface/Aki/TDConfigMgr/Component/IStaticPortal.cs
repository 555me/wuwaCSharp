using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IStaticPortal : IPortalMode
{
	protected new Aki.TDConfigMgr.Component.Fb.IStaticPortal? FbInstance;

	protected new IStaticPortal_SetValue? PocoInterface;

	private IPortalRenderConfig _RenderConfigCache;

	private bool _RenderConfigInited;

	public override EPortalType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPortalType.Static;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public override EPortalModel PortalModel
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PortalModel;
			}
			if (PocoInterface == null)
			{
				return EPortalModel.A;
			}
			return PocoInterface.PortalModel;
		}
		set
		{
			GetOrCreatePoco().PortalModel = value;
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

	public virtual int LinkPortalEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LinkPortalEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.LinkPortalEntityId;
		}
		set
		{
			GetOrCreatePoco().LinkPortalEntityId = value;
		}
	}

	public virtual bool? IsStreamSource
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsStreamSource;
			}
			return PocoInterface?.IsStreamSource;
		}
		set
		{
			GetOrCreatePoco().IsStreamSource = value;
		}
	}

	private IStaticPortal_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IStaticPortal 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IStaticPortal_SetValue());
	}

	public static IStaticPortal Create(Aki.TDConfigMgr.Component.Fb.IStaticPortal? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IStaticPortal
		{
			FbInstance = instance
		};
	}

	public static IStaticPortal CreateFromSetValue(IStaticPortal_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IStaticPortal
		{
			PocoInterface = value
		};
	}

	public new IStaticPortal_SetValue ToSetValue()
	{
		return new IStaticPortal_SetValue
		{
			Type = Type,
			PortalModel = PortalModel,
			RenderConfig = RenderConfig,
			LinkPortalEntityId = LinkPortalEntityId,
			IsStreamSource = IsStreamSource
		};
	}
}
