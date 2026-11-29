using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISheriffCriminalArrested : ICommonTipType
{
	protected new Aki.TDConfigMgr.Action.Fb.ISheriffCriminalArrested? FbInstance;

	protected new ISheriffCriminalArrested_SetValue? PocoInterface;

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

	public virtual int Id
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Id;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Id;
		}
		set
		{
			GetOrCreatePoco().Id = value;
		}
	}

	private ISheriffCriminalArrested_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISheriffCriminalArrested 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISheriffCriminalArrested_SetValue());
	}

	public static ISheriffCriminalArrested Create(Aki.TDConfigMgr.Action.Fb.ISheriffCriminalArrested? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISheriffCriminalArrested
		{
			FbInstance = instance
		};
	}

	public static ISheriffCriminalArrested CreateFromSetValue(ISheriffCriminalArrested_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISheriffCriminalArrested
		{
			PocoInterface = value
		};
	}

	public new ISheriffCriminalArrested_SetValue ToSetValue()
	{
		return new ISheriffCriminalArrested_SetValue
		{
			Type = Type,
			Id = Id
		};
	}
}
