using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPortalMode
{
	protected Aki.TDConfigMgr.Component.Fb.IPortalMode? FbInstance;

	protected IPortalMode_SetValue? PocoInterface;

	private IPortalRenderConfig _RenderConfigCache;

	private bool _RenderConfigInited;

	public virtual EPortalType Type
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

	public virtual EPortalModel PortalModel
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

	private IPortalMode_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPortalMode 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPortalMode_SetValue());
	}

	public static IPortalMode Create(Aki.TDConfigMgr.Component.Fb.IPortalMode? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPortalMode
		{
			FbInstance = instance
		};
	}

	public static IPortalMode CreateFromSetValue(IPortalMode_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPortalMode
		{
			PocoInterface = value
		};
	}

	public IPortalMode_SetValue ToSetValue()
	{
		return new IPortalMode_SetValue
		{
			Type = Type,
			PortalModel = PortalModel,
			RenderConfig = RenderConfig
		};
	}
}
