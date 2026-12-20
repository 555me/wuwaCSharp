using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPlayerBlendAnimTarget : IBlendAnimTargetBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IPlayerBlendAnimTarget? FbInstance;

	protected new IPlayerBlendAnimTarget_SetValue? PocoInterface;

	public override EBlendAnimTarget Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EBlendAnimTarget.Player;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IPlayerBlendAnimTarget_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IPlayerBlendAnimTarget_SetValue());
	}

	public static IPlayerBlendAnimTarget Create(Aki.TDConfigMgr.Action.Fb.IPlayerBlendAnimTarget? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPlayerBlendAnimTarget
		{
			FbInstance = instance
		};
	}

	public static IPlayerBlendAnimTarget CreateFromSetValue(IPlayerBlendAnimTarget_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPlayerBlendAnimTarget
		{
			PocoInterface = value
		};
	}

	public new IPlayerBlendAnimTarget_SetValue ToSetValue()
	{
		return new IPlayerBlendAnimTarget_SetValue
		{
			Type = Type
		};
	}
}
