using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Game.NewWorld.Character.Role.Mecha.Session;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class CharacterCustomActionComponent : EntityComponent
{
	protected const int MODEL_BUFFER_TIME = 200;

	protected const float MAX_ROTATION_TIME = 1000f;

	protected const float ROTATION_ANGLE_TOLERANCE = 10f;

	private static readonly IReadOnlyList<int> PlayerInputLimitTagList = new _003C_003Ez__ReadOnlyArray<int>(new int[12]
	{
		GameplayTagDefine.EGameplayTagId["角色.Common.BUFF通用标识.不能切人"],
		GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止技能"],
		GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止移动"],
		GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止跳跃"],
		GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止攀爬"],
		GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止攻击"],
		GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止闪避"],
		GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止幻象1"],
		GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止幻象2"],
		GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止大招"],
		GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止锁定目标"],
		GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止瞄准开镜"]
	});

	private readonly string Reason = "[CharacterCustomActionComponent] Input Limited Action";

	private int PlayerControlForbidCount;

	private CharacterActorComponent? ActorComp;

	private CharacterMoveComponent? MoveComp;

	private CharacterAnimationComponent? AnimComp;

	private CharacterSkillComponent? SkillComp;

	private CharacterUnifiedStateComponent? StateComp;

	private CharacterInputComponent? InputComp;

	private BaseTagComponent? TagComp;

	private readonly Queue<CustomActionBase> ActionQueue = new Queue<CustomActionBase>(4);

	private MechEscortFlySession? MechEscortFlySession;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnStart()
	{
		ActorComp = ((EntityComponent)this).Entity.CheckGetComponent<CharacterActorComponent>();
		AnimComp = ((EntityComponent)this).Entity.GetComponent<CharacterAnimationComponent>();
		MoveComp = ((EntityComponent)this).Entity.GetComponent<CharacterMoveComponent>();
		SkillComp = ((EntityComponent)this).Entity.GetComponent<CharacterSkillComponent>();
		StateComp = ((EntityComponent)this).Entity.GetComponent<CharacterUnifiedStateComponent>();
		InputComp = ((EntityComponent)this).Entity.GetComponent<CharacterInputComponent>();
		TagComp = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		return true;
	}

	protected override void OnTick(float delta)
	{
		while (ActionQueue.Size > 0)
		{
			CustomActionBase front = ActionQueue.Front;
			if (front == null)
			{
				ActionQueue.Pop();
				continue;
			}
			if (!front.CheckStart())
			{
				front.RunAction();
			}
			if (front.CheckFinish(delta))
			{
				ActionQueue.Pop();
				continue;
			}
			break;
		}
	}

	public void AbortAllAction(bool success)
	{
		while (ActionQueue.Size > 0)
		{
			CustomActionBase front = ActionQueue.Front;
			if (front == null)
			{
				ActionQueue.Pop();
				continue;
			}
			if (!front.CheckStart())
			{
				front.RunAction();
			}
			front.Abort(success);
			ActionQueue.Pop();
		}
	}

	protected override bool OnEnd()
	{
		StopMechEscortFly();
		MechEscortFlySession = null;
		if (PlayerControlForbidCount > 0)
		{
			PlayerControlForbidCount = 0;
			RegainPlayerActivity();
		}
		return true;
	}

	private bool ApplyPlayerControl(bool forbid)
	{
		if (forbid)
		{
			PlayerControlForbidCount++;
			if (PlayerControlForbidCount > 1)
			{
				return true;
			}
			if (StopPlayerActivity())
			{
				return true;
			}
			PlayerControlForbidCount = 0;
			return false;
		}
		if (PlayerControlForbidCount <= 0)
		{
			PlayerControlForbidCount = 0;
			Log instance = Log.Instance;
			CharacterActorComponent? actorComp = ActorComp;
			(string, object) reference = ("EntityId", (actorComp != null) ? new int?(((ObjectBase)((EntityComponent)actorComp).Entity).Id) : ((int?)null));
			instance.Warn((ELogModule)29, (ELogAuthor)43, "[CustomAction][SetPlayerControl] 禁控计数重复释放", new ReadOnlySpan<(string, object)>(in reference));
			return false;
		}
		PlayerControlForbidCount--;
		if (PlayerControlForbidCount > 0)
		{
			return true;
		}
		return RegainPlayerActivity();
	}

	private bool RegainPlayerActivity()
	{
		InputComp?.ClearMoveVectorCache();
		InputComp?.SetActive(value: true);
		UpdatePlayerInputLimitTags(-1);
		InputDistributeController.Instance.RefreshInputTag();
		return true;
	}

	private bool StopPlayerActivity()
	{
		EventSystem.Instance.Emit(EEventName.ForceReleaseInput, Reason);
		if (StateComp == null || ActorComp == null)
		{
			return false;
		}
		if (StateComp.DirectionState == ECharDirectionState.AimDirection)
		{
			StateComp.ExitAimStatus();
		}
		else
		{
			StateComp.SetDirectionState(StateComp.DirectionState);
		}
		if (SkillComp?.CurrentSkill != null)
		{
			SkillComp.EndOwnerAndFollowSkills();
		}
		ActorComp.ClearInput();
		InputComp?.ClearMoveVectorCache();
		InputComp?.SetActive(value: false);
		UpdatePlayerInputLimitTags(1);
		InputDistributeController.Instance.RefreshInputTag();
		return true;
	}

	private void UpdatePlayerInputLimitTags(int deltaCount)
	{
		foreach (int playerInputLimitTag in PlayerInputLimitTagList)
		{
			TagComp?.TagContainer.UpdateExactTag(ETagChannel.Common, playerInputLimitTag, deltaCount);
		}
	}

	public bool TryStartMechEscortFly(IMechEscortFly option, Action? stopCallback)
	{
		if (MechEscortFlySession == null)
		{
			MechEscortFlySession = new MechEscortFlySession((EntityComponent)(object)this);
		}
		return MechEscortFlySession.TryStart(option, stopCallback);
	}

	public void StopMechEscortFly()
	{
		MechEscortFlySession?.Stop();
	}

	public void AddCustomMoveToLocation(Vector loc, Action callback, Action? onStart = null)
	{
		if (MoveComp != null && AnimComp != null)
		{
			Vector targetLocation = Vector.Create((IVector)(object)loc);
			CustomMoveToLocation customMoveToLocation = new CustomMoveToLocation(MoveComp, AnimComp, targetLocation, callback, onStart);
			ActionQueue.Push((CustomActionBase)customMoveToLocation);
		}
	}

	public void AddCustomSetCollision(BaseActorComponent target, bool ignore, Action? callback = null)
	{
		if (ActorComp != null)
		{
			CustomSetCollision customSetCollision = new CustomSetCollision(ActorComp, target, ignore, callback);
			ActionQueue.Push((CustomActionBase)customSetCollision);
		}
	}

	public CustomSetActorRotation? AddCustomSetTurnToTarget(BaseActorComponent target, double angle = 0.0, ECustomSetRotationType type = ECustomSetRotationType.FaceToTarget, Action? callback = null, int? time = null)
	{
		if (ActorComp == null || AnimComp == null)
		{
			return null;
		}
		CustomSetActorRotation customSetActorRotation = new CustomSetActorRotation(ActorComp, target, AnimComp, angle, type, callback, time ?? 200);
		ActionQueue.Push((CustomActionBase)customSetActorRotation);
		return customSetActorRotation;
	}

	public void AddCustomPlayMontage(string path, int? montageId = null, Action? onPlayMontage = null, Action? onStopMontage = null, Action? callback = null)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (AnimComp == null)
		{
			return;
		}
		Nullable val = (montageId.HasValue ? ConfigAbpMontageDataById.GetConfig(montageId.Value, true) : ((Nullable)null));
		object obj;
		if (val.HasValue)
		{
			AbpMontageData value = val.Value;
			if (value.InitState.Length > 0)
			{
				obj = new IAnimStateParam();
				object animStateParam = obj;
				value = val.Value;
				((IAnimStateParam)animStateParam).InitStateName = value.InitState;
				goto IL_006a;
			}
		}
		obj = null;
		goto IL_006a;
		IL_006a:
		IAnimStateParam state = (IAnimStateParam)obj;
		CustomPlayMontage customPlayMontage = new CustomPlayMontage(((EntityComponent)this).Entity.GetComponent<BasePerformComponent>(), AnimComp, path, state, onPlayMontage, onStopMontage, callback);
		ActionQueue.Push((CustomActionBase)customPlayMontage);
	}

	public void AddCustomSetPlayerControl(bool forbid, Action? callback = null)
	{
		CustomSetPlayerControl customSetPlayerControl = new CustomSetPlayerControl(forbid, ApplyPlayerControl, callback);
		ActionQueue.Push((CustomActionBase)customSetPlayerControl);
	}

	public void SetPlayerControlImmediately(bool forbid, Action? callback = null)
	{
		new CustomSetPlayerControl(forbid, ApplyPlayerControl, callback).RunAction();
	}

	public void AddCustomWaitMontageEnd(bool waitEnd, bool waitLoop, Action? callback = null)
	{
		BasePerformComponent component = ((EntityComponent)this).Entity.GetComponent<BasePerformComponent>();
		if (AnimComp != null && component != null)
		{
			CustomWaitMontageEnd customWaitMontageEnd = new CustomWaitMontageEnd(component, AnimComp, waitEnd, waitLoop, callback);
			ActionQueue.Push((CustomActionBase)customWaitMontageEnd);
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterCustomActionComponent characterCustomActionComponent = (CharacterCustomActionComponent)(object)componentTemplate;
		PlayerControlForbidCount = characterCustomActionComponent.PlayerControlForbidCount;
		if (characterCustomActionComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (characterCustomActionComponent.MoveComp == null)
		{
			MoveComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveComp), "MoveComp"))
		{
			return false;
		}
		if (characterCustomActionComponent.AnimComp == null)
		{
			AnimComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AnimComp), "AnimComp"))
		{
			return false;
		}
		if (characterCustomActionComponent.SkillComp == null)
		{
			SkillComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SkillComp), "SkillComp"))
		{
			return false;
		}
		if (characterCustomActionComponent.StateComp == null)
		{
			StateComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)StateComp), "StateComp"))
		{
			return false;
		}
		if (characterCustomActionComponent.InputComp == null)
		{
			InputComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)InputComp), "InputComp"))
		{
			return false;
		}
		if (characterCustomActionComponent.TagComp == null)
		{
			TagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComp), "TagComp"))
		{
			return false;
		}
		if (characterCustomActionComponent.ActionQueue != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActionQueue), "ActionQueue"))
		{
			return false;
		}
		if (characterCustomActionComponent.MechEscortFlySession == null)
		{
			MechEscortFlySession = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MechEscortFlySession), "MechEscortFlySession"))
		{
			return false;
		}
		return true;
	}
}
