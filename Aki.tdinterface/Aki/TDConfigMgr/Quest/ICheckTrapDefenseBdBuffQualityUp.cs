using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ICheckTrapDefenseBdBuffQualityUp : ICheckTrapDefenseEventBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.ICheckTrapDefenseBdBuffQualityUp? FbInstance;

	protected new ICheckTrapDefenseBdBuffQualityUp_SetValue? PocoInterface;

	public override ECheckTrapDefenseEvent Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ECheckTrapDefenseEvent.MonsterKilled;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ICheckTrapDefenseBdBuffQualityUp_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICheckTrapDefenseBdBuffQualityUp 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICheckTrapDefenseBdBuffQualityUp_SetValue());
	}

	public static ICheckTrapDefenseBdBuffQualityUp Create(Aki.TDConfigMgr.Quest.Fb.ICheckTrapDefenseBdBuffQualityUp? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICheckTrapDefenseBdBuffQualityUp
		{
			FbInstance = instance
		};
	}

	public static ICheckTrapDefenseBdBuffQualityUp CreateFromSetValue(ICheckTrapDefenseBdBuffQualityUp_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICheckTrapDefenseBdBuffQualityUp
		{
			PocoInterface = value
		};
	}

	public new ICheckTrapDefenseBdBuffQualityUp_SetValue ToSetValue()
	{
		return new ICheckTrapDefenseBdBuffQualityUp_SetValue
		{
			Type = Type
		};
	}
}
