using System;
using System.Collections.Generic;
using System.Text.Json;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.DeadRevive;
using CSharpScript.Game.Module.Teleport;
using CSharpScript.Game.Ui;
using Google.Protobuf;

namespace CSharpScript.Game.LevelGamePlay.ResetPlayer;

public class ResetPlayerController : ControllerBase
{
	private static ResetPlayerController? _Instance;

	public static ResetPlayerController Instance => _Instance;

	protected override bool OnInit()
	{
		Net.Instance.Register((ENotifyMessageId)18972, (Action<IMessage, CallbackStatus>)ActionResetPosPrePerformanceNotify);
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		StopReset();
		return true;
	}

	protected override bool OnChangeMode()
	{
		StopReset();
		return true;
	}

	protected override bool OnClear()
	{
		Net.Instance.UnRegister((ENotifyMessageId)18972);
		return true;
	}

	private void ActionResetPosPrePerformanceNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected Obj, but got Unknown
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Expected Obj, but got Unknown
		ActionResetPosPrePerformanceNotify val = (ActionResetPosPrePerformanceNotify)msg;
		IActionResetReplyData replyData = new IActionResetReplyData
		{
			PlayerId = val.PlayerId,
			IncId = val.IncId,
			Index = val.Index
		};
		EntityHandle? getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		object obj;
		if (getCurrentEntity == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = getCurrentEntity.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<BaseTagComponent>() : null);
		}
		BaseTagComponent baseTagComponent = (BaseTagComponent)obj;
		if (SceneTeamModel.Instance.IsAllNormalRoleDid() || (baseTagComponent != null && baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.溺水"])))
		{
			Log.Instance.Warn((ELogModule)109, (ELogAuthor)49, "玩家重置时正在溺水或已死亡，不执行", default(ReadOnlySpan<(string, object)>));
			InterruptExecuteRequest(replyData);
			return;
		}
		ResetPlayerModel instance = ResetPlayerModel.Instance;
		if (instance.IsReseting)
		{
			Log.Instance.Warn((ELogModule)109, (ELogAuthor)49, "玩家重置中，不可重复执行", default(ReadOnlySpan<(string, object)>));
			InterruptExecuteRequest(replyData);
			return;
		}
		if (GetPlayerCueComp() == null)
		{
			Log.Instance.Error((ELogModule)109, (ELogAuthor)49, "执行重置时，玩家实体不存在", default(ReadOnlySpan<(string, object)>));
			InterruptExecuteRequest(replyData);
			return;
		}
		ResetPlayerPosWithPresentation val2 = Json.Parse<ResetPlayerPosWithPresentation>(val.Params, (JsonSerializerOptions)null);
		if (val2 == null)
		{
			Log.Instance.Error((ELogModule)109, (ELogAuthor)49, "执行重置时，参数错误", default(ReadOnlySpan<(string, object)>));
			InterruptExecuteRequest(replyData);
			return;
		}
		IResetPresentationFailure presentation = val2.Presentation;
		if ((int)((IPresentationType)presentation).Type != 0)
		{
			InterruptExecuteRequest(replyData);
			return;
		}
		IResetPresentationFailure val3 = presentation;
		List<int> gamePlayCues = val3.GamePlayCues;
		instance.IsReseting = true;
		InputDistributeController.Instance.RefreshInputTag();
		DeadReviveModel.Instance.SetSkipFallInjure(ESkipFallInjureReason.ResetPlayer, skip: true);
		EntityHandle getCurrentEntity2 = SceneTeamModel.Instance.GetCurrentEntity;
		object obj2;
		if (getCurrentEntity2 == null)
		{
			obj2 = null;
		}
		else
		{
			WorldEntity? entity2 = getCurrentEntity2.Entity;
			obj2 = ((entity2 != null) ? ((Entity)entity2).GetComponent<UeMovementTickManageComponent>() : null);
		}
		UeMovementTickManageComponent ueMovementTickManageComponent = (UeMovementTickManageComponent)obj2;
		if (ueMovementTickManageComponent != null)
		{
			((EntityComponent)ueMovementTickManageComponent).DisableByKey((EEntityDisableKey)8, true);
			instance.DisableMoveEntityHandle = getCurrentEntity2;
		}
		if (gamePlayCues != null)
		{
			BaseGameplayCueComponent playerCueComp = GetPlayerCueComp();
			if (playerCueComp != null)
			{
				foreach (int item in gamePlayCues)
				{
					instance.CueHandleSet.Add(playerCueComp.AddCue(item));
				}
			}
		}
		TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float num) =>
		{
			ContinueExecuteRequest(replyData);
		}), val3.Duration * 1000f, (Stat)null, (string)null, true, 1f);
	}

	private void InterruptExecuteRequest(IActionResetReplyData data)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		ActionResetPosPrePerformanceEndRequest val = new ActionResetPosPrePerformanceEndRequest();
		val.ContinueExecute = false;
		val.PlayerId = data.PlayerId;
		val.IncId = data.IncId;
		val.Index = data.Index;
		Net.Instance.Call((ERequestMessageId)26847, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)null, 0);
	}

	private void ContinueExecuteRequest(IActionResetReplyData data)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		ActionResetPosPrePerformanceEndRequest val = new ActionResetPosPrePerformanceEndRequest();
		val.ContinueExecute = true;
		val.PlayerId = data.PlayerId;
		val.IncId = data.IncId;
		val.Index = data.Index;
		Net.Instance.Call((ERequestMessageId)26847, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			ActionResetPosPrePerformanceEndResponse val2 = (ActionResetPosPrePerformanceEndResponse)msg;
			if (val2 == null || (int)val2.Code != 0)
			{
				Log.Instance.Error((ELogModule)109, (ELogAuthor)49, "玩家重置请求传送失败", default(ReadOnlySpan<(string, object)>));
				StopReset();
			}
			else if (!TeleportModel.Instance.IsTeleport)
			{
				StopReset();
			}
			else
			{
				if (GameModeModel.Instance.LoadingPhase < ELoadingPhase.OpenLoadingEnd)
				{
					EventSystem.Instance.Add(EEventName.TeleportOpenLoadingEnd, (Action)OnTeleportOpenLoadingEnd);
				}
				else
				{
					RemovePlayerCue();
				}
				EventSystem.Instance.Add<TeleportContext>(EEventName.TeleportComplete, OnTeleportComplete);
			}
		}), 0);
	}

	private void OnTeleportOpenLoadingEnd()
	{
		EventSystem.Instance.Remove(EEventName.TeleportOpenLoadingEnd, (Action)OnTeleportOpenLoadingEnd);
		RemovePlayerCue();
	}

	private void OnTeleportComplete(TeleportContext? _)
	{
		EventSystem.Instance.Remove(EEventName.TeleportComplete, (Delegate)new Action<TeleportContext>(OnTeleportComplete));
		StopReset();
	}

	private void StopReset()
	{
		ResetPlayerModel instance = ResetPlayerModel.Instance;
		if (!instance.IsReseting)
		{
			return;
		}
		instance.IsReseting = false;
		InputDistributeController.Instance.RefreshInputTag();
		RemovePlayerCue();
		DeadReviveModel.Instance.SetSkipFallInjure(ESkipFallInjureReason.ResetPlayer, skip: false);
		EntityHandle disableMoveEntityHandle = instance.DisableMoveEntityHandle;
		if (disableMoveEntityHandle != null && disableMoveEntityHandle.Valid)
		{
			WorldEntity? entity = disableMoveEntityHandle.Entity;
			UeMovementTickManageComponent obj = ((entity != null) ? ((Entity)entity).GetComponent<UeMovementTickManageComponent>() : null);
			if (obj != null)
			{
				((EntityComponent)obj).EnableByKey((EEntityDisableKey)8, true);
			}
		}
		instance.DisableMoveEntityHandle = null;
	}

	private void RemovePlayerCue()
	{
		ResetPlayerModel instance = ResetPlayerModel.Instance;
		if (instance.CueHandleSet.Count <= 0)
		{
			return;
		}
		BaseGameplayCueComponent playerCueComp = GetPlayerCueComp();
		if (playerCueComp == null)
		{
			instance.CueHandleSet.Clear();
			return;
		}
		foreach (int item in instance.CueHandleSet)
		{
			playerCueComp.RemoveCueByHandle(item);
		}
	}

	private BaseGameplayCueComponent? GetPlayerCueComp()
	{
		int playerId = CreatureModel.Instance.GetPlayerId();
		WorldEntity? playerEntity = FormationDataController.Instance.GetPlayerEntity(playerId);
		if (playerEntity == null)
		{
			return null;
		}
		return ((Entity)playerEntity).GetComponent<PlayerGameplayCueComponent>();
	}

	public static ResetPlayerController GetOrCreateInstance()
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
		_Instance = new ResetPlayerController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ResetPlayerController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
