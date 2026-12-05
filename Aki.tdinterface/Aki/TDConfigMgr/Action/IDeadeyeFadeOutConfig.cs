using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IDeadeyeFadeOutConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IDeadeyeFadeOutConfig? FbInstance;

	protected IDeadeyeFadeOutConfig_SetValue? PocoInterface;

	public virtual float TransitionTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TransitionTime;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.TransitionTime;
		}
		set
		{
			GetOrCreatePoco().TransitionTime = value;
		}
	}

	private IDeadeyeFadeOutConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDeadeyeFadeOutConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDeadeyeFadeOutConfig_SetValue());
	}

	public static IDeadeyeFadeOutConfig Create(Aki.TDConfigMgr.Action.Fb.IDeadeyeFadeOutConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDeadeyeFadeOutConfig
		{
			FbInstance = instance
		};
	}

	public static IDeadeyeFadeOutConfig CreateFromSetValue(IDeadeyeFadeOutConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDeadeyeFadeOutConfig
		{
			PocoInterface = value
		};
	}

	public IDeadeyeFadeOutConfig_SetValue ToSetValue()
	{
		return new IDeadeyeFadeOutConfig_SetValue
		{
			TransitionTime = TransitionTime
		};
	}
}
