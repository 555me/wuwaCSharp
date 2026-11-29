using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICommonTipPrepareCountdown : ICommonTipType
{
	protected new Aki.TDConfigMgr.Action.Fb.ICommonTipPrepareCountdown? FbInstance;

	protected new ICommonTipPrepareCountdown_SetValue? PocoInterface;

	public override ECommonTipType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ECommonTipType.ChallengeCondition;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ICommonTipPrepareCountdown_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICommonTipPrepareCountdown 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICommonTipPrepareCountdown_SetValue());
	}

	public static ICommonTipPrepareCountdown Create(Aki.TDConfigMgr.Action.Fb.ICommonTipPrepareCountdown? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICommonTipPrepareCountdown
		{
			FbInstance = instance
		};
	}

	public static ICommonTipPrepareCountdown CreateFromSetValue(ICommonTipPrepareCountdown_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICommonTipPrepareCountdown
		{
			PocoInterface = value
		};
	}

	public new ICommonTipPrepareCountdown_SetValue ToSetValue()
	{
		return new ICommonTipPrepareCountdown_SetValue
		{
			Type = Type
		};
	}
}
