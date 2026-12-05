using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IRefreshContent
{
	protected Aki.TDConfigMgr.Component.Fb.IRefreshContent? FbInstance;

	protected IRefreshContent_SetValue? PocoInterface;

	public virtual ERefreshContent Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ERefreshContent.All;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IRefreshContent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRefreshContent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRefreshContent_SetValue());
	}

	public static IRefreshContent Create(Aki.TDConfigMgr.Component.Fb.IRefreshContent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRefreshContent
		{
			FbInstance = instance
		};
	}

	public static IRefreshContent CreateFromSetValue(IRefreshContent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRefreshContent
		{
			PocoInterface = value
		};
	}

	public IRefreshContent_SetValue ToSetValue()
	{
		return new IRefreshContent_SetValue
		{
			Type = Type
		};
	}
}
