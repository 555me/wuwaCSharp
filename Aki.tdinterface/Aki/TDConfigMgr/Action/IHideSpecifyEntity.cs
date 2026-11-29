using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IHideSpecifyEntity : IHideRangeType
{
	protected new Aki.TDConfigMgr.Action.Fb.IHideSpecifyEntity? FbInstance;

	protected new IHideSpecifyEntity_SetValue? PocoInterface;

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

	private IHideSpecifyEntity_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IHideSpecifyEntity 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IHideSpecifyEntity_SetValue());
	}

	public static IHideSpecifyEntity Create(Aki.TDConfigMgr.Action.Fb.IHideSpecifyEntity? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IHideSpecifyEntity
		{
			FbInstance = instance
		};
	}

	public static IHideSpecifyEntity CreateFromSetValue(IHideSpecifyEntity_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IHideSpecifyEntity
		{
			PocoInterface = value
		};
	}

	public new IHideSpecifyEntity_SetValue ToSetValue()
	{
		return new IHideSpecifyEntity_SetValue
		{
			Type = Type,
			EntityIds = EntityIds
		};
	}
}
