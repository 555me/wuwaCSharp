using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IExploreConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IExploreConfig? FbInstance;

	protected IExploreConfig_SetValue? PocoInterface;

	public virtual EExploreStateType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EExploreStateType.TeleControl;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IExploreConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IExploreConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IExploreConfig_SetValue());
	}

	public static IExploreConfig Create(Aki.TDConfigMgr.Action.Fb.IExploreConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IExploreConfig
		{
			FbInstance = instance
		};
	}

	public static IExploreConfig CreateFromSetValue(IExploreConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IExploreConfig
		{
			PocoInterface = value
		};
	}

	public IExploreConfig_SetValue ToSetValue()
	{
		return new IExploreConfig_SetValue
		{
			Type = Type
		};
	}
}
