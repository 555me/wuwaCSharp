using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISheriffStartTrack : ICommonTipType
{
	protected new Aki.TDConfigMgr.Action.Fb.ISheriffStartTrack? FbInstance;

	protected new ISheriffStartTrack_SetValue? PocoInterface;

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

	public virtual int AnomalyId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AnomalyId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.AnomalyId;
		}
		set
		{
			GetOrCreatePoco().AnomalyId = value;
		}
	}

	private ISheriffStartTrack_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISheriffStartTrack 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISheriffStartTrack_SetValue());
	}

	public static ISheriffStartTrack Create(Aki.TDConfigMgr.Action.Fb.ISheriffStartTrack? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISheriffStartTrack
		{
			FbInstance = instance
		};
	}

	public static ISheriffStartTrack CreateFromSetValue(ISheriffStartTrack_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISheriffStartTrack
		{
			PocoInterface = value
		};
	}

	public new ISheriffStartTrack_SetValue ToSetValue()
	{
		return new ISheriffStartTrack_SetValue
		{
			Type = Type,
			AnomalyId = AnomalyId
		};
	}
}
