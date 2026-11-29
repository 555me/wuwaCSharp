using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class INoRenderPortalMode
{
	protected Aki.TDConfigMgr.Component.Fb.INoRenderPortalMode? FbInstance;

	protected INoRenderPortalMode_SetValue? PocoInterface;

	public virtual ENoRenderPortalType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ENoRenderPortalType.Static;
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

	private INoRenderPortalMode_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("INoRenderPortalMode 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new INoRenderPortalMode_SetValue());
	}

	public static INoRenderPortalMode Create(Aki.TDConfigMgr.Component.Fb.INoRenderPortalMode? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INoRenderPortalMode
		{
			FbInstance = instance
		};
	}

	public static INoRenderPortalMode CreateFromSetValue(INoRenderPortalMode_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INoRenderPortalMode
		{
			PocoInterface = value
		};
	}

	public INoRenderPortalMode_SetValue ToSetValue()
	{
		return new INoRenderPortalMode_SetValue
		{
			Type = Type,
			PortalModel = PortalModel
		};
	}
}
