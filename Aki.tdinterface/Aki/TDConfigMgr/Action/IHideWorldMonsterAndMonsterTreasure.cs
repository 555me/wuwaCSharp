using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IHideWorldMonsterAndMonsterTreasure : IHideRangeType
{
	protected new Aki.TDConfigMgr.Action.Fb.IHideWorldMonsterAndMonsterTreasure? FbInstance;

	protected new IHideWorldMonsterAndMonsterTreasure_SetValue? PocoInterface;

	public override EHideType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EHideType.WorldMonsterAndMonsterTreasure;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IHideWorldMonsterAndMonsterTreasure_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IHideWorldMonsterAndMonsterTreasure 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IHideWorldMonsterAndMonsterTreasure_SetValue());
	}

	public static IHideWorldMonsterAndMonsterTreasure Create(Aki.TDConfigMgr.Action.Fb.IHideWorldMonsterAndMonsterTreasure? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IHideWorldMonsterAndMonsterTreasure
		{
			FbInstance = instance
		};
	}

	public static IHideWorldMonsterAndMonsterTreasure CreateFromSetValue(IHideWorldMonsterAndMonsterTreasure_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IHideWorldMonsterAndMonsterTreasure
		{
			PocoInterface = value
		};
	}

	public new IHideWorldMonsterAndMonsterTreasure_SetValue ToSetValue()
	{
		return new IHideWorldMonsterAndMonsterTreasure_SetValue
		{
			Type = Type
		};
	}
}
