using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISwitchDataLayersTransitionType
{
	protected Aki.TDConfigMgr.Action.Fb.ISwitchDataLayersTransitionType? FbInstance;

	protected ISwitchDataLayersTransitionType_SetValue? PocoInterface;

	public virtual ESwitchDataLayersTransitionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESwitchDataLayersTransitionType.Sequence;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ISwitchDataLayersTransitionType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISwitchDataLayersTransitionType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISwitchDataLayersTransitionType_SetValue());
	}

	public static ISwitchDataLayersTransitionType Create(Aki.TDConfigMgr.Action.Fb.ISwitchDataLayersTransitionType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISwitchDataLayersTransitionType
		{
			FbInstance = instance
		};
	}

	public static ISwitchDataLayersTransitionType CreateFromSetValue(ISwitchDataLayersTransitionType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISwitchDataLayersTransitionType
		{
			PocoInterface = value
		};
	}

	public ISwitchDataLayersTransitionType_SetValue ToSetValue()
	{
		return new ISwitchDataLayersTransitionType_SetValue
		{
			Type = Type
		};
	}
}
