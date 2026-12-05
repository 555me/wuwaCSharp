using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IDynamicPortal : IPortalMode
{
	protected new Aki.TDConfigMgr.Component.Fb.IDynamicPortal? FbInstance;

	protected new IDynamicPortal_SetValue? PocoInterface;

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

	private IDynamicPortal_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDynamicPortal 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDynamicPortal_SetValue());
	}

	public static IDynamicPortal Create(Aki.TDConfigMgr.Component.Fb.IDynamicPortal? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDynamicPortal
		{
			FbInstance = instance
		};
	}

	public static IDynamicPortal CreateFromSetValue(IDynamicPortal_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDynamicPortal
		{
			PocoInterface = value
		};
	}

	public new IDynamicPortal_SetValue ToSetValue()
	{
		return new IDynamicPortal_SetValue
		{
			Type = Type,
			PortalModel = PortalModel,
			RenderConfig = RenderConfig
		};
	}
}
