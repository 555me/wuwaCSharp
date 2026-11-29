using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICommonTipChallengeFail : ICommonTipType
{
	protected new Aki.TDConfigMgr.Action.Fb.ICommonTipChallengeFail? FbInstance;

	protected new ICommonTipChallengeFail_SetValue? PocoInterface;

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

	public virtual string TidMainText
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TidMainText;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.TidMainText;
		}
		set
		{
			GetOrCreatePoco().TidMainText = value;
		}
	}

	public virtual string? EdTidMainText
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdTidMainText;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdTidMainText = value;
		}
	}

	private ICommonTipChallengeFail_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICommonTipChallengeFail 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICommonTipChallengeFail_SetValue());
	}

	public static ICommonTipChallengeFail Create(Aki.TDConfigMgr.Action.Fb.ICommonTipChallengeFail? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICommonTipChallengeFail
		{
			FbInstance = instance
		};
	}

	public static ICommonTipChallengeFail CreateFromSetValue(ICommonTipChallengeFail_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICommonTipChallengeFail
		{
			PocoInterface = value
		};
	}

	public new ICommonTipChallengeFail_SetValue ToSetValue()
	{
		return new ICommonTipChallengeFail_SetValue
		{
			Type = Type,
			TidMainText = TidMainText,
			EdTidMainText = EdTidMainText
		};
	}
}
