using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class AwakeEntity : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.AwakeEntity? FbInstance;

	protected AwakeEntity_SetValue? PocoInterface;

	public virtual IAwakePosType? Position
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Position;
			}
			return PocoInterface?.Position;
		}
		set
		{
			GetOrCreatePoco().Position = value;
		}
	}

	public virtual bool? IsSnap
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsSnap;
			}
			return PocoInterface?.IsSnap;
		}
		set
		{
			GetOrCreatePoco().IsSnap = value;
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

	private AwakeEntity_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new AwakeEntity_SetValue());
	}

	public static AwakeEntity Create(Aki.TDConfigMgr.Action.Fb.AwakeEntity? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new AwakeEntity
		{
			FbInstance = instance
		};
	}

	public static AwakeEntity CreateFromSetValue(AwakeEntity_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new AwakeEntity
		{
			PocoInterface = value
		};
	}

	public AwakeEntity_SetValue ToSetValue()
	{
		return new AwakeEntity_SetValue
		{
			Position = Position,
			IsSnap = IsSnap,
			EntityIds = EntityIds
		};
	}
}
