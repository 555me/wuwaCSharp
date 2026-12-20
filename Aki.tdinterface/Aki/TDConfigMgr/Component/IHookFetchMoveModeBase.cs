using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IHookFetchMoveModeBase
{
	protected Aki.TDConfigMgr.Component.Fb.IHookFetchMoveModeBase? FbInstance;

	protected IHookFetchMoveModeBase_SetValue? PocoInterface;

	public virtual EHookFetchMoveMode Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EHookFetchMoveMode.Uniform;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IHookFetchMoveModeBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IHookFetchMoveModeBase_SetValue());
	}

	public static IHookFetchMoveModeBase Create(Aki.TDConfigMgr.Component.Fb.IHookFetchMoveModeBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IHookFetchMoveModeBase
		{
			FbInstance = instance
		};
	}

	public static IHookFetchMoveModeBase CreateFromSetValue(IHookFetchMoveModeBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IHookFetchMoveModeBase
		{
			PocoInterface = value
		};
	}

	public IHookFetchMoveModeBase_SetValue ToSetValue()
	{
		return new IHookFetchMoveModeBase_SetValue
		{
			Type = Type
		};
	}
}
