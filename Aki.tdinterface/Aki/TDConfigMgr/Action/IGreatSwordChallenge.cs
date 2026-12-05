using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IGreatSwordChallenge : ICommonTipType
{
	protected new Aki.TDConfigMgr.Action.Fb.IGreatSwordChallenge? FbInstance;

	protected new IGreatSwordChallenge_SetValue? PocoInterface;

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

	public virtual string MainText
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MainText;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.MainText;
		}
		set
		{
			GetOrCreatePoco().MainText = value;
		}
	}

	public virtual string SubText
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SubText;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.SubText;
		}
		set
		{
			GetOrCreatePoco().SubText = value;
		}
	}

	private IGreatSwordChallenge_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IGreatSwordChallenge 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IGreatSwordChallenge_SetValue());
	}

	public static IGreatSwordChallenge Create(Aki.TDConfigMgr.Action.Fb.IGreatSwordChallenge? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IGreatSwordChallenge
		{
			FbInstance = instance
		};
	}

	public static IGreatSwordChallenge CreateFromSetValue(IGreatSwordChallenge_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IGreatSwordChallenge
		{
			PocoInterface = value
		};
	}

	public new IGreatSwordChallenge_SetValue ToSetValue()
	{
		return new IGreatSwordChallenge_SetValue
		{
			Type = Type,
			MainText = MainText,
			SubText = SubText
		};
	}
}
