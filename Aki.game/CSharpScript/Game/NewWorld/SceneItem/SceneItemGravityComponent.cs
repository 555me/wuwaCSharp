using System;
using System.Collections.Generic;
using Aki.Game.Module.GenericPrompt.CountDown;
using Aki.Game.NewWorld.Character.Custom.Components.Range;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.NewWorld.Character.Common.Component;
using CSharpScript.Game.NewWorld.Common.Component;
using CSharpScript.Game.NewWorld.Pawn.Component;
using CSharpScript.Game.NewWorld.SceneItem.Common.Component;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem;

public class SceneItemGravityComponent : EntityComponent
{
	private enum ESceneItemGravityState
	{
		AtTop,
		AtBottom,
		Rising,
		Falling
	}

	private const int CHECK_DISTANCE_INTERVAL = 100;

	private CreatureDataComponent? CreatureDataComp;

	private SceneItemActorComponent? ActorComp;

	private LevelTagComponent? TagComp;

	private SceneItemStateComponent? StateComp;

	private SceneItemPropertyComponent? PropComp;

	private TrampleComponent? CompConfig;

	private ESceneItemGravityState AnimState;

	private float AnimConfigMsTime;

	private float UpAnimConfigMsTime;

	private float DownAnimPlayedMsTime;

	private int? TickDisableHandle;

	private float CustomTimeDilation = 1f;

	private CountDownTipHandle TipHandle = CountDownTipHandle.Invalid;

	private float ShowLandTipRange = -1f;

	private float HideLandTipRange = -1f;

	private bool ShowingLandTip;

	private TimerHandle? CheckDistanceTimerHandle;

	public List<ActionInfo>? ActivateActions
	{
		get
		{
			TrampleComponent? compConfig = CompConfig;
			if (compConfig == null)
			{
				return null;
			}
			return compConfig.EnterActions;
		}
	}

	public List<ActionInfo>? DeactivateActions
	{
		get
		{
			TrampleComponent? compConfig = CompConfig;
			if (compConfig == null)
			{
				return null;
			}
			return compConfig.ExitActions;
		}
	}

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	public override bool NeedChangeTimeDilationInternal => true;

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		object? param = args.GetP1<CreateEntityData>().GetParam<SceneItemGravityComponent>();
		TrampleComponent val = (TrampleComponent)((param is TrampleComponent) ? param : null);
		if (val == null)
		{
			return false;
		}
		CreatureDataComp = ((EntityComponent)this).Entity.CheckGetComponent<CreatureDataComponent>();
		CompConfig = val;
		AnimConfigMsTime = CompConfig.DownTime / 0.001f;
		if (CompConfig.UpTime.HasValue)
		{
			UpAnimConfigMsTime = ((CompConfig.UpTime.Value > 0f) ? (CompConfig.UpTime.Value / 0.001f) : 0f);
		}
		else
		{
			UpAnimConfigMsTime = AnimConfigMsTime;
		}
		if (CompConfig.ShowLandTipRadius != null)
		{
			ShowLandTipRange = CompConfig.ShowLandTipRadius.EnterRadius;
			HideLandTipRange = CompConfig.ShowLandTipRadius.LeaveRadius;
		}
		return true;
	}

	protected override bool OnStart()
	{
		ActorComp = ((EntityComponent)this).Entity.CheckGetComponent<SceneItemActorComponent>();
		TagComp = ((EntityComponent)this).Entity.CheckGetComponent<LevelTagComponent>();
		StateComp = ((EntityComponent)this).Entity.CheckGetComponent<SceneItemStateComponent>();
		PropComp = ((EntityComponent)this).Entity.CheckGetComponent<SceneItemPropertyComponent>();
		if (!EventSystem.Instance.HasWithTarget<bool, EntityHandle>(((EntityComponent)this).Entity, EEventName.OnEntityInOutRangeLocal, OnEntityInOutRangeLocal))
		{
			EventSystem.Instance.AddWithTarget<bool, EntityHandle>(((EntityComponent)this).Entity, EEventName.OnEntityInOutRangeLocal, OnEntityInOutRangeLocal);
		}
		if (!RangeComponentMessageManager.Instance.HasMessage(((EntityComponent)this).Entity, (AccessRangeType)0, (AccessRangeResultType)1, OnServerMessageEmit))
		{
			RangeComponentMessageManager.Instance.RegisterMessage(((EntityComponent)this).Entity, (AccessRangeType)0, (AccessRangeResultType)1, OnServerMessageEmit);
		}
		return true;
	}

	protected override void OnActivate()
	{
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Expected Obj, but got Unknown
		if (EventSystem.Instance.HasWithTarget<int, bool>(((EntityComponent)this).Entity, EEventName.OnSceneItemStateChange, OnSceneItemStateChange))
		{
			Log instance = Log.Instance;
			(string, object) reference = ("PbDataId", CreatureDataComp?.GetPbDataId());
			instance.Error((ELogModule)4, (ELogAuthor)32, "SceneItemGravityComponent.OnActivate: 重复添加事件", new ReadOnlySpan<(string, object)>(in reference));
		}
		else
		{
			EventSystem.Instance.AddWithTarget<int, bool>(((EntityComponent)this).Entity, EEventName.OnSceneItemStateChange, OnSceneItemStateChange);
		}
		EventSystem.Instance.AddWithTarget<bool>(((EntityComponent)this).Entity, EEventName.OnSceneItemLockPropChange, OnSceneItemLockPropChange);
		if (!EventSystem.Instance.HasWithTarget(((EntityComponent)this).Entity, EEventName.OnSceneInteractionLoadCompleted, OnSceneInteractionLoadCompleted))
		{
			EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.OnSceneInteractionLoadCompleted, OnSceneInteractionLoadCompleted);
		}
		if (ActorComp.GetIsSceneInteractionLoadCompleted())
		{
			OnSceneInteractionLoadCompleted();
		}
		TrampleComponent? compConfig = CompConfig;
		if (((compConfig != null) ? compConfig.ShowLandTipRadius : null) != null)
		{
			CheckDistanceTimerHandle = TimerSystem.Instance.Forever((TTimerAction)((float _) =>
			{
				CheckPlayerDistance();
			}), 100f, 1f, (Stat)null, (string)null, true);
		}
	}

	protected override bool OnEnd()
	{
		if (EventSystem.Instance.HasWithTarget<bool, EntityHandle>(((EntityComponent)this).Entity, EEventName.OnEntityInOutRangeLocal, OnEntityInOutRangeLocal))
		{
			EventSystem.Instance.RemoveWithTarget<bool, EntityHandle>(((EntityComponent)this).Entity, EEventName.OnEntityInOutRangeLocal, OnEntityInOutRangeLocal);
		}
		if (EventSystem.Instance.HasWithTarget<bool>(((EntityComponent)this).Entity, EEventName.OnSceneItemLockPropChange, OnSceneItemLockPropChange))
		{
			EventSystem.Instance.RemoveWithTarget<bool>(((EntityComponent)this).Entity, EEventName.OnSceneItemLockPropChange, OnSceneItemLockPropChange);
		}
		if (EventSystem.Instance.HasWithTarget<int, bool>(((EntityComponent)this).Entity, EEventName.OnSceneItemStateChange, OnSceneItemStateChange))
		{
			EventSystem.Instance.RemoveWithTarget<int, bool>(((EntityComponent)this).Entity, EEventName.OnSceneItemStateChange, OnSceneItemStateChange);
		}
		if (EventSystem.Instance.HasWithTarget(((EntityComponent)this).Entity, EEventName.OnSceneInteractionLoadCompleted, OnSceneInteractionLoadCompleted))
		{
			EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.OnSceneInteractionLoadCompleted, OnSceneInteractionLoadCompleted);
		}
		if (RangeComponentMessageManager.Instance.HasMessage(((EntityComponent)this).Entity, (AccessRangeType)0, (AccessRangeResultType)1, OnServerMessageEmit))
		{
			RangeComponentMessageManager.Instance.UnRegisterMessage(((EntityComponent)this).Entity, (AccessRangeType)0, (AccessRangeResultType)1, OnServerMessageEmit);
		}
		if (CheckDistanceTimerHandle != null)
		{
			TimerSystem.Instance.Remove(CheckDistanceTimerHandle);
			CheckDistanceTimerHandle = null;
		}
		ForceCloseCountDownTip();
		return true;
	}

	protected override void OnTick(float delta)
	{
		TickState(delta * CustomTimeDilation);
	}

	protected override void OnChangeTimeDilation(float timeDilation)
	{
		CustomTimeDilation = timeDilation * (((EntityComponent)this).Entity.GetComponent<PawnTimeScaleComponent>()?.CurrentTimeScale ?? 1f);
	}

	private void OnSceneItemStateChange(int stateId, bool isReady)
	{
		OnSceneItemStateChange();
	}

	private void OnSceneItemStateChange()
	{
		HandleServerChangedState();
	}

	private void OnSceneItemLockPropChange(bool bLock)
	{
		EnableStateTick("[SceneItemGravityComponent] 锁定属性改变");
	}

	private void OnSceneInteractionLoadCompleted()
	{
		EnableStateTick("[SceneItemGravityComponent] 场景交互物加载完毕");
		if (StateComp.State != SceneItemStateComponent.ESceneItemState.Born)
		{
			OnSceneItemStateChange();
		}
	}

	private void HandleServerChangedState()
	{
		switch (StateComp.State)
		{
		case SceneItemStateComponent.ESceneItemState.Normal:
			ChangeTransition(isUp: true);
			break;
		case SceneItemStateComponent.ESceneItemState.Active:
			ChangeAnimState(ESceneItemGravityState.AtBottom);
			break;
		case SceneItemStateComponent.ESceneItemState.Completed:
			CloseCountDownTip(force: false);
			DisableStateTick("[SceneItemGravityComponent] 重力机关处于完成态");
			break;
		case SceneItemStateComponent.ESceneItemState.Custom:
		{
			LevelTagComponent? tagComp = TagComp;
			if (tagComp != null && tagComp.HasTag(GameplayTagDefine.EGameplayTagId["关卡.Common.状态.静默"]))
			{
				CloseCountDownTip();
				DisableStateTick("[SceneItemGravityComponent] 重力机关处于静默态");
			}
			break;
		}
		case SceneItemStateComponent.ESceneItemState.Destroy:
			break;
		}
	}

	public void ChangeTransition(bool isUp)
	{
		switch (AnimState)
		{
		case ESceneItemGravityState.AtTop:
		case ESceneItemGravityState.Rising:
			if (!isUp)
			{
				ChangeAnimState(ESceneItemGravityState.Falling);
			}
			break;
		case ESceneItemGravityState.AtBottom:
		case ESceneItemGravityState.Falling:
			if (isUp)
			{
				ChangeAnimState(ESceneItemGravityState.Rising);
			}
			break;
		}
	}

	private void ChangeAnimState(ESceneItemGravityState targetAnimState)
	{
		if (!GetIsLoadComplete() || AnimState == targetAnimState)
		{
			return;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("PbDataId", CreatureDataComp?.GetPbDataId());
		buffer[1] = ("FromAnimState", AnimState);
		buffer[2] = ("ToAnimState", targetAnimState);
		instance.Info((ELogModule)76, (ELogAuthor)40, "[SceneItemGravityComponent] ChangeAnimState", (ReadOnlySpan<(string, object)>)buffer);
		TrySyncDownProgressFromAnimation();
		if (targetAnimState == ESceneItemGravityState.Rising && UpAnimConfigMsTime <= 0f)
		{
			CloseCountDownTip();
			ChangePerformTagByState(AnimState, ESceneItemGravityState.AtTop);
			AnimState = ESceneItemGravityState.AtTop;
			TickState();
			return;
		}
		if (targetAnimState == ESceneItemGravityState.Rising)
		{
			CloseCountDownTip();
		}
		ChangePerformTagByState(AnimState, targetAnimState);
		AnimState = targetAnimState;
		if (targetAnimState == ESceneItemGravityState.Falling)
		{
			TrySyncDownProgressFromAnimation();
			OpenCountDownTip();
		}
		TickState();
	}

	private void TickState(float delta = 0f)
	{
		if (!GetIsLoadComplete())
		{
			DisableStateTick("[SceneItemGravityComponent] 场景交互物未初始化");
			return;
		}
		if (!GetIsSelfEnable())
		{
			DisableStateTick("[SceneItemGravityComponent] 重力机关被停用(完成态或被锁定或静默)");
			return;
		}
		switch (AnimState)
		{
		case ESceneItemGravityState.AtTop:
			TickAtTop(delta);
			break;
		case ESceneItemGravityState.AtBottom:
			TickAtBottom(delta);
			break;
		case ESceneItemGravityState.Rising:
			TickRising(delta);
			break;
		case ESceneItemGravityState.Falling:
			TickFalling(delta);
			break;
		}
	}

	private void TickAtTop(float delta)
	{
		DownAnimPlayedMsTime = 0f;
		CloseCountDownTip();
		DisableStateTick("[SceneItemGravityComponent] 到达顶部");
	}

	private void TickAtBottom(float delta)
	{
		DownAnimPlayedMsTime = AnimConfigMsTime;
		CloseCountDownTip(force: false);
		DisableStateTick("[SceneItemGravityComponent] 到达底部");
	}

	private void TickRising(float delta)
	{
		if (!TrySyncDownProgressFromAnimation())
		{
			float num = ((AnimConfigMsTime > 0f && UpAnimConfigMsTime > 0f) ? (delta * (AnimConfigMsTime / UpAnimConfigMsTime)) : delta);
			DownAnimPlayedMsTime = MathUtils.Instance.Clamp(DownAnimPlayedMsTime - num, 0f, AnimConfigMsTime);
		}
		EnableStateTick("[SceneItemGravityComponent] 上升中");
		if (DownAnimPlayedMsTime <= 0f)
		{
			ChangeAnimState(ESceneItemGravityState.AtTop);
		}
	}

	private void TickFalling(float delta)
	{
		if (!TrySyncDownProgressFromAnimation())
		{
			DownAnimPlayedMsTime = MathUtils.Instance.Clamp(DownAnimPlayedMsTime + delta, 0f, AnimConfigMsTime);
		}
		UpdateCountDownTip();
		EnableStateTick("[SceneItemGravityComponent] 下降中");
	}

	private bool TrySyncDownProgressFromAnimation()
	{
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		if (AnimState == ESceneItemGravityState.AtTop)
		{
			DownAnimPlayedMsTime = 0f;
			return true;
		}
		if (AnimState == ESceneItemGravityState.AtBottom || AnimConfigMsTime <= 0f)
		{
			DownAnimPlayedMsTime = AnimConfigMsTime;
			return true;
		}
		if (ActorComp == null || TagComp == null)
		{
			return false;
		}
		int num = ((AnimState == ESceneItemGravityState.Falling) ? GameplayTagDefine.EGameplayTagId["关卡.Common.表现.踩踏机关.下降"] : GameplayTagDefine.EGameplayTagId["关卡.Common.表现.踩踏机关.上升"]);
		if (!TagComp.HasTag(num))
		{
			return false;
		}
		Nullable gameplayTagById = GameplayTagUtils.GetGameplayTagById(num);
		if (!gameplayTagById.HasValue)
		{
			return false;
		}
		float? activeTagSequencePlaybackProgress = ActorComp.GetActiveTagSequencePlaybackProgress(gameplayTagById.Value);
		if (!activeTagSequencePlaybackProgress.HasValue || !float.IsFinite(activeTagSequencePlaybackProgress.Value))
		{
			return false;
		}
		float num2 = ((AnimState == ESceneItemGravityState.Falling) ? activeTagSequencePlaybackProgress.Value : (1f - activeTagSequencePlaybackProgress.Value));
		DownAnimPlayedMsTime = MathUtils.Instance.Clamp(num2, 0f, 1f) * AnimConfigMsTime;
		return true;
	}

	private void ChangePerformTagByState(ESceneItemGravityState fromState, ESceneItemGravityState toState)
	{
		ChangeRiseAndFallPerformByState(toState);
		ChangeInOutTopAndBottomPerformTagByState(fromState, toState);
	}

	private void ChangeRiseAndFallPerformByState(ESceneItemGravityState toState)
	{
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		if (TagComp == null)
		{
			return;
		}
		int? num = null;
		int? num2 = null;
		if ((uint)toState > 1u)
		{
			switch (toState)
			{
			case ESceneItemGravityState.Falling:
				num2 = GameplayTagDefine.EGameplayTagId["关卡.Common.表现.踩踏机关.上升"];
				num = GameplayTagDefine.EGameplayTagId["关卡.Common.表现.踩踏机关.下降"];
				break;
			case ESceneItemGravityState.Rising:
				num2 = GameplayTagDefine.EGameplayTagId["关卡.Common.表现.踩踏机关.下降"];
				num = GameplayTagDefine.EGameplayTagId["关卡.Common.表现.踩踏机关.上升"];
				break;
			default:
				return;
			}
			bool flag = TagComp.HasTag(num2.Value);
			bool flag2 = !TagComp.HasTag(num.Value);
			if (flag || flag2)
			{
				if (flag)
				{
					TagComp.RemoveTag(num2);
				}
				if (flag2)
				{
					TagComp.AddTag(num);
					float durationSecond = ((toState == ESceneItemGravityState.Rising) ? GetUpTimeSec() : CompConfig.DownTime);
					ActorComp.SetActiveTagSequenceDurationTime(GameplayTagUtils.GetGameplayTagById(num.Value).Value, durationSecond);
					float num3 = ((AnimConfigMsTime > 0f) ? MathUtils.Instance.Clamp(DownAnimPlayedMsTime / AnimConfigMsTime, 0f, 1f) : 1f);
					float progress = ((toState == ESceneItemGravityState.Falling) ? num3 : (1f - num3));
					ActorComp.SetActiveTagSequencePlaybackProgress(GameplayTagUtils.GetGameplayTagById(num.Value).Value, progress);
				}
			}
			return;
		}
		num2 = ((toState != ESceneItemGravityState.AtTop) ? new int?(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.踩踏机关.下降"]) : new int?(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.踩踏机关.上升"]));
		if (TagComp.HasTag(num2.Value))
		{
			ActorComp.SetActiveTagSequencePlaybackProgress(GameplayTagUtils.GetGameplayTagById(num2.Value).Value, 1f);
			TagComp.RemoveTag(num2);
			return;
		}
		int[] array = new int[2]
		{
			GameplayTagDefine.EGameplayTagId["关卡.Common.表现.踩踏机关.上升"],
			GameplayTagDefine.EGameplayTagId["关卡.Common.表现.踩踏机关.下降"]
		};
		foreach (int num4 in array)
		{
			if (TagComp.HasTag(num4))
			{
				TagComp.RemoveTag(num4);
			}
		}
		TagComp.AddTag(num2);
		ActorComp.SetActiveTagSequencePlaybackProgress(GameplayTagUtils.GetGameplayTagById(num2.Value).Value, 1f);
		TagComp.RemoveTag(num2);
	}

	private void OnServerMessageEmit(AccessRangeType accessRangeType, AccessRangeResultType accessRangeResultType, Entity otherEntity, ErrorCode errorCode)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		if ((int)errorCode == 700205 || (int)errorCode == 700204 || (int)errorCode == 600064)
		{
			LevelGamePlayController.Instance.ShowFakeErrorCodeTips();
		}
	}

	private void ChangeInOutTopAndBottomPerformTagByState(ESceneItemGravityState fromState, ESceneItemGravityState toState)
	{
		if (TagComp == null)
		{
			return;
		}
		int? tagId = null;
		int? tagId2 = null;
		switch (fromState)
		{
		case ESceneItemGravityState.Falling:
			tagId2 = GameplayTagDefine.EGameplayTagId["关卡.Common.表现.踩踏机关.顶部下降"];
			if (toState == ESceneItemGravityState.AtBottom)
			{
				tagId = GameplayTagDefine.EGameplayTagId["关卡.Common.表现.踩踏机关.下降到底"];
			}
			break;
		case ESceneItemGravityState.Rising:
			tagId2 = GameplayTagDefine.EGameplayTagId["关卡.Common.表现.踩踏机关.底部上升"];
			if (toState == ESceneItemGravityState.AtTop)
			{
				tagId = GameplayTagDefine.EGameplayTagId["关卡.Common.表现.踩踏机关.上升到顶"];
			}
			break;
		case ESceneItemGravityState.AtTop:
			tagId2 = GameplayTagDefine.EGameplayTagId["关卡.Common.表现.踩踏机关.上升到顶"];
			if (toState == ESceneItemGravityState.Falling)
			{
				tagId = GameplayTagDefine.EGameplayTagId["关卡.Common.表现.踩踏机关.顶部下降"];
			}
			break;
		case ESceneItemGravityState.AtBottom:
			tagId2 = GameplayTagDefine.EGameplayTagId["关卡.Common.表现.踩踏机关.下降到底"];
			if (toState == ESceneItemGravityState.Rising)
			{
				tagId = GameplayTagDefine.EGameplayTagId["关卡.Common.表现.踩踏机关.底部上升"];
			}
			break;
		}
		if (tagId2.HasValue && TagComp.HasTag(tagId2.Value))
		{
			TagComp.RemoveTag(tagId2);
		}
		if (tagId.HasValue && !TagComp.HasTag(tagId.Value))
		{
			TagComp.AddTag(tagId);
		}
	}

	private bool GetIsLoadComplete()
	{
		return ActorComp?.GetIsSceneInteractionLoadCompleted() ?? false;
	}

	private bool GetIsSelfEnable()
	{
		if (StateComp != null && PropComp != null && TagComp != null && !StateComp.IsInState(SceneItemStateComponent.ESceneItemState.Completed) && !PropComp.IsLocked)
		{
			return !TagComp.HasTag(GameplayTagDefine.EGameplayTagId["关卡.Common.状态.静默"]);
		}
		return false;
	}

	private float GetUpTimeSec()
	{
		if (CompConfig.UpTime.HasValue)
		{
			if (!(CompConfig.UpTime.Value > 0f))
			{
				return 0f;
			}
			return CompConfig.UpTime.Value;
		}
		return CompConfig.DownTime;
	}

	private void OnEntityInOutRangeLocal(bool isEnter, EntityHandle handle)
	{
		WorldEntity entity = handle.Entity;
		if ((((entity != null) ? ((Entity)entity).GetComponent<CharacterActorComponent>() : null) != null || isEnter) && CompConfig.StopTeleControlMove != false)
		{
			SceneItemManipulatableComponent sceneItemManipulatableComponent = ((entity != null) ? ((Entity)entity).GetComponent<SceneItemManipulatableComponent>() : null);
			SceneItemActorComponent sceneItemActorComponent = ((entity != null) ? ((Entity)entity).GetComponent<SceneItemActorComponent>() : null);
			if (sceneItemManipulatableComponent != null && sceneItemActorComponent != null && sceneItemActorComponent.IsAutonomousProxy)
			{
				sceneItemManipulatableComponent.ForceStopDropping();
			}
		}
	}

	private bool IsStateTickEnabled()
	{
		return !TickDisableHandle.HasValue;
	}

	private void EnableStateTick(string reason)
	{
		if (!IsStateTickEnabled() && ((EntityComponent)this).Enable(TickDisableHandle, reason))
		{
			TickDisableHandle = null;
		}
	}

	private void DisableStateTick(string reason)
	{
		if (IsStateTickEnabled())
		{
			TickDisableHandle = ((EntityComponent)this).Disable(reason);
		}
	}

	private void CheckPlayerDistance()
	{
		TsBaseCharacter baseCharacter = Global.BaseCharacter;
		if (baseCharacter != null)
		{
			float distanceTo = ((AActor)baseCharacter).GetDistanceTo(ActorComp?.Owner);
			if (ShowingLandTip && distanceTo > HideLandTipRange)
			{
				ShowingLandTip = false;
				ManipulaterModel.Instance?.RemoveShowLandTipsCount(((EntityComponent)this).Entity);
			}
			else if (!ShowingLandTip && distanceTo < ShowLandTipRange)
			{
				ShowingLandTip = true;
				ManipulaterModel.Instance?.AddShowLandTipsCount(((EntityComponent)this).Entity);
			}
		}
	}

	private void OpenCountDownTip()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		TrampleComponent? compConfig = CompConfig;
		ITrampleTipType val = ((compConfig != null) ? compConfig.TrampleTipOption : null);
		if (val == null || TipHandle.IsValid)
		{
			return;
		}
		ETrampleTipType type = val.Type;
		if ((int)type != 0)
		{
			if ((int)type == 1)
			{
				IMechaTrackCountDownTip val2 = (IMechaTrackCountDownTip)(object)((val is IMechaTrackCountDownTip) ? val : null);
				OpenCountDownTipView(ECountDownTipStyle.MechaScorePrepare, val2.TidCountDownTip);
			}
		}
		else
		{
			ICountDownTextTip val3 = (ICountDownTextTip)(object)((val is ICountDownTextTip) ? val : null);
			OpenCountDownTipView(ECountDownTipStyle.UnopenedAreaWarning, val3.TidCountDownTip);
		}
	}

	private void OpenCountDownTipView(ECountDownTipStyle style, string? tidTip)
	{
		float remainSec = (AnimConfigMsTime - DownAnimPlayedMsTime) * 0.001f;
		CountDownTipService instance = CountDownTipService.Instance;
		CountDownTipOpenReq req = new CountDownTipOpenReq
		{
			Style = style,
			TidTip = tidTip,
			RemainSec = remainSec,
			OnClosed = ClearCountDownTipHandle
		};
		TipHandle = instance.Open(in req);
	}

	private void ClearCountDownTipHandle()
	{
		TipHandle = CountDownTipHandle.Invalid;
	}

	private void CloseCountDownTip(bool force = true)
	{
		if (TipHandle.IsValid)
		{
			if (force)
			{
				CountDownTipService.Instance.Close(TipHandle);
			}
			else
			{
				CountDownTipService.Instance.CloseAfterFinish(TipHandle);
			}
		}
	}

	private void ForceCloseCountDownTip()
	{
		if (TipHandle.IsValid)
		{
			CountDownTipService.Instance.Close(TipHandle);
			TipHandle = CountDownTipHandle.Invalid;
		}
	}

	private void UpdateCountDownTip()
	{
		if (TipHandle.IsValid)
		{
			float remainSec = (AnimConfigMsTime - DownAnimPlayedMsTime) * 0.001f;
			CountDownTipService.Instance.Update(TipHandle, remainSec);
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		SceneItemGravityComponent sceneItemGravityComponent = (SceneItemGravityComponent)(object)componentTemplate;
		if (sceneItemGravityComponent.CreatureDataComp == null)
		{
			CreatureDataComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CreatureDataComp), "CreatureDataComp"))
		{
			return false;
		}
		if (sceneItemGravityComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (sceneItemGravityComponent.TagComp == null)
		{
			TagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComp), "TagComp"))
		{
			return false;
		}
		if (sceneItemGravityComponent.StateComp == null)
		{
			StateComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)StateComp), "StateComp"))
		{
			return false;
		}
		if (sceneItemGravityComponent.PropComp == null)
		{
			PropComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PropComp), "PropComp"))
		{
			return false;
		}
		if (sceneItemGravityComponent.CompConfig == null)
		{
			CompConfig = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CompConfig), "CompConfig"))
		{
			return false;
		}
		AnimState = sceneItemGravityComponent.AnimState;
		AnimConfigMsTime = sceneItemGravityComponent.AnimConfigMsTime;
		UpAnimConfigMsTime = sceneItemGravityComponent.UpAnimConfigMsTime;
		DownAnimPlayedMsTime = sceneItemGravityComponent.DownAnimPlayedMsTime;
		TickDisableHandle = sceneItemGravityComponent.TickDisableHandle;
		CustomTimeDilation = sceneItemGravityComponent.CustomTimeDilation;
		TipHandle = sceneItemGravityComponent.TipHandle;
		ShowLandTipRange = sceneItemGravityComponent.ShowLandTipRange;
		HideLandTipRange = sceneItemGravityComponent.HideLandTipRange;
		ShowingLandTip = sceneItemGravityComponent.ShowingLandTip;
		if (sceneItemGravityComponent.CheckDistanceTimerHandle == null)
		{
			CheckDistanceTimerHandle = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CheckDistanceTimerHandle), "CheckDistanceTimerHandle"))
		{
			return false;
		}
		return true;
	}
}
