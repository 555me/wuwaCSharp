using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class StopSceneItemMove : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.StopSceneItemMove? FbInstance;

	protected StopSceneItemMove_SetValue? PocoInterface;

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

	public virtual EStopSceneItemMoveType? StopType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.StopType;
			}
			return PocoInterface?.StopType;
		}
		set
		{
			GetOrCreatePoco().StopType = value;
		}
	}

	private StopSceneItemMove_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("StopSceneItemMove 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new StopSceneItemMove_SetValue());
	}

	public static StopSceneItemMove Create(Aki.TDConfigMgr.Action.Fb.StopSceneItemMove? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new StopSceneItemMove
		{
			FbInstance = instance
		};
	}

	public static StopSceneItemMove CreateFromSetValue(StopSceneItemMove_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new StopSceneItemMove
		{
			PocoInterface = value
		};
	}

	public StopSceneItemMove_SetValue ToSetValue()
	{
		return new StopSceneItemMove_SetValue
		{
			EntityIds = EntityIds,
			StopType = StopType
		};
	}
}
