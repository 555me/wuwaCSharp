using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISunSpiritDifficultyReduction
{
	protected Aki.TDConfigMgr.Action.Fb.ISunSpiritDifficultyReduction? FbInstance;

	protected ISunSpiritDifficultyReduction_SetValue? PocoInterface;

	public virtual int LoseTimes
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LoseTimes;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.LoseTimes;
		}
		set
		{
			GetOrCreatePoco().LoseTimes = value;
		}
	}

	public virtual int SubstituteId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SubstituteId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.SubstituteId;
		}
		set
		{
			GetOrCreatePoco().SubstituteId = value;
		}
	}

	private ISunSpiritDifficultyReduction_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISunSpiritDifficultyReduction 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISunSpiritDifficultyReduction_SetValue());
	}

	public static ISunSpiritDifficultyReduction Create(Aki.TDConfigMgr.Action.Fb.ISunSpiritDifficultyReduction? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISunSpiritDifficultyReduction
		{
			FbInstance = instance
		};
	}

	public static ISunSpiritDifficultyReduction CreateFromSetValue(ISunSpiritDifficultyReduction_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISunSpiritDifficultyReduction
		{
			PocoInterface = value
		};
	}

	public ISunSpiritDifficultyReduction_SetValue ToSetValue()
	{
		return new ISunSpiritDifficultyReduction_SetValue
		{
			LoseTimes = LoseTimes,
			SubstituteId = SubstituteId
		};
	}
}
