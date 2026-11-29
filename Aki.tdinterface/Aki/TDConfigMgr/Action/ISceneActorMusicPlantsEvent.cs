using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISceneActorMusicPlantsEvent : ISceneActorEvent
{
	protected new Aki.TDConfigMgr.Action.Fb.ISceneActorMusicPlantsEvent? FbInstance;

	protected new ISceneActorMusicPlantsEvent_SetValue? PocoInterface;

	public override ESceneActorEventType Type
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

	private ISceneActorMusicPlantsEvent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISceneActorMusicPlantsEvent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISceneActorMusicPlantsEvent_SetValue());
	}

	public static ISceneActorMusicPlantsEvent Create(Aki.TDConfigMgr.Action.Fb.ISceneActorMusicPlantsEvent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISceneActorMusicPlantsEvent
		{
			FbInstance = instance
		};
	}

	public static ISceneActorMusicPlantsEvent CreateFromSetValue(ISceneActorMusicPlantsEvent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISceneActorMusicPlantsEvent
		{
			PocoInterface = value
		};
	}

	public new ISceneActorMusicPlantsEvent_SetValue ToSetValue()
	{
		return new ISceneActorMusicPlantsEvent_SetValue
		{
			Type = Type
		};
	}
}
