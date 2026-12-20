using System;
using System.Collections.Generic;
using Aki.Protocol;
using AkiClient.Game.Aki.Render.RuntimeBP.Effect.Scene;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Module.Teleport;
using CSharpScript.Game.NewWorld.Character.Common.Component.Move;
using CSharpScript.Game.Render.Effect.PostProcess;
using CSharpScript.Game.Ui;
using Google.Protobuf;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.UnopenedArea;

public class UnopenedAreaPullback : IUnopenedAreaHandler
{
	private const int DISTANCE_FACOR = 100;

	private const double TOLERANCE_DISTANCE = 5.0;

	private const long TELEPORT_DELAY_TIME = 20000L;

	private const long TELEPORT_DELAY_TIME_GONDOLA = 5000L;

	private const double END_DISTANCE = 250.0;

	private const string TIPS_NAME = "NotOpenArea";

	private readonly string Reason = "Input Limited Action";

	private readonly double ToleranceDistance = 500.0;

	private bool BattleViewHide;

	private bool IsRunningPullback;

	private bool EnablePostProcess;

	private TimerHandle? TeleportTimer;

	private readonly Vector EnterLocation = Vector.Create();

	private readonly Vector PullbackDirect = Vector.Create();

	private readonly Vector CacheVector = Vector.Create();

	private readonly Vector CacheVector2 = Vector.Create();

	private CharacterActorComponent? ActorComp;

	private CharacterSkillComponent? SkillComp;

	private CharacterUnifiedStateComponent? StateComp;

	private EntityHandle? PlayerEntity;

	private int PullbackMoveHandle;

	public bool ForbidVehicleOnEnter => true;

	public bool GetInPullback => IsRunningPullback;

	public void Tick(float delta)
	{
		EntityHandle? playerEntity = PlayerEntity;
		if (playerEntity == null || !playerEntity.Valid)
		{
			return;
		}
		if (TeleportModel.Instance.IsTeleport || PlotModel.Instance.IsInPlot)
		{
			SetTeleportTimerPause(bPause: true);
			return;
		}
		SetTeleportTimerPause(bPause: false);
		double num = Vector.Dist2D(EnterLocation, ActorComp.ActorLocationProxy);
		if (EnablePostProcess)
		{
			float num2 = (float)MathUtils.Instance.SafeDivide(num, ToleranceDistance);
			num2 = MathUtils.Instance.Clamp(num2, 0f, 1f);
			SceneEffectStateManager.Instance.SetSceneEffectState(ESceneEffectStateType.AirWall, num2);
		}
		if (!IsRunningPullback && num > ToleranceDistance)
		{
			OpenGenericPrompt();
			OnRunPullback();
		}
		else if (IsRunningPullback && num < 250.0 && CheckStopBehaviourTree())
		{
			OnFinishPullback();
		}
	}

	private bool CheckStopBehaviourTree()
	{
		if (MapModel.Instance.IsInMapPolygon(ActorComp.ActorLocationProxy))
		{
			return true;
		}
		CacheVector.DeepCopy(ActorComp.ActorLocationProxy);
		CacheVector.Subtraction(EnterLocation, CacheVector);
		CacheVector.Z = 0.0;
		CacheVector2.DeepCopy(PullbackDirect);
		CacheVector2.Z = 0.0;
		if (CacheVector2.DotProduct(CacheVector) < 0.0)
		{
			return true;
		}
		return false;
	}

	private void OpenGenericPrompt()
	{
		EUiViewName? viewNameByPromptId = GenericPromptController.Instance.GetViewNameByPromptId("NotOpenArea");
		if (viewNameByPromptId.HasValue && !UiManager.Instance.IsViewOpen(viewNameByPromptId.Value))
		{
			GenericPromptController.Instance.ShowPromptByCode("NotOpenArea");
		}
	}

	private void OnRunPullback()
	{
		IsRunningPullback = true;
		Log.Instance.Info((ELogModule)59, (ELogAuthor)43, "开始执行拉回移动操作,禁用玩家输入", default(ReadOnlySpan<(string, object)>));
		EntityHandle? playerEntity = PlayerEntity;
		bool? flag;
		if (playerEntity == null)
		{
			flag = null;
		}
		else
		{
			WorldEntity? entity = playerEntity.Entity;
			flag = ((entity == null) ? ((bool?)null) : ((Entity)entity).GetComponent<RoleDriveVehicleComponent>()?.IsOnVehicle);
		}
		bool? flag2 = flag;
		bool valueOrDefault = flag2 == true;
		SetTeleportTimer(start: true, valueOrDefault);
		SetBattleViewVisibility(visible: false);
		StopActivity();
		if (!valueOrDefault)
		{
			MoveToEnterLocation(PlayerEntity);
		}
	}

	private void OnFinishPullback()
	{
		IsRunningPullback = false;
		Log.Instance.Info((ELogModule)59, (ELogAuthor)43, "退出拉回移动操作,恢复玩家控制", default(ReadOnlySpan<(string, object)>));
		SetTeleportTimer(start: false);
		SetBattleViewVisibility(visible: true);
		RegainActivity(PlayerEntity);
		InputDistributeController.Instance.RefreshInputTag();
	}

	public void Clear()
	{
		if (IsRunningPullback)
		{
			OnFinishPullback();
		}
		ToggleNotOpenFadeEffect(enable: false);
		SetTeleportTimer(start: false);
	}

	public bool OnEnter()
	{
		EnterLocation.DeepCopy(MapModel.Instance.GetLastSafeLocation());
		if (EnterLocation.IsNearlyZero(9.999999747378752E-05))
		{
			return false;
		}
		TeleportTimer = null;
		UpdateEntityInfo();
		ToggleNotOpenFadeEffect(enable: true);
		Log.Instance.Info((ELogModule)59, (ELogAuthor)43, "--------进入了未开放区域--------", new ReadOnlySpan<(string, object)>(("EnterLoc", (object)EnterLocation)));
		return true;
	}

	public void OnExit()
	{
		Log.Instance.Info((ELogModule)59, (ELogAuthor)43, "- - - - 离开了未开放区域- - - - ", default(ReadOnlySpan<(string, object)>));
		ToggleNotOpenFadeEffect(enable: false);
		if (IsRunningPullback)
		{
			OnFinishPullback();
		}
	}

	public void OnChangeRole(EntityHandle newEntityHandle, EntityHandle? oldEntityHandle)
	{
		if (newEntityHandle.Valid && newEntityHandle.Id != PlayerEntity?.Id)
		{
			EntityHandle playerEntity = PlayerEntity;
			UpdateEntityInfo(newEntityHandle);
			if (IsRunningPullback)
			{
				RegainActivity(playerEntity);
				OnRunPullback();
			}
		}
	}

	private void MoveToEnterLocation(EntityHandle handle)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		CheckTryExitClimbState(handle);
		CharacterMoveComponent component = ((Entity)handle.Entity).GetComponent<CharacterMoveComponent>();
		MoveCharacterPoint moveCharacterPoint = new MoveCharacterPoint
		{
			Index = 0,
			Position = EnterLocation
		};
		MoveCharacterConfig config = new MoveCharacterConfig
		{
			Points = OneOf<MoveCharacterPoint, IList<MoveCharacterPoint>>.op_Implicit(moveCharacterPoint),
			Navigation = false,
			IsFly = false,
			DebugMode = true,
			Loop = false,
			Distance = 0f,
			Callback = (ELevelEventState result) =>
			{
				if (IsRunningPullback && PlayerEntity?.Id == handle.Id)
				{
					OnFinishPullback();
				}
			},
			ReturnFalseWhenNavigationFailed = false
		};
		int pullbackMoveHandle = component.MoveAlongPath(config, "UnopenedAreaPullback.MoveToEnterLocation");
		if (IsRunningPullback && PlayerEntity?.Id == handle.Id)
		{
			PullbackMoveHandle = pullbackMoveHandle;
		}
	}

	private void CheckTryExitClimbState(EntityHandle handle)
	{
		WorldEntity? entity = handle.Entity;
		CharacterUnifiedStateComponent obj = ((entity != null) ? ((Entity)entity).CheckGetComponent<CharacterUnifiedStateComponent>() : null);
		if (obj != null && obj.PositionState == ECharPositionState.Climb)
		{
			WorldEntity? entity2 = handle.Entity;
			((entity2 != null) ? ((Entity)entity2).GetComponent<CharacterClimbComponent>() : null)?.ClimbPress(pressed: true);
		}
	}

	private void TeleportToEnterLocation()
	{
		if (!SceneTeamModel.Instance.IsAllNormalRoleDid())
		{
			if (IsRunningPullback)
			{
				OnFinishPullback();
			}
			Log.Instance.Info((ELogModule)59, (ELogAuthor)43, "在未开放区域待太久，开始传送", default(ReadOnlySpan<(string, object)>));
			RequestUnOpenedAreaPullback();
		}
	}

	private void RequestUnOpenedAreaPullback()
	{
		Net.Instance.Call((ERequestMessageId)29247, (IMessage)(object)UnOpenedAreaPullbackRequest.Create(), (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Invalid comparison between Unknown and I4
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			UnOpenedAreaPullbackResponse val = (UnOpenedAreaPullbackResponse)msg;
			if ((int)val.ErrorCode != 300196 && (int)val.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val.ErrorCode, (EResponseMessageId)24386);
			}
		}), 0);
	}

	private void RegainActivity(EntityHandle? entityHandle)
	{
		int pullbackMoveHandle = PullbackMoveHandle;
		PullbackMoveHandle = 0;
		if (entityHandle != null && entityHandle.Valid)
		{
			CharacterMoveComponent component = ((Entity)entityHandle.Entity).GetComponent<CharacterMoveComponent>();
			if (pullbackMoveHandle != 0 && component != null && component.MoveController.GetCurrentMoveHandleId() == pullbackMoveHandle)
			{
				component.StopMoveWithCallback(ELevelEventState.Success, "UnopenedAreaPullback.RegainActivity");
			}
			CharacterInputComponent component2 = ((Entity)entityHandle.Entity).GetComponent<CharacterInputComponent>();
			component2.ClearMoveVectorCache();
			component2.SetActive(value: true, EDisableInputReason.UnopenedAreaPullback);
			SetPlayerTag(entityHandle, addTag: false);
		}
	}

	private void StopActivity()
	{
		WorldEntity entity = PlayerEntity.Entity;
		CharacterHoverComponent component = ((Entity)entity).GetComponent<CharacterHoverComponent>();
		CharacterInputComponent component2 = ((Entity)entity).GetComponent<CharacterInputComponent>();
		if (component != null)
		{
			int num = GameplayTagDefine.EGameplayTagId["行为状态.动作状态.机甲喷射飞行.冲刺状态"];
			BaseTagComponent component3 = ((Entity)entity).GetComponent<BaseTagComponent>();
			if (component3 != null && component3.HasTag(num))
			{
				((Entity)entity).GetComponent<CharacterBuffComponent>()?.RemoveBuffByTag(num, "未开放区域拉回");
				ActorComp.SetActorVelocity(Vector.ZeroVectorProxy);
			}
			component2.ReleaseVerticalMoveInput();
		}
		EventSystem.Instance.Emit(EEventName.ForceReleaseInput, Reason);
		if (StateComp.DirectionState == ECharDirectionState.AimDirection)
		{
			StateComp.ExitAimStatus();
		}
		else
		{
			StateComp.SetDirectionState(StateComp.DirectionState);
		}
		bool flag = SkillComp?.CurrentSkill != null;
		if (flag)
		{
			SkillComp.EndOwnerAndFollowSkills();
		}
		if (component == null)
		{
			goto IL_0114;
		}
		if (!flag)
		{
			CharacterJetFlightComponent component4 = ((Entity)entity).GetComponent<CharacterJetFlightComponent>();
			if (component4 == null || !component4.IsOwnMode())
			{
				goto IL_0114;
			}
		}
		component.TryEnterHoverState("UnopenedAreaPullback.StopActivity");
		goto IL_011f;
		IL_011f:
		ActorComp.ClearInput();
		component2.ClearMoveVectorCache();
		component2.SetActive(value: false, EDisableInputReason.UnopenedAreaPullback);
		SetPlayerTag(PlayerEntity, addTag: true);
		InputDistributeController.Instance.RefreshInputTag();
		return;
		IL_0114:
		if (flag)
		{
			ResetCharacterState(0, 0);
		}
		goto IL_011f;
	}

	private void UpdateEntityInfo(EntityHandle? entityHandle = null)
	{
		if (entityHandle != null && entityHandle.Valid)
		{
			PlayerEntity = entityHandle;
		}
		else
		{
			PlayerEntity = CreatureModel.Instance.GetEntityById(Global.BaseCharacter.EntityId);
		}
		ActorComp = ((Entity)PlayerEntity.Entity).GetComponent<CharacterActorComponent>();
		SkillComp = ((Entity)PlayerEntity.Entity).GetComponent<CharacterSkillComponent>();
		StateComp = ((Entity)PlayerEntity.Entity).GetComponent<CharacterUnifiedStateComponent>();
	}

	private void ResetCharacterState(int lastMode, byte lastState)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		BaseTagComponent component = ((EntityComponent)ActorComp).Entity.GetComponent<BaseTagComponent>();
		if (lastMode == 0 || (component != null && component.HasTag(GameplayTagDefine.EGameplayTagId["角色.BaseRole.技能通用标识.幻象变身中"])))
		{
			ActorComp.Actor.KuroSetMovementMode(new SetMovementModeInfo
			{
				Mode = (EMovementMode)1,
				CustomMode = lastState,
				Context = "[UnopenedAreaPullback.ResetCharacterState] if true"
			});
		}
		else
		{
			ActorComp.Actor.KuroSetMovementMode(new SetMovementModeInfo
			{
				Mode = (EMovementMode)lastMode,
				CustomMode = lastState,
				Context = "[UnopenedAreaPullback.ResetCharacterState]"
			});
		}
	}

	private void SetBattleViewVisibility(bool visible)
	{
		if (visible && BattleViewHide)
		{
			BattleUiModel.Instance.ChildViewData.ShowBattleView(EBattleUiVisibleReason.AiPullback);
			BattleViewHide = false;
		}
		if (!visible && !BattleViewHide)
		{
			BattleUiModel.Instance.ChildViewData.HideBattleView(EBattleUiVisibleReason.AiPullback, new EBattleUiChild[1] { EBattleUiChild.BattleFloat });
			BattleViewHide = true;
		}
	}

	private void ToggleNotOpenFadeEffect(bool enable)
	{
		EnablePostProcess = enable;
		if (!enable)
		{
			SceneEffectStateManager.Instance.SetSceneEffectState(ESceneEffectStateType.AirWall, 0f);
		}
	}

	private void SetTeleportTimer(bool start, bool onVehicle = false)
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Expected Obj, but got Unknown
		if (!start)
		{
			if (TeleportTimer != null && TimerSystem.Instance.Has(TeleportTimer))
			{
				Log.Instance.Info((ELogModule)59, (ELogAuthor)43, "移除定时器传送", default(ReadOnlySpan<(string, object)>));
				TimerSystem.Instance.Remove(TeleportTimer);
			}
			TeleportTimer = null;
		}
		else if (TeleportTimer == null)
		{
			Log.Instance.Info((ELogModule)59, (ELogAuthor)43, "开启定时器传送", new ReadOnlySpan<(string, object)>(("Time", (object)20000L)));
			TeleportTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				TeleportToEnterLocation();
				TeleportTimer = null;
			}), (float)(onVehicle ? 5000 : 20000), (Stat)null, (string)null, true, 1f);
		}
	}

	private void SetTeleportTimerPause(bool bPause)
	{
		if (TeleportTimer == null || !TimerSystem.Instance.Has(TeleportTimer))
		{
			return;
		}
		if (bPause)
		{
			if (!TeleportTimer.IsPause())
			{
				Log.Instance.Info((ELogModule)59, (ELogAuthor)40, "暂停传送定时器", default(ReadOnlySpan<(string, object)>));
				TeleportTimer.Pause();
			}
		}
		else if (TeleportTimer.IsPause())
		{
			Log.Instance.Info((ELogModule)59, (ELogAuthor)40, "恢复传送定时器", default(ReadOnlySpan<(string, object)>));
			TeleportTimer.Resume();
		}
	}

	private void SetPlayerTag(EntityHandle handle, bool addTag)
	{
		if (handle != null && handle.Valid)
		{
			if (addTag)
			{
				BaseTagComponent component = ((Entity)handle.Entity).GetComponent<BaseTagComponent>();
				component?.AddTag(GameplayTagDefine.EGameplayTagId["角色.Common.BUFF通用标识.不能切人"]);
				component?.AddTag(GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止技能"]);
				component?.AddTag(GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止攻击"]);
			}
			if (!addTag)
			{
				BaseTagComponent component2 = ((Entity)handle.Entity).GetComponent<BaseTagComponent>();
				component2?.RemoveTag(GameplayTagDefine.EGameplayTagId["角色.Common.BUFF通用标识.不能切人"]);
				component2?.RemoveTag(GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止技能"]);
				component2?.RemoveTag(GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止攻击"]);
			}
		}
	}
}
