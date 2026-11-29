using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IHideWorldEntityAndLevelPlay : IHideRangeType
{
	protected new Aki.TDConfigMgr.Action.Fb.IHideWorldEntityAndLevelPlay? FbInstance;

	protected new IHideWorldEntityAndLevelPlay_SetValue? PocoInterface;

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

	public virtual List<int>? ExcludeEntities
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ExcludeEntities;
			}
			return PocoInterface?.ExcludeEntities;
		}
		set
		{
			GetOrCreatePoco().ExcludeEntities = value;
		}
	}

	private IHideWorldEntityAndLevelPlay_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IHideWorldEntityAndLevelPlay 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IHideWorldEntityAndLevelPlay_SetValue());
	}

	public static IHideWorldEntityAndLevelPlay Create(Aki.TDConfigMgr.Action.Fb.IHideWorldEntityAndLevelPlay? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IHideWorldEntityAndLevelPlay
		{
			FbInstance = instance
		};
	}

	public static IHideWorldEntityAndLevelPlay CreateFromSetValue(IHideWorldEntityAndLevelPlay_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IHideWorldEntityAndLevelPlay
		{
			PocoInterface = value
		};
	}

	public new IHideWorldEntityAndLevelPlay_SetValue ToSetValue()
	{
		return new IHideWorldEntityAndLevelPlay_SetValue
		{
			Type = Type,
			ExcludeEntities = ExcludeEntities
		};
	}
}
