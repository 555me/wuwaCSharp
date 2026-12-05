using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IFailureConditionHitTargetEntity : ITargetGearGroupFailureCondition
{
	protected new Aki.TDConfigMgr.Component.Fb.IFailureConditionHitTargetEntity? FbInstance;

	protected new IFailureConditionHitTargetEntity_SetValue? PocoInterface;

	public override ETargetGearGroupFailureCondition Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETargetGearGroupFailureCondition.ArbitraryState;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<int> EntityIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityIds;
			}
			return PocoInterface?.EntityIds;
		}
		set
		{
			GetOrCreatePoco().EntityIds = value;
		}
	}

	private IFailureConditionHitTargetEntity_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFailureConditionHitTargetEntity 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFailureConditionHitTargetEntity_SetValue());
	}

	public static IFailureConditionHitTargetEntity Create(Aki.TDConfigMgr.Component.Fb.IFailureConditionHitTargetEntity? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFailureConditionHitTargetEntity
		{
			FbInstance = instance
		};
	}

	public static IFailureConditionHitTargetEntity CreateFromSetValue(IFailureConditionHitTargetEntity_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFailureConditionHitTargetEntity
		{
			PocoInterface = value
		};
	}

	public new IFailureConditionHitTargetEntity_SetValue ToSetValue()
	{
		return new IFailureConditionHitTargetEntity_SetValue
		{
			Type = Type,
			EntityIds = EntityIds
		};
	}
}
