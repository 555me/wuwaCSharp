using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class INearestEntity : ITeleportConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.INearestEntity? FbInstance;

	protected new INearestEntity_SetValue? PocoInterface;

	public override ETeleportType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETeleportType.FixedPos;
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

	private INearestEntity_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("INearestEntity 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new INearestEntity_SetValue());
	}

	public static INearestEntity Create(Aki.TDConfigMgr.Action.Fb.INearestEntity? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INearestEntity
		{
			FbInstance = instance
		};
	}

	public static INearestEntity CreateFromSetValue(INearestEntity_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INearestEntity
		{
			PocoInterface = value
		};
	}

	public new INearestEntity_SetValue ToSetValue()
	{
		return new INearestEntity_SetValue
		{
			Type = Type,
			EntityIds = EntityIds
		};
	}
}
