using System;
using Aki.Protocol;
using CSharpScript.Game.NewWorld.SceneItem;
using Google.Protobuf;
using UnrealEngine;

namespace CSharpScript.Game.Module.MechanismTimeline;

[Controller(0)]
public class MechanismTimelineController : ControllerBase
{
	private static MechanismTimelineController? _Instance;

	public static MechanismTimelineController Instance => _Instance;

	protected override bool OnInit()
	{
		bool result = ((ControllerBase)this).OnInit();
		UKuroMechanismTimelineSubsystem.GetSubSystem((UGameInstance)(object)GlobalData.GameInstance).BindMechanismEvent(DelegateUtils.ToManualReleaseDelegate<FTriggerMechanismEventDelegate>((Delegate)new Action<FName, FName, EMechanismEventExecuteType, UMovieSceneSequencePlayer, uint>(OnTriggerMechanismEvent)));
		return result;
	}

	protected override bool OnClear()
	{
		bool result = ((ControllerBase)this).OnClear();
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<FName, FName, EMechanismEventExecuteType, UMovieSceneSequencePlayer, uint>(OnTriggerMechanismEvent));
		return result;
	}

	private void OnTriggerMechanismEvent(FName eventType, FName eventName, EMechanismEventExecuteType executeType, UMovieSceneSequencePlayer sequencePlayer, uint sectionId)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		MechanismEventContext contextByPlayer = MechanismTimelineModel.Instance.GetContextByPlayer(sequencePlayer);
		if (contextByPlayer == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("eventName", eventName);
			buffer[1] = ("executeType", executeType);
			buffer[2] = ("sectionId", sectionId);
			instance.Error((ELogModule)74, (ELogAuthor)19, "MechanismTimelineController.OnTriggerMechanismEvent:找不到上下文", (ReadOnlySpan<(string, object)>)buffer);
		}
		else if (contextByPlayer is MechanismEventLevelPrefabContext mechanismEventLevelPrefabContext)
		{
			EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(mechanismEventLevelPrefabContext.PbDataId);
			if (entityByPbDataId == null || !entityByPbDataId.IsInit)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
				buffer2[0] = ("eventName", eventName);
				buffer2[1] = ("executeType", executeType);
				buffer2[2] = ("sectionId", sectionId);
				buffer2[3] = ("pbDataId", mechanismEventLevelPrefabContext.PbDataId);
				instance2.Error((ELogModule)107, (ELogAuthor)19, "MechanismTimelineController.OnTriggerMechanismEvent:实体还未初始化", (ReadOnlySpan<(string, object)>)buffer2);
				return;
			}
			WorldEntity? entity = entityByPbDataId.Entity;
			SceneItemEventListenerComponent sceneItemEventListenerComponent = ((entity != null) ? ((Entity)entity).GetComponent<SceneItemEventListenerComponent>() : null);
			if (sceneItemEventListenerComponent == null)
			{
				Log instance3 = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer3 = default;
				buffer3[0] = ("eventName", eventName);
				buffer3[1] = ("executeType", executeType);
				buffer3[2] = ("sectionId", sectionId);
				buffer3[3] = ("pbDataId", mechanismEventLevelPrefabContext.PbDataId);
				instance3.Error((ELogModule)107, (ELogAuthor)19, "MechanismTimelineController.OnTriggerMechanismEvent:找不到SceneItemEventListenerComponent组件", (ReadOnlySpan<(string, object)>)buffer3);
			}
			else
			{
				sceneItemEventListenerComponent.ExecuteEvent(sequencePlayer, ((object)eventType/*cast due to constrained. prefix*/).ToString(), ((object)eventName/*cast due to constrained. prefix*/).ToString(), executeType, mechanismEventLevelPrefabContext);
			}
		}
		else
		{
			Log instance4 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer4 = default;
			buffer4[0] = ("eventName", eventName);
			buffer4[1] = ("executeType", executeType);
			buffer4[2] = ("sectionId", sectionId);
			instance4.Error((ELogModule)74, (ELogAuthor)19, "MechanismTimelineController.OnTriggerMechanismEvent:暂未支持的上下文类型", (ReadOnlySpan<(string, object)>)buffer4);
		}
	}

	public void RequestSceneItemSequenceFrameStart(int playerId, long createDataId, string seqGuid, string eventName)
	{
		SceneItemSequenceFrameStartRequest val = SceneItemSequenceFrameStartRequest.Create();
		val.HostPlayerId = playerId;
		val.EntityId = createDataId;
		val.SeqGuid = seqGuid;
		val.EventName = eventName;
		Net.Instance.Call((ERequestMessageId)20858, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			SceneItemSequenceFrameStartResponse val2 = (SceneItemSequenceFrameStartResponse)msg;
			if (val2 != null && (int)val2.Code != 0)
			{
				Log.Instance.Error((ELogModule)74, (ELogAuthor)19, "MechanismTimelineController.RequestSceneItemSequenceFrameStart", new ReadOnlySpan<(string, object)>(("ErrorCode", (object)val2.Code)));
			}
		}), 0);
	}

	public void RequestSceneItemSequenceFrameEnd(int playerId, long createDataId, string seqGuid, string eventName)
	{
		SceneItemSequenceFrameEndRequest val = SceneItemSequenceFrameEndRequest.Create();
		val.HostPlayerId = playerId;
		val.EntityId = createDataId;
		val.SeqGuid = seqGuid;
		val.EventName = eventName;
		Net.Instance.Call((ERequestMessageId)24870, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			SceneItemSequenceFrameEndResponse val2 = (SceneItemSequenceFrameEndResponse)msg;
			if (val2 != null && (int)val2.Code != 0)
			{
				Log.Instance.Error((ELogModule)74, (ELogAuthor)19, "MechanismTimelineController.RequestSceneItemSequenceFrameEnd", new ReadOnlySpan<(string, object)>(("ErrorCode", (object)val2.Code)));
			}
		}), 0);
	}

	public static MechanismTimelineController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new MechanismTimelineController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MechanismTimelineController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
