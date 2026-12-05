using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICommonTipReachChallenge : ICommonTipType
{
	protected new Aki.TDConfigMgr.Action.Fb.ICommonTipReachChallenge? FbInstance;

	protected new ICommonTipReachChallenge_SetValue? PocoInterface;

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

	private ICommonTipReachChallenge_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICommonTipReachChallenge 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICommonTipReachChallenge_SetValue());
	}

	public static ICommonTipReachChallenge Create(Aki.TDConfigMgr.Action.Fb.ICommonTipReachChallenge? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICommonTipReachChallenge
		{
			FbInstance = instance
		};
	}

	public static ICommonTipReachChallenge CreateFromSetValue(ICommonTipReachChallenge_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICommonTipReachChallenge
		{
			PocoInterface = value
		};
	}

	public new ICommonTipReachChallenge_SetValue ToSetValue()
	{
		return new ICommonTipReachChallenge_SetValue
		{
			Type = Type,
			TidMainText = TidMainText,
			EdTidMainText = EdTidMainText
		};
	}
}
