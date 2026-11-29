using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICommonTipChallengeSuccess : ICommonTipType
{
	protected new Aki.TDConfigMgr.Action.Fb.ICommonTipChallengeSuccess? FbInstance;

	protected new ICommonTipChallengeSuccess_SetValue? PocoInterface;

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

	private ICommonTipChallengeSuccess_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICommonTipChallengeSuccess 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICommonTipChallengeSuccess_SetValue());
	}

	public static ICommonTipChallengeSuccess Create(Aki.TDConfigMgr.Action.Fb.ICommonTipChallengeSuccess? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICommonTipChallengeSuccess
		{
			FbInstance = instance
		};
	}

	public static ICommonTipChallengeSuccess CreateFromSetValue(ICommonTipChallengeSuccess_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICommonTipChallengeSuccess
		{
			PocoInterface = value
		};
	}

	public new ICommonTipChallengeSuccess_SetValue ToSetValue()
	{
		return new ICommonTipChallengeSuccess_SetValue
		{
			Type = Type,
			TidMainText = TidMainText,
			EdTidMainText = EdTidMainText
		};
	}
}
