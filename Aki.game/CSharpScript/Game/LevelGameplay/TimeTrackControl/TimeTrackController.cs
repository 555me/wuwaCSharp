using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.StaticScene;
using CSharpScript.Game.Module.Interaction;
using CSharpScript.Game.NewWorld.SceneItem;
using CSharpScript.Game.NewWorld.SceneItem.Common.Component;
using CSharpScript.Game.Ui;
using Google.Protobuf;

namespace CSharpScript.Game.LevelGamePlay.TimeTrackControl;

public class TimeTrackController : UiControllerBase
{
	private Action<bool>? Callback;

	private static TimeTrackController? _Instance;

	public static TimeTrackController Instance => _Instance;

	protected override void OnAddEvents()
	{
		if (!EventSystem.Instance.Has(EEventName.CameraViewTargetChanged, (Delegate)new Action<float, string>(OnViewTargetChanged)))
		{
			EventSystem.Instance.Add<float, string>(EEventName.CameraViewTargetChanged, OnViewTargetChanged);
		}
	}

	protected override void OnRemoveEvents()
	{
		if (EventSystem.Instance.Has(EEventName.CameraViewTargetChanged, (Delegate)new Action<float, string>(OnViewTargetChanged)))
		{
			EventSystem.Instance.Remove(EEventName.CameraViewTargetChanged, (Delegate)new Action<float, string>(OnViewTargetChanged));
		}
	}

	protected void SafeRegisterEvents(EntityHandle inEntity)
	{
		if (!EventSystem.Instance.HasWithTarget((object)inEntity.Entity, EEventName.RemoveEntity, (Delegate)new Action<ERemoveEntityType, EntityHandle>(OnRemoveEntity)))
		{
			EventSystem.Instance.AddWithTarget((object)inEntity.Entity, EEventName.RemoveEntity, (Delegate)new Action<ERemoveEntityType, EntityHandle>(OnRemoveEntity));
		}
	}

	protected void SafeUnRegisterEvents(EntityHandle inEntityHandle)
	{
		if (EventSystem.Instance.HasWithTarget((object)inEntityHandle.Entity, EEventName.RemoveEntity, (Delegate)new Action<ERemoveEntityType, EntityHandle>(OnRemoveEntity)))
		{
			EventSystem.Instance.RemoveWithTarget((object)inEntityHandle.Entity, EEventName.RemoveEntity, (Delegate)new Action<ERemoveEntityType, EntityHandle>(OnRemoveEntity));
		}
	}

	private void CameraViewTargetEnd(float _)
	{
		FinishCallback(value: true);
	}

	protected void OnViewTargetChanged(float blendTime, string cameraName)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected Obj, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected Obj, but got Unknown
		if (!(cameraName != "MainCamera") && CameraController.Instance.MainModel.IsToLockOnCameraMode() && Callback != null)
		{
			if (blendTime <= 1f)
			{
				TimerSystem.Instance.Delay((TTimerAction)CameraViewTargetEnd, 1000f, (Stat)null, (string)null, true, 1f);
			}
			else
			{
				TimerSystem.Instance.Delay((TTimerAction)CameraViewTargetEnd, (float)(long)(blendTime * 1000f), (Stat)null, (string)null, true, 1f);
			}
		}
	}

	public void OpenTimeTrackControlView(long entityId, int index, Action<bool>? callback = null)
	{
		if (UiManager.Instance.IsViewOpen(EUiViewName.TimeTrackControlView))
		{
			if (callback != null)
			{
				callback(obj: false);
				Callback = null;
			}
		}
		else
		{
			TimeTrackControlModel.Instance.SetCurrentTimeTrackControl(entityId, index);
			EntityHandle entity = CreatureModel.Instance.GetEntity(entityId);
			SafeRegisterEvents(entity);
			Callback = callback;
			TimelineTraceStartRequest(entityId, index);
		}
	}

	public void HandleTimeTrackControlViewClose()
	{
		TimelineTraceExitRequest();
		EntityHandle? entity = CreatureModel.Instance.GetEntity(TimeTrackControlModel.Instance.RefEntityId);
		object obj;
		if (entity == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity2 = entity.Entity;
			obj = ((entity2 != null) ? ((Entity)entity2).GetComponent<SceneItemReferenceComponent>() : null);
		}
		((SceneItemReferenceComponent)obj)?.ForceExitSeqCamera();
		StaticSceneModel.Instance.IsNotAutoExitSceneCamera = false;
		StaticSceneModel.Instance.IsForceKeepUi = false;
	}

	public void TimelineTraceStartRequest(long entityId, int index)
	{
		long creatureDataId = TimeTrackControlModel.Instance.CreatureDataId;
		if (creatureDataId == 0L)
		{
			Log.Instance.Warn((ELogModule)101, (ELogAuthor)7, "时间控制装置启动请求:当前没有有效的控制实体", default(ReadOnlySpan<(string, object)>));
		}
		Action<IMessage, CallbackStatus> action = (IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			TimelineTraceStartResponse val2 = (TimelineTraceStartResponse)msg;
			if (val2 == null)
			{
				Log.Instance.Info((ELogModule)101, (ELogAuthor)46, "时间控制装置启动请求:response请求失败", new ReadOnlySpan<(string, object)>(("entityid", (object)entityId)));
				FinishCallback(value: false);
			}
			else
			{
				TimeTrackControlModel.Instance.InitControlInfo(val2);
				StaticSceneModel.Instance.IsNotAutoExitSceneCamera = true;
				StaticSceneModel.Instance.IsForceKeepUi = true;
				if (HandleStaticSceneSeq((IList<long>)val2.EntityIds, entityId))
				{
					Log.Instance.Info((ELogModule)101, (ELogAuthor)46, "时间控制装置启动请求:HandleStaticSceneSeq成功", new ReadOnlySpan<(string, object)>(("entityid", (object)entityId)));
				}
				else
				{
					TsInteractionUtils.ClearCurrentOpenViewName();
					HandleTimeTrackControlViewClose();
					FinishCallback(value: false);
					Log.Instance.Info((ELogModule)101, (ELogAuthor)46, "时间控制装置启动请求:HandleStaticSceneSeq失败", new ReadOnlySpan<(string, object)>(("entityid", (object)entityId)));
				}
			}
		};
		TimelineTraceStartRequest val = TimelineTraceStartRequest.Create();
		val.EntityId = creatureDataId;
		val.Index = index;
		Net.Instance.Call((ERequestMessageId)29145, (IMessage)(object)val, action, 0);
	}

	public void TimelineTraceControlRequest(bool inForward)
	{
		long creatureDataId = TimeTrackControlModel.Instance.CreatureDataId;
		if (creatureDataId == 0L)
		{
			Log.Instance.Warn((ELogModule)101, (ELogAuthor)7, "时间控制装置变更请求:当前没有有效的控制实体", default(ReadOnlySpan<(string, object)>));
		}
		TimeTrackControlModel.Instance.CanUpdated = false;
		Action<IMessage, CallbackStatus> action = (IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Invalid comparison between Unknown and I4
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			TimelineTraceControlResponse val2 = (TimelineTraceControlResponse)msg;
			TimeTrackControlModel.Instance.CanUpdated = true;
			if (val2 != null)
			{
				if ((int)val2.Code == 1000070)
				{
					EventSystem.Instance.Emit<int, ErrorCode>(EEventName.OnTimeTrackControlUpdate, val2.ControlPoint, val2.Code);
				}
				else if ((int)val2.Code == 0)
				{
					int controlPoint = TimeTrackControlModel.Instance.ControlPoint;
					TimeTrackControlModel.Instance.UpdateControlInfo(val2.ControlPoint);
					HandleControlEntitySeq(controlPoint, val2.ControlPoint);
					EventSystem.Instance.Emit<int, ErrorCode>(EEventName.OnTimeTrackControlUpdate, val2.ControlPoint, val2.Code);
				}
			}
		};
		TimelineTraceControlRequest val = TimelineTraceControlRequest.Create();
		val.Forward = inForward;
		val.EntityId = creatureDataId;
		Net.Instance.Call((ERequestMessageId)26029, (IMessage)(object)val, action, 0);
	}

	public void TimelineTraceExitRequest()
	{
		long creatureDataId = TimeTrackControlModel.Instance.CreatureDataId;
		if (creatureDataId == 0L)
		{
			Log.Instance.Warn((ELogModule)101, (ELogAuthor)7, "时间控制装置退出请求:当前没有有效的控制实体", default(ReadOnlySpan<(string, object)>));
		}
		TimelineTraceExitRequest val = TimelineTraceExitRequest.Create();
		val.EntityId = creatureDataId;
		Net.Instance.Call((ERequestMessageId)28107, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)null, 0);
	}

	private void OnRemoveEntity(ERemoveEntityType removeType, EntityHandle handle)
	{
		Instance.SafeUnRegisterEvents(handle);
		if (UiManager.Instance.IsViewOpen(EUiViewName.TimeTrackControlView))
		{
			UiManager.Instance.CloseView(EUiViewName.TimeTrackControlView);
		}
	}

	private bool HandleStaticSceneSeq(IList<long> inIds, long entityId)
	{
		if (inIds == null || inIds.Count == 0)
		{
			Log.Instance.Info((ELogModule)101, (ELogAuthor)46, "时间控制装置启动请求:失败，inId数组长度异常", new ReadOnlySpan<(string, object)>(("entityid", (object)entityId)));
			FinishCallback(value: false);
			return false;
		}
		for (int num = inIds.Count - 1; num >= 0; num--)
		{
			long num2 = inIds[num];
			EntityHandle entity = CreatureModel.Instance.GetEntity(num2);
			if (entity != null && entity.Valid)
			{
				WorldEntity? entity2 = entity.Entity;
				SceneItemReferenceComponent sceneItemReferenceComponent = ((entity2 != null) ? ((Entity)entity2).GetComponent<SceneItemReferenceComponent>() : null);
				if (sceneItemReferenceComponent != null && sceneItemReferenceComponent.ForceEnterSeqCamera())
				{
					TimeTrackControlModel.Instance.RefEntityId = num2;
					TimeTrackControlModel.Instance.RefTrueEntityId = entityId;
					return true;
				}
			}
		}
		Log.Instance.Info((ELogModule)101, (ELogAuthor)46, "时间控制装置启动请求:失败，没找到合适的entityId", new ReadOnlySpan<(string, object)>(("entityid", (object)entityId)));
		FinishCallback(value: false);
		return false;
	}

	private void HandleControlEntitySeq(int oldPoint, int newPoint)
	{
		EntityHandle controllerEntity = TimeTrackControlModel.Instance.ControllerEntity;
		if (controllerEntity == null || !controllerEntity.Valid)
		{
			Log.Instance.Warn((ELogModule)101, (ELogAuthor)40, "时间控制装置自身表现变化:当前没有有效的控制实体", default(ReadOnlySpan<(string, object)>));
			return;
		}
		SceneItemTimeTrackControlComponent component = ((Entity)controllerEntity.Entity).GetComponent<SceneItemTimeTrackControlComponent>();
		if (TimeTrackControlModel.Instance.GetConfigStatesCounts() >= 2 && newPoint != oldPoint)
		{
			component?.PlayActiveSeqForDuration(newPoint < oldPoint, -1f);
		}
	}

	public void FinishCallback(bool value)
	{
		if (Callback != null)
		{
			Log.Instance.Info((ELogModule)101, (ELogAuthor)46, "时间控制装置启动请求:FinishCallback", default(ReadOnlySpan<(string, object)>));
			Callback(value);
			Callback = null;
		}
	}

	public static TimeTrackController GetOrCreateInstance()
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
		_Instance = new TimeTrackController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static TimeTrackController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
