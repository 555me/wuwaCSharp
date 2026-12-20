using System;
using Aki.TDConfigMgr.Action;
using AkiClient.Game.Aki.Render.RuntimeBP.SceneCapture_3To2;
using CSharpScript.Game.NewWorld.SceneItem;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventSendSceneActorsEvent : LevelEventBase
{
	public LevelEventSendSceneActorsEvent(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Invalid comparison between Unknown and I4
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		SendSceneActorEvent val = (SendSceneActorEvent)(object)((inParams is SendSceneActorEvent) ? inParams : null);
		if (val == null)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)80, "[LevelEventSendSceneActorsEvent] 参数不合法", default(ReadOnlySpan<(string, object)>));
		}
		else if ((int)val.ActorEvent.Type == 2)
		{
			ISceneActorEvent actorEvent = val.ActorEvent;
			HandleProjection3dTo2d((ISceneActorProjection3dTo2dEvent?)(object)((actorEvent is ISceneActorProjection3dTo2dEvent) ? actorEvent : null), context);
			FinishExecute(value: true);
		}
		else
		{
			Log.Instance.Info((ELogModule)122, (ELogAuthor)80, "[LevelEventSendSceneActorsEvent] LevelEvent向蓝图发送音乐节拍事件", new ReadOnlySpan<(string, object)>(("MusicEventType", (object)val.ActorEvent.Type)));
			GlobalData.BpEventManager.音乐节拍事件触发时.Broadcast(ESceneActorEventTypeExtensions.ToEnumString(val.ActorEvent.Type));
			FinishExecute(value: true);
		}
	}

	private void HandleProjection3dTo2d(ISceneActorProjection3dTo2dEvent? param, GeneralContext context)
	{
		if (param == null)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)105, "[LevelEventSendSceneActorsEvent] Projection3dTo2d参数不合法", default(ReadOnlySpan<(string, object)>));
			return;
		}
		AActor? sceneRefActor = GetSceneRefActor(param.BpActor.PathName, context);
		AActor sceneRefActor2 = GetSceneRefActor(param.PPVolume.PathName, context);
		if (!(sceneRefActor is BP_SceneCapture_3To2_C bP_SceneCapture_3To2_C))
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)105, "[LevelEventSendSceneActorsEvent] BpActor不是BP_SceneCapture_3To2_C", new ReadOnlySpan<(string, object)>(("RefPath", (object)param.BpActor.PathName)));
			return;
		}
		AKuroPostProcessVolume val = (AKuroPostProcessVolume)(object)((sceneRefActor2 is AKuroPostProcessVolume) ? sceneRefActor2 : null);
		if (val == null)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)105, "[LevelEventSendSceneActorsEvent] PPVolume不是KuroPostProcessVolume", new ReadOnlySpan<(string, object)>(("RefPath", (object)param.PPVolume.PathName)));
			return;
		}
		Log.Instance.Info((ELogModule)122, (ELogAuthor)105, "[LevelEventSendSceneActorsEvent] HandleProjection3dTo2d", default(ReadOnlySpan<(string, object)>));
		bP_SceneCapture_3To2_C.PPV = val;
		bP_SceneCapture_3To2_C.CaptureScene_Running();
	}

	private AActor? GetSceneRefActor(string pathName, GeneralContext context)
	{
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		if (!(context is EntityContext entityContext))
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)105, "[LevelEventSendSceneActorsEvent] 此事件只能配置在SceneActorRefComponent中", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		if (!entityContext.EntityId.HasValue)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)105, "[LevelEventSendSceneActorsEvent] EntityId不存在", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		Entity val = EntitySystem.Instance.Get(entityContext.EntityId.Value);
		if (val == null || !((ObjectBase)val).Valid)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)105, "[LevelEventSendSceneActorsEvent] 状态控制entity不存在", new ReadOnlySpan<(string, object)>(("EntityId", (object)entityContext.EntityId)));
			return null;
		}
		SceneItemReferenceComponent component = val.GetComponent<SceneItemReferenceComponent>();
		if (component == null)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)105, "[LevelEventSendSceneActorsEvent] 状态控制组件不存在", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		string[] array = pathName.Split('.');
		if (array.Length < 3)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)105, "[LevelEventSendSceneActorsEvent] actor路径错误", new ReadOnlySpan<(string, object)>(("RefPath", (object)pathName)));
			return null;
		}
		string text = array[1] + "." + array[2];
		if (!component.IsValidPlatFormPath(text))
		{
			return null;
		}
		UWorldSubsystem subsystem = UKuroRenderingRuntimeBPPluginBPLibrary.GetSubsystem((UObject)(object)GlobalData.World, TSubclassOf<UWorldSubsystem>.op_Implicit(UKuroActorSubsystem.StaticClass()));
		UWorldSubsystem obj = ((subsystem is UKuroActorSubsystem) ? subsystem : null);
		AActor val2 = ((obj != null) ? ((UKuroActorSubsystem)obj).GetActor(new FName(text)) : null);
		if (val2 == null || !((UnrealObject)val2).IsValid())
		{
			Log.Instance.Warn((ELogModule)122, (ELogAuthor)105, "[LevelEventSendSceneActorsEvent] 目标actor不存在", new ReadOnlySpan<(string, object)>(("RefPath", (object)pathName)));
			return null;
		}
		return val2;
	}
}
