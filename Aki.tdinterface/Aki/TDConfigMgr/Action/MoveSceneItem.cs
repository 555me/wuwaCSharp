using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class MoveSceneItem : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.MoveSceneItem? FbInstance;

	protected MoveSceneItem_SetValue? PocoInterface;

	public virtual int EntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.EntityId;
		}
		set
		{
			GetOrCreatePoco().EntityId = value;
		}
	}

	public virtual bool? StopBeforeMove
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.StopBeforeMove;
			}
			return PocoInterface?.StopBeforeMove;
		}
		set
		{
			GetOrCreatePoco().StopBeforeMove = value;
		}
	}

	public virtual IMoveSceneItemType MoveConfig
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MoveConfig;
			}
			return PocoInterface?.MoveConfig;
		}
		set
		{
			GetOrCreatePoco().MoveConfig = value;
		}
	}

	public virtual bool? BypassClientResponse
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BypassClientResponse;
			}
			return PocoInterface?.BypassClientResponse;
		}
		set
		{
			GetOrCreatePoco().BypassClientResponse = value;
		}
	}

	private MoveSceneItem_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("MoveSceneItem 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new MoveSceneItem_SetValue());
	}

	public static MoveSceneItem Create(Aki.TDConfigMgr.Action.Fb.MoveSceneItem? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new MoveSceneItem
		{
			FbInstance = instance
		};
	}

	public static MoveSceneItem CreateFromSetValue(MoveSceneItem_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new MoveSceneItem
		{
			PocoInterface = value
		};
	}

	public MoveSceneItem_SetValue ToSetValue()
	{
		return new MoveSceneItem_SetValue
		{
			EntityId = EntityId,
			StopBeforeMove = StopBeforeMove,
			MoveConfig = MoveConfig,
			BypassClientResponse = BypassClientResponse
		};
	}
}
