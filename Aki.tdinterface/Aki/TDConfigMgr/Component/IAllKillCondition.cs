using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IAllKillCondition : ISpawnMonsterCompleteCondition
{
	protected new Aki.TDConfigMgr.Component.Fb.IAllKillCondition? FbInstance;

	protected new IAllKillCondition_SetValue? PocoInterface;

	public override ESpawnMonsterCompleteCondition Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESpawnMonsterCompleteCondition.AllKill;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IAllKillCondition_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAllKillCondition 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAllKillCondition_SetValue());
	}

	public static IAllKillCondition Create(Aki.TDConfigMgr.Component.Fb.IAllKillCondition? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAllKillCondition
		{
			FbInstance = instance
		};
	}

	public static IAllKillCondition CreateFromSetValue(IAllKillCondition_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAllKillCondition
		{
			PocoInterface = value
		};
	}

	public new IAllKillCondition_SetValue ToSetValue()
	{
		return new IAllKillCondition_SetValue
		{
			Type = Type
		};
	}
}
