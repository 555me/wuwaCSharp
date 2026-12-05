using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IHideSpecifyEntityGroup : IHideGroupType
{
	protected new Aki.TDConfigMgr.Action.Fb.IHideSpecifyEntityGroup? FbInstance;

	protected new IHideSpecifyEntityGroup_SetValue? PocoInterface;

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

	public virtual bool? ForceClean
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ForceClean;
			}
			return PocoInterface?.ForceClean;
		}
		set
		{
			GetOrCreatePoco().ForceClean = value;
		}
	}

	private IHideSpecifyEntityGroup_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IHideSpecifyEntityGroup 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IHideSpecifyEntityGroup_SetValue());
	}

	public static IHideSpecifyEntityGroup Create(Aki.TDConfigMgr.Action.Fb.IHideSpecifyEntityGroup? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IHideSpecifyEntityGroup
		{
			FbInstance = instance
		};
	}

	public static IHideSpecifyEntityGroup CreateFromSetValue(IHideSpecifyEntityGroup_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IHideSpecifyEntityGroup
		{
			PocoInterface = value
		};
	}

	public new IHideSpecifyEntityGroup_SetValue ToSetValue()
	{
		return new IHideSpecifyEntityGroup_SetValue
		{
			Type = Type,
			EntityIds = EntityIds,
			ForceClean = ForceClean
		};
	}
}
