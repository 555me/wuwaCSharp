using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IBadBuKingChallengeTip : ICommonTipType
{
	protected new Aki.TDConfigMgr.Action.Fb.IBadBuKingChallengeTip? FbInstance;

	protected new IBadBuKingChallengeTip_SetValue? PocoInterface;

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

	public virtual string WarningText
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.WarningText;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.WarningText;
		}
		set
		{
			GetOrCreatePoco().WarningText = value;
		}
	}

	private IBadBuKingChallengeTip_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IBadBuKingChallengeTip 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IBadBuKingChallengeTip_SetValue());
	}

	public static IBadBuKingChallengeTip Create(Aki.TDConfigMgr.Action.Fb.IBadBuKingChallengeTip? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IBadBuKingChallengeTip
		{
			FbInstance = instance
		};
	}

	public static IBadBuKingChallengeTip CreateFromSetValue(IBadBuKingChallengeTip_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IBadBuKingChallengeTip
		{
			PocoInterface = value
		};
	}

	public new IBadBuKingChallengeTip_SetValue ToSetValue()
	{
		return new IBadBuKingChallengeTip_SetValue
		{
			Type = Type,
			WarningText = WarningText
		};
	}
}
