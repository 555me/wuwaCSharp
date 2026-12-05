using System;
using Aki.Protocol;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.NewWorld.SceneItem.Manipulate;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem;

public class SceneItemResetSelfPositionComponent : EntityComponent
{
	private const float TICK_CHECK_INTERVAL = 500f;

	private const float FIX_DELAY = 0.35f;

	private ResetSelfPosComponent? Config;

	private SceneItemActorComponent? ActorComp;

	private SceneItemMovementSyncComponent? MoveSyncComp;

	private double ResetRadiusSquared = -1.0;

	private float CheckInterval;

	private bool SelfPosInRangeCache = true;

	private Vector? ActorLocationCache;

	private bool IsStopCheckOnCast;

	private TimerHandle? TimerHandle;

	private TimerHandle? TickHandle;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		object? param = args.GetP1<CreateEntityData>().GetParam<SceneItemResetSelfPositionComponent>();
		ResetSelfPosComponent config = (ResetSelfPosComponent)((param is ResetSelfPosComponent) ? param : null);
		Config = config;
		_ = Config.ResetRadius;
		ResetRadiusSquared = Config.ResetRadius * Config.ResetRadius;
		CheckInterval = 500f;
		return true;
	}

	protected override bool OnStart()
	{
		ActorComp = ((EntityComponent)this).Entity.CheckGetComponent<SceneItemActorComponent>();
		MoveSyncComp = ((EntityComponent)this).Entity.CheckGetComponent<SceneItemMovementSyncComponent>();
		if (((EntityComponent)this).Entity.CheckGetComponent<SceneItemManipulatableComponent>() == null)
		{
			Log.Instance.Error((ELogModule)74, (ELogAuthor)40, "[SceneItemResetSelfPositionComponent] OnStart失败，实体不是可被控物", new ReadOnlySpan<(string, object)>(("PbDataID", (object)ActorComp.CreatureData.GetPbDataId())));
			return false;
		}
		DisableTickChecking("[SceneItemResetSelfPositionComponent] 初始关闭检查距离Tick");
		EventSystem.Instance.AddWithTarget<SceneItemManipulatableComponent.EManipulatableState, SceneItemManipulatableComponent.EManipulatableState, Entity, SceneItemManipulableBaseState, SceneItemManipulableBaseState>(((EntityComponent)this).Entity, EEventName.OnManipulatableItemStateModified, OnManipulatableItemStateModified);
		return true;
	}

	protected override void OnActivate()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		if (ResetRadiusSquared != -1.0)
		{
			TickHandle = TimerSystem.Instance.Forever((TTimerAction)((float _) =>
			{
				CheckAndResetSelfPos();
			}), CheckInterval, 1f, (Stat)null, (string)null, true);
		}
	}

	protected override bool OnEnd()
	{
		if (EventSystem.Instance.HasWithTarget<SceneItemManipulatableComponent.EManipulatableState, SceneItemManipulatableComponent.EManipulatableState, Entity, SceneItemManipulableBaseState, SceneItemManipulableBaseState>(((EntityComponent)this).Entity, EEventName.OnManipulatableItemStateModified, OnManipulatableItemStateModified))
		{
			EventSystem.Instance.RemoveWithTarget<SceneItemManipulatableComponent.EManipulatableState, SceneItemManipulatableComponent.EManipulatableState, Entity, SceneItemManipulableBaseState, SceneItemManipulableBaseState>(((EntityComponent)this).Entity, EEventName.OnManipulatableItemStateModified, OnManipulatableItemStateModified);
		}
		if (TickHandle != null)
		{
			TimerSystem.Instance.Remove(TickHandle);
			TickHandle = null;
		}
		return true;
	}

	private void OnManipulatableItemStateModified(SceneItemManipulatableComponent.EManipulatableState oldStateEnum, SceneItemManipulatableComponent.EManipulatableState newStateEnum, Entity entity, SceneItemManipulableBaseState? oldState, SceneItemManipulableBaseState? newState)
	{
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Expected Obj, but got Unknown
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Expected Obj, but got Unknown
		SceneItemMovementSyncComponent? moveSyncComp = MoveSyncComp;
		if (moveSyncComp == null || !moveSyncComp.HasMoveAuthority())
		{
			return;
		}
		if ((IsCastState(oldStateEnum) || oldStateEnum == SceneItemManipulatableComponent.EManipulatableState.BeDropping) && !IsStopCheckOnCast)
		{
			DisableTickChecking("[SceneItemResetSelfPositionComponent] 结束被当前主控移动，停止检查距离Tick");
			if (ResetRadiusSquared != -1.0)
			{
				CheckAndResetSelfPos();
			}
		}
		if (newStateEnum == SceneItemManipulatableComponent.EManipulatableState.BeDrawing)
		{
			EnableTickChecking();
		}
		ResetSelfPosComponent? config = Config;
		if (config != null && config.IsDisableResetPosAfterThrow == true && IsCastState(newStateEnum))
		{
			DisableTickChecking("[SceneItemResetSelfPositionComponent] 被控物配置丢出时停止检测");
			IsStopCheckOnCast = true;
		}
		ResetSelfPosComponent? config2 = Config;
		if (config2 != null && config2.IsResetPosAfterThrow == true && newStateEnum == SceneItemManipulatableComponent.EManipulatableState.BeDropping)
		{
			if (TimerHandle != null)
			{
				TimerSystem.Instance.Remove(TimerHandle);
				TimerHandle = null;
			}
			TimerHandle = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				TimerHandle = null;
				ResetSelfPos("ResetPositionTip2");
			}), 0.35f * (float)TimeUtil.Instance.InverseMillisecond, (Stat)null, (string)null, true, 1f);
		}
		ResetSelfPosComponent? config3 = Config;
		float? num = ((config3 != null) ? config3.ResetPosDelayTime : ((float?)null));
		if (num.HasValue && num.GetValueOrDefault() != 0f && (oldState == null || !oldState.IsNoLockCasting()) && newState != null && newState.IsNoLockCasting())
		{
			if (TimerHandle != null)
			{
				TimerSystem.Instance.Remove(TimerHandle);
				TimerHandle = null;
			}
			TimerHandle = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				TimerHandle = null;
				ResetSelfPos(null);
			}), Config.ResetPosDelayTime.Value * (float)TimeUtil.Instance.InverseMillisecond, (Stat)null, (string)null, true, 1f);
		}
		if (newStateEnum == SceneItemManipulatableComponent.EManipulatableState.BeAdsorbed && TimerHandle != null)
		{
			TimerSystem.Instance.Remove(TimerHandle);
			TimerHandle = null;
		}
	}

	private void EnableTickChecking()
	{
		if (!GetTickCheckingEnabled())
		{
			TimerHandle? tickHandle = TickHandle;
			if (tickHandle != null)
			{
				tickHandle.Resume();
			}
		}
	}

	private void DisableTickChecking(string reason)
	{
		if (GetTickCheckingEnabled())
		{
			TimerHandle? tickHandle = TickHandle;
			if (tickHandle != null)
			{
				tickHandle.Pause();
			}
		}
	}

	private bool GetTickCheckingEnabled()
	{
		TimerHandle? tickHandle = TickHandle;
		return tickHandle == null || !tickHandle.IsPause();
	}

	private void CheckAndResetSelfPos()
	{
		bool selfPosInRangeCache = SelfPosInRangeCache;
		if (!CheckSelfPosInRange() & selfPosInRangeCache)
		{
			ResetSelfPos(null);
		}
	}

	private bool CheckSelfPosInRange()
	{
		Vector actorLocationProxy = ActorComp.ActorLocationProxy;
		if (actorLocationProxy == ActorLocationCache)
		{
			return SelfPosInRangeCache;
		}
		ActorLocationCache = Vector.Create((IVector)(object)actorLocationProxy);
		Vector initLocation = ActorComp.CreatureData.GetInitLocation();
		if (initLocation == null)
		{
			return SelfPosInRangeCache;
		}
		Vector val = Vector.Create((IVector)(object)initLocation);
		SelfPosInRangeCache = Vector.DistSquared(val, actorLocationProxy) <= ResetRadiusSquared;
		return SelfPosInRangeCache;
	}

	private void ResetSelfPos(string? promptId)
	{
		LevelGamePlayController.Instance.OnManipulatableItemExitAreaInternal(((EntityComponent)this).Entity, promptId, 0L);
	}

	private bool IsCastState(SceneItemManipulatableComponent.EManipulatableState state)
	{
		if (state != SceneItemManipulatableComponent.EManipulatableState.BeCastingToTarget && state != SceneItemManipulatableComponent.EManipulatableState.BeCastingToOutlet && state != SceneItemManipulatableComponent.EManipulatableState.BeCastingFree)
		{
			return state == SceneItemManipulatableComponent.EManipulatableState.BeCastingProjectile;
		}
		return true;
	}

	public void StopTimerOnResetPos()
	{
		if (TimerHandle != null)
		{
			TimerSystem.Instance.Remove(TimerHandle);
			TimerHandle = null;
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		SceneItemResetSelfPositionComponent sceneItemResetSelfPositionComponent = (SceneItemResetSelfPositionComponent)(object)componentTemplate;
		if (sceneItemResetSelfPositionComponent.Config == null)
		{
			Config = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Config), "Config"))
		{
			return false;
		}
		if (sceneItemResetSelfPositionComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (sceneItemResetSelfPositionComponent.MoveSyncComp == null)
		{
			MoveSyncComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveSyncComp), "MoveSyncComp"))
		{
			return false;
		}
		ResetRadiusSquared = sceneItemResetSelfPositionComponent.ResetRadiusSquared;
		CheckInterval = sceneItemResetSelfPositionComponent.CheckInterval;
		SelfPosInRangeCache = sceneItemResetSelfPositionComponent.SelfPosInRangeCache;
		if (sceneItemResetSelfPositionComponent.ActorLocationCache == null)
		{
			ActorLocationCache = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorLocationCache), "ActorLocationCache"))
		{
			return false;
		}
		IsStopCheckOnCast = sceneItemResetSelfPositionComponent.IsStopCheckOnCast;
		if (sceneItemResetSelfPositionComponent.TimerHandle == null)
		{
			TimerHandle = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TimerHandle), "TimerHandle"))
		{
			return false;
		}
		if (sceneItemResetSelfPositionComponent.TickHandle == null)
		{
			TickHandle = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TickHandle), "TickHandle"))
		{
			return false;
		}
		return true;
	}
}
