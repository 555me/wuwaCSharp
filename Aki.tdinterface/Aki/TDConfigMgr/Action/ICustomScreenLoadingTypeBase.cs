using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICustomScreenLoadingTypeBase
{
	protected Aki.TDConfigMgr.Action.Fb.ICustomScreenLoadingTypeBase? FbInstance;

	protected ICustomScreenLoadingTypeBase_SetValue? PocoInterface;

	public virtual ECustomScreenLoading Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ECustomScreenLoading.Cyberpunk;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ICustomScreenLoadingTypeBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICustomScreenLoadingTypeBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICustomScreenLoadingTypeBase_SetValue());
	}

	public static ICustomScreenLoadingTypeBase Create(Aki.TDConfigMgr.Action.Fb.ICustomScreenLoadingTypeBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICustomScreenLoadingTypeBase
		{
			FbInstance = instance
		};
	}

	public static ICustomScreenLoadingTypeBase CreateFromSetValue(ICustomScreenLoadingTypeBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICustomScreenLoadingTypeBase
		{
			PocoInterface = value
		};
	}

	public ICustomScreenLoadingTypeBase_SetValue ToSetValue()
	{
		return new ICustomScreenLoadingTypeBase_SetValue
		{
			Type = Type
		};
	}
}
