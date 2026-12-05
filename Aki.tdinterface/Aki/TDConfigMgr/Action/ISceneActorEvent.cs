using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISceneActorEvent
{
	protected Aki.TDConfigMgr.Action.Fb.ISceneActorEvent? FbInstance;

	protected ISceneActorEvent_SetValue? PocoInterface;

	public virtual ESceneActorEventType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESceneActorEventType.PlayMusicPlants;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ISceneActorEvent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISceneActorEvent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISceneActorEvent_SetValue());
	}

	public static ISceneActorEvent Create(Aki.TDConfigMgr.Action.Fb.ISceneActorEvent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISceneActorEvent
		{
			FbInstance = instance
		};
	}

	public static ISceneActorEvent CreateFromSetValue(ISceneActorEvent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISceneActorEvent
		{
			PocoInterface = value
		};
	}

	public ISceneActorEvent_SetValue ToSetValue()
	{
		return new ISceneActorEvent_SetValue
		{
			Type = Type
		};
	}
}
