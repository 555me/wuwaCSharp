using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class INotMatchedDestroyConfig
{
	protected Aki.TDConfigMgr.Component.Fb.INotMatchedDestroyConfig? FbInstance;

	protected INotMatchedDestroyConfig_SetValue? PocoInterface;

	public virtual bool? SetGiverVisible
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SetGiverVisible;
			}
			return PocoInterface?.SetGiverVisible;
		}
		set
		{
			GetOrCreatePoco().SetGiverVisible = value;
		}
	}

	private INotMatchedDestroyConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new INotMatchedDestroyConfig_SetValue());
	}

	public static INotMatchedDestroyConfig Create(Aki.TDConfigMgr.Component.Fb.INotMatchedDestroyConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INotMatchedDestroyConfig
		{
			FbInstance = instance
		};
	}

	public static INotMatchedDestroyConfig CreateFromSetValue(INotMatchedDestroyConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INotMatchedDestroyConfig
		{
			PocoInterface = value
		};
	}

	public INotMatchedDestroyConfig_SetValue ToSetValue()
	{
		return new INotMatchedDestroyConfig_SetValue
		{
			SetGiverVisible = SetGiverVisible
		};
	}
}
