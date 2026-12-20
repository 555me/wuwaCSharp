using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using Google.Protobuf;

public class CharacterLockOnComponent : BaseLockOnComponent
{
	private const string LOCK_DIR_COMPENSATE_REASON = "角色强锁补偿buff";

	private readonly Stat StatTickMoveDir = Stat.Create("CharacterLockOnComponent.StatTickMoveDir", "", "");

	private readonly Stat StatTickCurrentInfo = Stat.Create("CharacterLockOnComponent.StatTickCurrentInfo", "", "");

	private readonly Stat StatCheck = Stat.Create("CharacterLockOnComponent.StatCheck", "", "");

	private CharacterActorComponent? ActorComp;

	private CharacterUnifiedStateComponent? UnifiedStateComponent;

	private CharacterInputComponent? InputComponent;

	private CharacterBuffComponent? BuffComponent;

	private readonly List<ITagTask> TagListeners = new List<ITagTask>();

	private readonly Vector MoveDirCache = Vector.Create();

	private bool IsForceLock;

	private int ForceLockId;

	private TCbDispose? ForceLockEntityAddDispose;

	private bool IsHardLockInternal;

	private LockOnInfo? PredictedInfo;

	public override Type[] Dependencies => new Type[1] { typeof(CharacterUnifiedStateComponent) };

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedDisableInternal => true;

	public override bool NeedTickInternal => true;

	protected override void OnTargetDeadOrRemoved()
	{
		if (IsLookAt)
		{
			ForceLookAt(null, enable: false);
			return;
		}
		if (IsHardLock)
		{
			DetectHardLockTargets(clearCache: true);
			return;
		}
		SetCurrentInfo(null);
		SetShowTarget(null);
	}

	private void OnStateInherit(Entity lastEntity, bool _)
	{
		CharacterLockOnComponent component = lastEntity.GetComponent<CharacterLockOnComponent>();
		IsLookAt = component.IsLookAt;
		IgnoreInfos = new List<LockOnInfo>(component.IgnoreInfos);
		SetCurrentInfo(component.GetCurrentInfo);
		RestoreIgnoreTarget = component.RestoreIgnoreTarget;
		SetShowTarget(component.ShowTarget, component.ShowTargetSocket);
	}

	protected override bool OnStart()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		base.OnStart();
		ActorComp = ((EntityComponent)this).Entity.GetComponent<CharacterActorComponent>();
		CreatureComp = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		Nullable roleConfig = CreatureComp.GetRoleConfig();
		int softLockConfigId;
		RoleInfo valueOrDefault;
		if (!roleConfig.HasValue)
		{
			softLockConfigId = 0;
		}
		else
		{
			valueOrDefault = roleConfig.GetValueOrDefault();
			softLockConfigId = valueOrDefault.LockOnDefaultId;
		}
		roleConfig = CreatureComp.GetRoleConfig();
		int hardLockConfigId;
		if (!roleConfig.HasValue)
		{
			hardLockConfigId = 0;
		}
		else
		{
			valueOrDefault = roleConfig.GetValueOrDefault();
			hardLockConfigId = valueOrDefault.LockOnLookOnId;
		}
		SetLockOnConfig(softLockConfigId, hardLockConfigId);
		UnifiedStateComponent = ((EntityComponent)this).Entity.GetComponent<CharacterUnifiedStateComponent>();
		InputComponent = ((EntityComponent)this).Entity.GetComponent<CharacterInputComponent>();
		BuffComponent = ((EntityComponent)this).Entity.GetComponent<CharacterBuffComponent>();
		EventSystem.Instance.Add(EEventName.OnBattleStateChanged, (Delegate)new Action<bool>(OnBattleStateChanged));
		EventSystem.Instance.AddWithTarget<Entity, bool>(((EntityComponent)this).Entity, EEventName.RoleOnStateInherit, OnStateInherit);
		TagListeners.Add(TagComponent.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.不可锁定.强锁定.结束恢复"], OnRestoreTargetTagAddOrRemove));
		TagListeners.Add(TagComponent.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["角色.Common.特殊锁定.切换强锁配置.远距离强锁"], OnForceLockTagAddOrRemove));
		return true;
	}

	protected override bool OnEnd()
	{
		base.OnEnd();
		EventSystem.Instance.Remove(EEventName.OnBattleStateChanged, (Delegate)new Action<bool>(OnBattleStateChanged));
		EventSystem.Instance.RemoveWithTarget<Entity, bool>(((EntityComponent)this).Entity, EEventName.RoleOnStateInherit, OnStateInherit);
		foreach (ITagTask tagListener in TagListeners)
		{
			tagListener.EndTask();
		}
		TagListeners.Clear();
		if (ForceLockEntityAddDispose != null)
		{
			ForceLockEntityAddDispose();
			ForceLockEntityAddDispose = null;
		}
		return true;
	}

	protected override void OnDisable(string reason)
	{
		TagComponent?.RemoveTag(GameplayTagDefine.EGameplayTagId["角色.Common.拥有锁定目标"]);
	}

	protected override void OnTick(float delta)
	{
		TickMoveDir();
		TickCurrentInfo();
		Check(delta);
		UpdateTargetsIsLock(delta);
		SendRequestMessageIfHardLockStateChanged();
		RefreshHardLockDebug();
		base.OnTick(delta);
	}

	private void RefreshHardLockDebug()
	{
		if (!LockOnDebug.IsShowDebugLine || !IsHardLock)
		{
			return;
		}
		LockOnInfo getCurrentInfo = GetCurrentInfo;
		if (getCurrentInfo == null || getCurrentInfo.EntityHandle?.Valid != true)
		{
			LockOnDebug.Clear();
			return;
		}
		Vector val = Vector.Create();
		Vector val2 = Vector.Create();
		GetSkillBoneLocation(getCurrentInfo.EntityHandle, getCurrentInfo.SocketName, TmpVector1);
		TmpVector1.Subtraction(ActorLocationProxy, TmpVector2);
		float distance = (float)TmpVector2.Size();
		float angle = 0f;
		if (!TmpVector2.IsNearlyZero(1E-08))
		{
			CameraController.Instance.MainModel.CameraRotator.Quaternion((Quat)null).RotateVector(Vector.ForwardVectorProxy, val);
			angle = (float)(Math.Acos(Math.Clamp(val.CosineAngle2D(TmpVector2, 9.999999747378752E-05), -1.0, 1.0)) * 57.295780181884766);
			TmpVector2.Normalize(1E-08);
			val2.DeepCopy(TmpVector2);
		}
		LockOnDebug.Clear();
		LockOnDebug.Push(getCurrentInfo);
		LockOnDebug.SetDebugString(getCurrentInfo, angle, distance, InputDirect, val2);
		LockOnDebug.SetDebugArrow(getCurrentInfo, EColorType.Black);
	}

	protected override void SetAndShowTarget(LockOnInfo? bestInfo, bool showTarget)
	{
		SetCurrentInfo(bestInfo);
		if (bestInfo != null && bestInfo.EntityHandle?.Valid == true)
		{
			LockOnDebug.SetDebugArrow(bestInfo, EColorType.Green);
		}
		if (showTarget)
		{
			SetShowTargetBySkill(GetCurrentTarget(), GetCurrentTargetSocketName());
		}
	}

	public override bool SetShowTarget(EntityHandle? target, string socketName = "", bool isHardLock = false)
	{
		object obj;
		if (target == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = target.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterActorComponent>() : null);
		}
		CharacterActorComponent characterActorComponent = (CharacterActorComponent)obj;
		string text = socketName;
		if (target != null && target.Valid)
		{
			if (characterActorComponent?.CameraLockOnConfig?.IsEnabled == true && !IsLookAt)
			{
				text = characterActorComponent.CameraLockOnConfig.CameraLockOnBoneName;
			}
			if (!HasShowTarget)
			{
				TagComponent?.AddTag(GameplayTagDefine.EGameplayTagId["角色.Common.拥有锁定目标"]);
			}
			SceneTeamController.Instance.EmitEvent(((EntityComponent)this).Entity, EEventName.CharSetShowTarget, target.Id, text, isHardLock);
		}
		else if (HasShowTarget)
		{
			TagComponent?.RemoveTag(GameplayTagDefine.EGameplayTagId["角色.Common.拥有锁定目标"]);
			SceneTeamController.Instance.EmitEvent(((EntityComponent)this).Entity, EEventName.CharEndShowTarget, ShowTarget?.Id ?? (-1), ShowTargetSocket, IsHardLock);
		}
		ShowTargetSetTime = Time.Instance.WorldTime;
		if (ShowTarget == target && ShowTargetSocket == text)
		{
			return true;
		}
		if (target == null)
		{
			ShowTargetInternal = null;
			ShowTargetSocketInternal = "";
			GlobalData.BpEventManager.小队技能目标改变时.Broadcast(null);
			return false;
		}
		ShowTargetInternal = target;
		ShowTargetSocketInternal = text;
		if (characterActorComponent != null)
		{
			GlobalData.BpEventManager.小队技能目标改变时.Broadcast(characterActorComponent.Actor);
		}
		return true;
	}

	private bool SetShowTargetBySkill(EntityHandle? target, string socketName = "")
	{
		if (IsHardLock)
		{
			return false;
		}
		if (TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.探索技能.新版控物"]))
		{
			return false;
		}
		if (target == null || !target.Valid || !((Entity)target.Entity).Active)
		{
			return SetShowTarget(null);
		}
		CharacterActorComponent component = ((Entity)target.Entity).GetComponent<CharacterActorComponent>();
		if (component == null)
		{
			return SetShowTarget(target, socketName);
		}
		if (string.IsNullOrEmpty(socketName))
		{
			if (component.LockOnParts.Count > 0)
			{
				return false;
			}
			return SetShowTarget(target, socketName);
		}
		LockOnPart valueOrDefault = component.LockOnParts.GetValueOrDefault(socketName);
		if (valueOrDefault == null)
		{
			return false;
		}
		if (!valueOrDefault.SoftLockValid)
		{
			return false;
		}
		return SetShowTarget(target, socketName);
	}

	public override void ClearLockOnTarget()
	{
		base.ClearLockOnTarget();
		ExitLockDirection();
		ForceLookAt(null, enable: false);
	}

	public void ForceLookAt(LockOnInfo? target, bool enable)
	{
		if (enable)
		{
			if (!LockOnUtils.IsValidLockOnTarget(target?.EntityHandle))
			{
				CombatLog.Instance.Error(CombatLog.EDebugModule.LockOn, ((EntityComponent)this).Entity, "无效的看向目标！", default(ReadOnlySpan<(string, object)>));
				return;
			}
			if (IsLookAt)
			{
				LockOnInfo? lockOnInfo = target;
				if (lockOnInfo == null || !lockOnInfo.Different(GetCurrentInfo))
				{
					CombatLog.Instance.Error(CombatLog.EDebugModule.LockOn, ((EntityComponent)this).Entity, "重复进入看向状态！", default(ReadOnlySpan<(string, object)>));
					return;
				}
			}
			if (IgnoreInfos.Exists((LockOnInfo element) => !element.Different(target)))
			{
				CombatLog.Instance.Error(CombatLog.EDebugModule.LockOn, ((EntityComponent)this).Entity, "忽略锁定期间不能进入看向状态！", default(ReadOnlySpan<(string, object)>));
				return;
			}
		}
		bool isLookAt = IsLookAt;
		if (enable)
		{
			IsLookAt = true;
			if (IsHardLock)
			{
				LockOnInfo? lockOnInfo2 = target;
				if (lockOnInfo2 == null || !lockOnInfo2.Different(GetCurrentInfo))
				{
					return;
				}
			}
			else
			{
				if (UnifiedStateComponent.DirectionState == ECharDirectionState.AimDirection)
				{
					SetCurrentInfo(target);
					return;
				}
				UnifiedStateComponent.SetDirectionState(ECharDirectionState.LookAtDirection);
			}
			SetCurrentInfo(target);
			SetShowTarget(target?.EntityHandle, target?.SocketName);
		}
		else if (IsLookAt)
		{
			LockOnInfo? lockOnInfo3 = target;
			if (lockOnInfo3 == null || !lockOnInfo3.Different(GetCurrentInfo))
			{
				IsLookAt = false;
				if (!IsHardLock && UnifiedStateComponent.DirectionState == ECharDirectionState.LookAtDirection)
				{
					UnifiedStateComponent.SetDirectionState(ECharDirectionState.FaceDirection);
				}
			}
		}
		_ = IsLookAt;
	}

	public bool TryRestoreLookAt()
	{
		if (!IsLookAt || IsHardLock)
		{
			return false;
		}
		LockOnInfo getCurrentInfo = GetCurrentInfo;
		if (!LockOnUtils.IsValidLockOnTarget(getCurrentInfo?.EntityHandle))
		{
			IsLookAt = false;
			return false;
		}
		UnifiedStateComponent.SetDirectionState(ECharDirectionState.LookAtDirection);
		SetShowTarget(getCurrentInfo?.EntityHandle, getCurrentInfo?.SocketName);
		return true;
	}

	public void ForceIgnore(LockOnInfo target, bool enable)
	{
		if (enable)
		{
			if (IgnoreInfos.Exists((LockOnInfo ignoreInfo) => !ignoreInfo.Different(target)))
			{
				CombatLog.Instance.Error(CombatLog.EDebugModule.LockOn, ((EntityComponent)this).Entity, "重复进入忽略锁定状态！", default(ReadOnlySpan<(string, object)>));
				return;
			}
			if (IsLookAt)
			{
				LockOnInfo? getCurrentInfo = GetCurrentInfo;
				if (getCurrentInfo != null && !getCurrentInfo.Different(target))
				{
					CombatLog.Instance.Error(CombatLog.EDebugModule.LockOn, ((EntityComponent)this).Entity, "看向状态期间不能忽略锁定！", default(ReadOnlySpan<(string, object)>));
					return;
				}
			}
		}
		if (enable)
		{
			IgnoreInfos.Add(target);
			if (GetCurrentInfo != null && !target.Different(GetCurrentInfo))
			{
				if (IsHardLock)
				{
					RestoreIgnoreTarget = GetCurrentInfo;
				}
				SetCurrentInfo(null);
				SetShowTarget(null);
				if (UnifiedStateComponent.DirectionState != ECharDirectionState.AimDirection)
				{
					UnifiedStateComponent.SetDirectionState(ECharDirectionState.FaceDirection);
				}
			}
			return;
		}
		if (IgnoreInfos.Exists((LockOnInfo ignoreInfo) => !ignoreInfo.Different(target)))
		{
			IgnoreInfos = IgnoreInfos.FindAll((LockOnInfo ignoreInfo) => ignoreInfo.Different(target));
		}
		if (RestoreIgnoreTarget != null && !RestoreIgnoreTarget.Different(target))
		{
			if (!IsHardLock && LockOnUtils.IsValidLockOnTarget(target.EntityHandle) && UnifiedStateComponent.DirectionState != ECharDirectionState.AimDirection)
			{
				SetCurrentInfo(RestoreIgnoreTarget);
				SetShowTarget(RestoreIgnoreTarget.EntityHandle, RestoreIgnoreTarget.SocketName);
				SVarHardLockedQueue.Push(RestoreIgnoreTarget);
				UnifiedStateComponent.SetDirectionState(ECharDirectionState.LockDirection);
			}
			RestoreIgnoreTarget = null;
		}
	}

	private void TickCurrentInfo()
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		if (IsLookAt || IsInSpecialLock)
		{
			return;
		}
		if (TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.探索技能.新版控物"]))
		{
			ClearLockOnTarget();
			return;
		}
		LockOnInfo? getCurrentInfo = GetCurrentInfo;
		if (getCurrentInfo == null || getCurrentInfo.EntityHandle?.Valid != true || !HardLockConfig.HasValue)
		{
			return;
		}
		LockOnConfig value = HardLockConfig.Value;
		if (IsHardLock)
		{
			Vector tmpVector = TmpVector1;
			GetSkillBoneLocation(GetCurrentInfo.EntityHandle, GetCurrentInfo.SocketName, tmpVector);
			if (IsEntityContainsDisableHardLockTag(GetCurrentInfo.EntityHandle) || CannotBeDetected(value, GetCurrentInfo.EntityHandle, tmpVector))
			{
				ExitLockDirection();
			}
			else if (!IsCurrentLockOnPartEnabled())
			{
				DetectHardLockTargets(clearCache: true);
			}
		}
		else if (!IsCurrentLockOnPartEnabled() || IsEntityContainsDisableSoftLockTag(GetCurrentInfo.EntityHandle) || CannotBeDetected(value, GetCurrentInfo.EntityHandle, ((Entity)GetCurrentInfo.EntityHandle.Entity).GetComponent<BaseActorComponent>().ActorLocationProxy))
		{
			SetCurrentInfo(null);
			SetShowTarget(null);
		}
	}

	private void TickMoveDir()
	{
		if (InputComponent == null)
		{
			return;
		}
		Vector moveDirectionCache = InputComponent.GetMoveDirectionCache();
		if (InputComponent.GetCameraInput().Item1 != 0f || !MoveDirCache.Equals(moveDirectionCache, 1E-08))
		{
			MoveDirCache.Set(moveDirectionCache.X, moveDirectionCache.Y, 0.0);
			InputDirect.DeepCopy(ActorComp.InputDirectProxy);
			if (!MoveDirCache.IsNearlyZero(1E-08))
			{
				HasChangeInput = true;
			}
		}
		if (SpeedUpCleanTarget())
		{
			HasChangeInput = true;
		}
	}

	public void EnterLockDirection()
	{
		if (!IsLookAt)
		{
			if (IsHardLock || TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.方向状态.瞄准方向"]) || TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.探索技能.新版控物"]) || CameraController.Instance.MainModel.FightCamera.LogicComponent.IsDisableResetFocus != 0f)
			{
				return;
			}
			if (IsForceLock)
			{
				LockOnInfo? getCurrentInfo = GetCurrentInfo;
				if (getCurrentInfo != null && getCurrentInfo.EntityHandle?.Valid == true && UnifiedStateComponent.DirectionState == ECharDirectionState.LockDirection)
				{
					return;
				}
			}
			DetectHardLockTargets(clearCache: true);
			if (GetCurrentInfo == null)
			{
				ResetFocus();
				return;
			}
			CheckCount = 0;
		}
		SVarHardLockedQueue.Push(GetCurrentInfo);
		UnifiedStateComponent.SetDirectionState(ECharDirectionState.LockDirection);
	}

	public void ExitLockDirection()
	{
		if (IsHardLock && !IsForceLock)
		{
			if (IsLookAt)
			{
				UnifiedStateComponent.SetDirectionState(ECharDirectionState.LookAtDirection);
				return;
			}
			SetShowTarget(null);
			SVarHardLockedQueue.Clear();
			UnifiedStateComponent.SetDirectionState(ECharDirectionState.FaceDirection);
		}
	}

	private void OnBattleStateChanged(bool isInFight)
	{
		bool flag = IsCompensateLockDirection();
		if (!isInFight)
		{
			CompensateLockDirection();
		}
		else if (flag)
		{
			ExitLockDirection();
			QuitCompensateLockDirection();
			EnterLockDirection();
		}
	}

	private void CompensateLockDirection()
	{
		if (IsHardLock)
		{
			BuffComponent?.AddBuff(1001006001L, new AddBuffParam
			{
				InstigatorId = (BuffComponent?.CreatureDataId ?? 0),
				Reason = "角色强锁补偿buff"
			});
		}
	}

	private bool QuitCompensateLockDirection()
	{
		if (IsCompensateLockDirection() && BuffComponent != null)
		{
			BuffComponent.RemoveBuff(1001006001L, -1, "角色强锁补偿buff");
			return true;
		}
		return false;
	}

	public bool IsCompensateLockDirection()
	{
		return TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["被动.功能.多波次锁定补偿"]);
	}

	private void DetectHardLockTargets(bool clearCache)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (IsInSpecialLock || !HardLockConfig.HasValue)
		{
			return;
		}
		if (clearCache)
		{
			SVarHardLockedQueue.Clear();
		}
		LockOnConfig value = HardLockConfig.Value;
		List<LockOnInfo> list = DetectAlternativeTargets(value, isHardLock: true);
		while (list.Count > 0)
		{
			bool flag = true;
			for (int i = 0; i < list.Count; i++)
			{
				if (!SVarHardLockedQueue.Has(list[i]))
				{
					flag = false;
					break;
				}
			}
			if (!flag)
			{
				break;
			}
			SVarHardLockedQueue.Pop();
		}
		LockOnInfo lockOnInfo = FindTheBest(GetVipList(list, isHardLock: true), ESkillTargetPriority.镜头方向优先, isHardLock: true, value.ToleranceAngle, 0.0);
		SetCurrentInfo(lockOnInfo);
		if (lockOnInfo == null)
		{
			SetShowTarget(null);
			ExitLockDirection();
			return;
		}
		SVarHardLockedQueue.Push(lockOnInfo);
		SetShowTarget(lockOnInfo.EntityHandle, lockOnInfo.SocketName, isHardLock: true);
		TimeElapsedSinceLastLock = 0f;
		if (lockOnInfo != null && lockOnInfo.EntityHandle?.Valid == true)
		{
			LockOnDebug.SetDebugArrow(lockOnInfo, EColorType.Black);
		}
	}

	protected override int GetSelfCamp()
	{
		return (int)ActorComp.Actor.Camp;
	}

	private void OnRestoreTargetTagAddOrRemove(int tagId, bool tagExist)
	{
		if (tagExist)
		{
			if (IsHardLock)
			{
				OldInfoAtRemoveDisableHardLockTag = GetCurrentInfo;
			}
			return;
		}
		WorldEntity worldEntity = OldInfoAtRemoveDisableHardLockTag?.EntityHandle?.Entity;
		if (OldInfoAtRemoveDisableHardLockTag == null || worldEntity == null || !((ObjectBase)worldEntity).Valid)
		{
			return;
		}
		CharacterActorComponent component = ((Entity)worldEntity).GetComponent<CharacterActorComponent>();
		if (component == null || !((EntityComponent)component).Valid)
		{
			return;
		}
		FightCameraLogicComponent fightCameraLogicComponent = CameraModel.Instance.MainModel.FightCamera?.LogicComponent;
		if (fightCameraLogicComponent != null && fightCameraLogicComponent.CheckPositionInScreen(component.ActorLocationProxy, fightCameraLogicComponent.CameraAdjustController.CheckInScreenMinX, fightCameraLogicComponent.CameraAdjustController.CheckInScreenMaxX, fightCameraLogicComponent.CameraAdjustController.CheckInScreenMinY, fightCameraLogicComponent.CameraAdjustController.CheckInScreenMaxY))
		{
			if (!IsHardLock)
			{
				EnterLockDirection();
			}
			else
			{
				SetCurrentInfo(OldInfoAtRemoveDisableHardLockTag);
				SetShowTarget(GetCurrentInfo.EntityHandle, GetCurrentInfo.SocketName);
				SVarHardLockedQueue.Push(GetCurrentInfo);
			}
			OldInfoAtRemoveDisableHardLockTag = null;
		}
	}

	private void OnForceLockTagAddOrRemove(int tagId, bool tagExist)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		RoleInfo valueOrDefault;
		Nullable roleConfig;
		if (!tagExist)
		{
			roleConfig = CreatureComp.GetRoleConfig();
			int softLockConfigId;
			if (!roleConfig.HasValue)
			{
				softLockConfigId = 0;
			}
			else
			{
				valueOrDefault = roleConfig.GetValueOrDefault();
				softLockConfigId = valueOrDefault.LockOnDefaultId;
			}
			roleConfig = CreatureComp.GetRoleConfig();
			int hardLockConfigId;
			if (!roleConfig.HasValue)
			{
				hardLockConfigId = 0;
			}
			else
			{
				valueOrDefault = roleConfig.GetValueOrDefault();
				hardLockConfigId = valueOrDefault.LockOnLookOnId;
			}
			SetLockOnConfig(softLockConfigId, hardLockConfigId);
			IsForceLock = false;
			if (ForceLockEntityAddDispose != null)
			{
				ForceLockEntityAddDispose();
				ForceLockEntityAddDispose = null;
			}
			ExitLockDirection();
			return;
		}
		if (ForceLockId == 0)
		{
			ForceLockId = ConfigCommonParamById.GetIntConfig("SwitchLockOnWithTag").GetValueOrDefault();
		}
		roleConfig = CreatureComp.GetRoleConfig();
		int softLockConfigId2;
		if (!roleConfig.HasValue)
		{
			softLockConfigId2 = 0;
		}
		else
		{
			valueOrDefault = roleConfig.GetValueOrDefault();
			softLockConfigId2 = valueOrDefault.LockOnDefaultId;
		}
		SetLockOnConfig(softLockConfigId2, ForceLockId);
		EnterLockDirection();
		IsForceLock = true;
		LockOnInfo? getCurrentInfo = GetCurrentInfo;
		if (getCurrentInfo != null && getCurrentInfo.EntityHandle?.Valid == false && ForceLockEntityAddDispose == null)
		{
			ForceLockEntityAddDispose = EntityAddListener.ListenMonsterAddOnce((EntityHandle handle) =>
			{
				ForceLockEntityAddDispose = null;
				EnterLockDirection();
			}, ((ObjectBase)((EntityComponent)this).Entity).Id);
		}
	}

	private void SendRequestMessageIfHardLockStateChanged()
	{
		bool isHardLock = IsHardLock;
		if (IsHardLockInternal != isHardLock)
		{
			CombatNet instance = CombatNet.Instance;
			int num = (isHardLock ? 21165 : 16590);
			Entity entity = ((EntityComponent)this).Entity;
			IMessage message;
			if (!isHardLock)
			{
				IMessage val = (IMessage)(object)ExitViewDirectionPush.Create();
				message = val;
			}
			else
			{
				IMessage val = (IMessage)(object)EnterViewDirectionPush.Create();
				message = val;
			}
			instance.Send((EPushMessageId)num, entity, message);
			IsHardLockInternal = isHardLock;
		}
	}

	public void RefreshCurrentLockState(EntityHandle? target, string refreshSocket = "")
	{
		if (GetCurrentInfo?.EntityHandle != target)
		{
			return;
		}
		object obj;
		if (target == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = target.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterActorComponent>() : null);
		}
		CharacterActorComponent characterActorComponent = (CharacterActorComponent)obj;
		if (characterActorComponent == null)
		{
			return;
		}
		string text = GetCurrentInfo?.SocketName;
		if (!string.IsNullOrEmpty(text) && text == refreshSocket && characterActorComponent.LockOnParts.ContainsKey(text))
		{
			LockOnPart lockOnPart = characterActorComponent.LockOnParts[text];
			if (!lockOnPart.HardLockValid)
			{
				ExitLockDirection();
			}
			if (!lockOnPart.SoftLockValid)
			{
				SetShowTarget(null);
			}
		}
	}

	public bool SpeedUpCleanTarget()
	{
		bool flag = TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.技能中"]);
		bool flag2 = TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.移动不移除锁定"]);
		if (flag | flag2)
		{
			return false;
		}
		CharacterMoveComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterMoveComponent>();
		if (component != null && ((EntityComponent)component).Valid && component.Speed > 70f)
		{
			return true;
		}
		return false;
	}

	public void ResetTarget()
	{
		if (!IsLookAt && IsHardLock)
		{
			DetectHardLockTargets(clearCache: false);
		}
	}

	public bool ChangeShowTarget(Vector2D inputDirect, float angleCoefficient, float distCoefficient)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (IsLookAt || !IsHardLock || !HardLockConfig.HasValue || GetCurrentInfo == null)
		{
			return false;
		}
		List<LockOnInfo> list = DetectAlternativeTargets(HardLockConfig.Value, isHardLock: true);
		Vector actorLocationProxy = ActorLocationProxy;
		GetSkillBoneLocation(GetCurrentInfo.EntityHandle, GetCurrentInfo.SocketName, TmpVector1);
		TmpVector2.DeepCopy(actorLocationProxy);
		TmpVector2.Z = TmpVector1.Z;
		TmpVector1.SubtractionEqual(actorLocationProxy);
		MathUtils.Instance.LookRotationUpFirst(TmpVector1, Vector.UpVectorProxy, (object)InverseQuat);
		InverseQuat.Inverse(InverseQuat);
		double num = inputDirect.SizeSquared();
		LockOnInfo lockOnInfo = null;
		double num2 = 1E+50;
		for (int i = 0; i < list.Count; i++)
		{
			LockOnInfo lockOnInfo2 = list[i];
			if (!LockOnUtils.IsValidLockOnTarget(lockOnInfo2.EntityHandle) || lockOnInfo2.Equal(GetCurrentInfo))
			{
				continue;
			}
			GetSkillBoneLocation(lockOnInfo2.EntityHandle, lockOnInfo2.SocketName, TmpVector1);
			TmpVector1.SubtractionEqual(TmpVector2);
			InverseQuat.RotateVector(TmpVector1, TmpVector1);
			if (Math.Abs(TmpVector1.X) < 1E-08 && Math.Abs(TmpVector1.Y) < 1E-08)
			{
				continue;
			}
			double num3 = Math.Atan2(TmpVector1.Y, TmpVector1.X) * 57.295780181884766;
			double num4 = Math.Asin(TmpVector1.Z / TmpVector1.Size()) * 57.295780181884766;
			double num5 = Math.Sqrt(num3 * num3 + num4 * num4);
			TmpVector2D.X = num3;
			TmpVector2D.Y = num4;
			double num6 = TmpVector2D.DotProduct(inputDirect);
			if (!(num6 < 0.0))
			{
				double num7 = Math.Acos(num6 / Math.Sqrt(TmpVector2D.SizeSquared() * num)) * 57.295780181884766;
				double num8 = (double)angleCoefficient * num7 / 180.0 + (double)distCoefficient * num5;
				if (num8 < num2)
				{
					num2 = num8;
					lockOnInfo = lockOnInfo2;
				}
			}
		}
		if (lockOnInfo != null)
		{
			SetCurrentInfo(lockOnInfo);
			SetShowTarget(lockOnInfo.EntityHandle, lockOnInfo.SocketName, isHardLock: true);
			LockOnDebug.SetDebugArrow(lockOnInfo, EColorType.Black);
			return true;
		}
		return false;
	}

	public LockOnInfo? GetPredictedLockOnTarget()
	{
		BaseTagComponent? tagComponent = TagComponent;
		if (tagComponent != null && tagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.预测锁定"]))
		{
			return PredictedInfo;
		}
		return null;
	}

	public void SetPredictedLockOnTarget(LockOnInfo? predictedInfo)
	{
		PredictedInfo = predictedInfo;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterLockOnComponent characterLockOnComponent = (CharacterLockOnComponent)(object)componentTemplate;
		if (characterLockOnComponent.StatTickMoveDir != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)StatTickMoveDir), "StatTickMoveDir"))
		{
			return false;
		}
		if (characterLockOnComponent.StatTickCurrentInfo != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)StatTickCurrentInfo), "StatTickCurrentInfo"))
		{
			return false;
		}
		if (characterLockOnComponent.StatCheck != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)StatCheck), "StatCheck"))
		{
			return false;
		}
		if (characterLockOnComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (characterLockOnComponent.UnifiedStateComponent == null)
		{
			UnifiedStateComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)UnifiedStateComponent), "UnifiedStateComponent"))
		{
			return false;
		}
		if (characterLockOnComponent.InputComponent == null)
		{
			InputComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)InputComponent), "InputComponent"))
		{
			return false;
		}
		if (characterLockOnComponent.BuffComponent == null)
		{
			BuffComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BuffComponent), "BuffComponent"))
		{
			return false;
		}
		if (characterLockOnComponent.TagListeners != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagListeners), "TagListeners"))
		{
			return false;
		}
		if (characterLockOnComponent.MoveDirCache != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveDirCache), "MoveDirCache"))
		{
			return false;
		}
		IsForceLock = characterLockOnComponent.IsForceLock;
		ForceLockId = characterLockOnComponent.ForceLockId;
		if (characterLockOnComponent.ForceLockEntityAddDispose == null)
		{
			ForceLockEntityAddDispose = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ForceLockEntityAddDispose), "ForceLockEntityAddDispose"))
		{
			return false;
		}
		IsHardLockInternal = characterLockOnComponent.IsHardLockInternal;
		if (characterLockOnComponent.PredictedInfo == null)
		{
			PredictedInfo = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PredictedInfo), "PredictedInfo"))
		{
			return false;
		}
		return true;
	}
}
