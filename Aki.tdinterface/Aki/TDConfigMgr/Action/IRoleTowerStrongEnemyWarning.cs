using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IRoleTowerStrongEnemyWarning : ICommonTipType
{
	protected new Aki.TDConfigMgr.Action.Fb.IRoleTowerStrongEnemyWarning? FbInstance;

	protected new IRoleTowerStrongEnemyWarning_SetValue? PocoInterface;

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

	private IRoleTowerStrongEnemyWarning_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRoleTowerStrongEnemyWarning 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRoleTowerStrongEnemyWarning_SetValue());
	}

	public static IRoleTowerStrongEnemyWarning Create(Aki.TDConfigMgr.Action.Fb.IRoleTowerStrongEnemyWarning? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRoleTowerStrongEnemyWarning
		{
			FbInstance = instance
		};
	}

	public static IRoleTowerStrongEnemyWarning CreateFromSetValue(IRoleTowerStrongEnemyWarning_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRoleTowerStrongEnemyWarning
		{
			PocoInterface = value
		};
	}

	public new IRoleTowerStrongEnemyWarning_SetValue ToSetValue()
	{
		return new IRoleTowerStrongEnemyWarning_SetValue
		{
			Type = Type,
			TidMainText = TidMainText,
			EdTidMainText = EdTidMainText
		};
	}
}
