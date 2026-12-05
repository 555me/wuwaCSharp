using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISceneActorMusicLightsEvent : ISceneActorEvent
{
	protected new Aki.TDConfigMgr.Action.Fb.ISceneActorMusicLightsEvent? FbInstance;

	protected new ISceneActorMusicLightsEvent_SetValue? PocoInterface;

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

	private ISceneActorMusicLightsEvent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISceneActorMusicLightsEvent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISceneActorMusicLightsEvent_SetValue());
	}

	public static ISceneActorMusicLightsEvent Create(Aki.TDConfigMgr.Action.Fb.ISceneActorMusicLightsEvent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISceneActorMusicLightsEvent
		{
			FbInstance = instance
		};
	}

	public static ISceneActorMusicLightsEvent CreateFromSetValue(ISceneActorMusicLightsEvent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISceneActorMusicLightsEvent
		{
			PocoInterface = value
		};
	}

	public new ISceneActorMusicLightsEvent_SetValue ToSetValue()
	{
		return new ISceneActorMusicLightsEvent_SetValue
		{
			Type = Type
		};
	}
}
