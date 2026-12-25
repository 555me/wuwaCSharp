using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using AkiClient.Game.Aki.Character.Role.Common;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using CSharpScript.Game;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.NewWorld.Character.Common.Component;
using CSharpScript.Game.NewWorld.Character.Common.Component.Explore;
using CSharpScript.Game.NewWorld.Character.Common.Component.Move;
using CSharpScript.Game.NewWorld.Character.Role.Component;
using CSharpScript.Game.NewWorld.Pawn.Component;
using CSharpScript.Game.Utils;
using UnrealEngine;

public class RoleTeamComponent : EntityComponent
{
	private CharacterActorComponent? ActorComp;

	private CharacterBuffComponent? BuffComponent;

	private BaseTagComponent? TagComponent;

	private CharacterUnifiedStateComponent? StateComp;

	private CharacterFloatingComponent? FloatingComp;

	private RoleInheritComponent? InheritComp;

	private CharacterSkillComponent? SkillComp;

	private RoleQteComponent? QteComp;

	private CharacterMoveComponent? MoveComp;

	private CharacterInputComponent? InputComp;

	private CharacterLockOnComponent? LockOnComp;

	private CharacterManipulateComponent? ManipulateComp;

	private CharacterManipulateInteractComponent? ManipulateInteractComp;

	private CharacterExploreComponent? CharacterExploreComp;

	private RoleSceneInteractComponent? RoleSceneInteractComp;

	private CharacterMovementSyncComponent? MovementSyncComp;

	private CharacterDriveVehicleComponent? DriveVehicleComp;

	private PD_CharacterControllerDataGroup_C? GoBattleMaterial;

	private PD_CharacterControllerData_C? GoDownMaterial;

	private double ChangeRoleCdEndTime = -1.0;

	private ETeamState? TeamState;

	public bool GoBattleSkill;

	private ITagTask? NotHideTagTask;

	private ITagTask? IsStiffTagTask;

	private ITagTask? AiNotHideTagTask;

	private ITagTask? AiIsStiffTagTask;

	private ITagTask? AiPossessTagTask;

	private ITagTask? CanAiPossessTagTask;

	private int QuitEffectHandle;

	private TimerHandle? WaitQuitEffectTimer;

	private bool InheritedTransform;

	private bool DelayOutOfControl;

	private readonly Vector TempVector = Vector.Create();

	private readonly Rotator TempRotator = Rotator.Create();

	private readonly Quat TempQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private bool ShouldRestoreMoveState;

	private TEnumAsByte<EMovementMode> CachedMoveMode;

	private byte CachedCustomMoveMode;

	[StaticVariableRuleIgnore]
	private static readonly float DetectHeight = 50f;

	[StaticVariableRuleIgnore]
	private static readonly int[] TagsShouldClearWhenGoDown = new int[1] { GameplayTagDefine.EGameplayTagId["角色.Common.寻路模式"] };

	public override bool NeedInitInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedPostActivateInternal => true;

	public override bool NeedEndInternal => true;

	protected override bool OnInit()
	{
		BuffComponent = ((EntityComponent)this).Entity.GetComponent<CharacterBuffComponent>();
		TagComponent = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		ActorComp = ((EntityComponent)this).Entity.GetComponent<CharacterActorComponent>();
		StateComp = ((EntityComponent)this).Entity.GetComponent<CharacterUnifiedStateComponent>();
		FloatingComp = ((EntityComponent)this).Entity.GetComponent<CharacterFloatingComponent>();
		InheritComp = ((EntityComponent)this).Entity.GetComponent<RoleInheritComponent>();
		SkillComp = ((EntityComponent)this).Entity.GetComponent<CharacterSkillComponent>();
		QteComp = ((EntityComponent)this).Entity.GetComponent<RoleQteComponent>();
		MoveComp = ((EntityComponent)this).Entity.GetComponent<CharacterMoveComponent>();
		InputComp = ((EntityComponent)this).Entity.GetComponent<CharacterInputComponent>();
		LockOnComp = ((EntityComponent)this).Entity.GetComponent<CharacterLockOnComponent>();
		ManipulateComp = ((EntityComponent)this).Entity.GetComponent<CharacterManipulateComponent>();
		ManipulateInteractComp = ((EntityComponent)this).Entity.GetComponent<CharacterManipulateInteractComponent>();
		CharacterExploreComp = ((EntityComponent)this).Entity.GetComponent<CharacterExploreComponent>();
		RoleSceneInteractComp = ((EntityComponent)this).Entity.GetComponent<RoleSceneInteractComponent>();
		DriveVehicleComp = ((EntityComponent)this).Entity.GetComponent<CharacterDriveVehicleComponent>();
		MovementSyncComp = ((EntityComponent)this).Entity.GetComponent<CharacterMovementSyncComponent>();
		return true;
	}

	protected override bool OnStart()
	{
		string effectPath = EffectUtil.GetEffectPath("GoBattleMaterial");
		ResourceSystem.Instance.LoadAsync<PD_CharacterControllerDataGroup_C>(effectPath, (Action<PD_CharacterControllerDataGroup_C, string>)((PD_CharacterControllerDataGroup_C? effect, string _) =>
		{
			if (effect != null)
			{
				GoBattleMaterial = effect;
			}
		}), 100, "js_undefined");
		string effectPath2 = EffectUtil.GetEffectPath("GoDownMaterial");
		ResourceSystem.Instance.LoadAsync<PD_CharacterControllerData_C>(effectPath2, (Action<PD_CharacterControllerData_C, string>)((PD_CharacterControllerData_C? effect, string _) =>
		{
			if (effect != null)
			{
				GoDownMaterial = effect;
			}
		}), 100, "js_undefined");
		return true;
	}

	protected override void OnPostActivate()
	{
		ListenForAiPossessTag();
		if (ShouldAiPossessWhenActive() && ActorComp.IsAutonomousProxy)
		{
			DelayOutOfControl = false;
			if (TrySetControlByAi("ai possess when active", sync: true))
			{
				EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.OnRoleGoBattleWithAi);
			}
			return;
		}
		RefreshTeamTag();
		if (DelayOutOfControl)
		{
			DelayOutOfControl = false;
			ExecuteOutOfControl();
		}
	}

	protected void ListenForAiPossessTag()
	{
		if (!ActorComp.IsAutonomousProxy)
		{
			return;
		}
		AiPossessTagTask = TagComponent.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["角色.Common.入队Ai接管"], (int tagId, bool tagExist) =>
		{
			if (tagExist && (GetTeamState() == ETeamState.UnderStage || GetTeamState() == ETeamState.OnStageWithoutControl))
			{
				GoBattleWithAi();
			}
		});
		CanAiPossessTagTask = TagComponent.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["角色.Common.Ai可接管"], (int tagId, bool tagExist) =>
		{
			if (GetTeamState() != ETeamState.OnStage)
			{
				if (!tagExist && GetTeamState() == ETeamState.OnStageWithAi)
				{
					OnGoDownAction();
				}
				else if (tagExist && GetTeamState() != ETeamState.OnStageWithAi)
				{
					BaseTagComponent? tagComponent = TagComponent;
					if (tagComponent != null && tagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.入队Ai接管"]))
					{
						GoBattleWithAi();
					}
				}
			}
		});
	}

	private void GoBattleWithAi()
	{
		if (GetTeamState() != ETeamState.OnStageWithAi && CanPossessedByAi())
		{
			EntityHandle entityHandle = SceneTeamModel.Instance.GetCurrentTeamItem?.EntityHandle;
			bool? flag;
			if (entityHandle == null)
			{
				flag = null;
			}
			else
			{
				WorldEntity? entity = entityHandle.Entity;
				flag = ((entity == null) ? ((bool?)null) : ((Entity)entity).GetComponent<BaseTagComponent>()?.HasAllTag(new int[2]
				{
					GameplayTagDefine.EGameplayTagId["行为状态.位置状态.空中"],
					GameplayTagDefine.EGameplayTagId["行为状态.动作状态.特殊滚动"]
				}));
			}
			bool? flag2 = flag;
			bool valueOrDefault = flag2 == true;
			RefreshPosition(entityHandle, valueOrDefault, allowRefresh: true, forceInherit: false, doHeightDetect: false);
			if (TrySetControlByAi("Tag添加", sync: true))
			{
				EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.OnRoleGoBattleWithAi);
			}
		}
	}

	protected override bool OnEnd()
	{
		AiPossessTagTask?.EndTask();
		AiPossessTagTask = null;
		CanAiPossessTagTask?.EndTask();
		CanAiPossessTagTask = null;
		ShouldRestoreMoveState = false;
		ClearWaiters();
		return true;
	}

	private void ClearTagWaiters()
	{
		NotHideTagTask?.EndTask();
		NotHideTagTask = null;
		IsStiffTagTask?.EndTask();
		IsStiffTagTask = null;
		AiNotHideTagTask?.EndTask();
		AiNotHideTagTask = null;
		AiIsStiffTagTask?.EndTask();
		AiIsStiffTagTask = null;
	}

	private void ClearWaiters()
	{
		ClearTagWaiters();
		InterruptDisableWithEffect();
	}

	public bool NeedSyncTransform()
	{
		return !InheritedTransform;
	}

	public static void OnChangeRole(EntityHandle? lastRole, EntityHandle newRole, bool useGoBattleSkill, double coolDownTime, bool goDownWaitSkillEnd, bool allowRefreshTransform, bool forceInheritTransform, bool aiPossessWhenGoDown)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("Last", lastRole?.Id);
		buffer[1] = ("New", newRole.Id);
		instance.Info((ELogModule)43, (ELogAuthor)49, "执行战斗换人", (ReadOnlySpan<(string, object)>)buffer);
		object obj;
		if (lastRole == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = lastRole.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<RoleTeamComponent>() : null);
		}
		RoleTeamComponent roleTeamComponent = (RoleTeamComponent)obj;
		RoleTeamComponent component = ((Entity)newRole.Entity).GetComponent<RoleTeamComponent>();
		WorldEntity? entity2 = newRole.Entity;
		CreatureDataComponent creatureDataComponent = ((entity2 != null) ? ((Entity)entity2).GetComponent<CreatureDataComponent>() : null);
		WorldEntity? entity3 = newRole.Entity;
		CreatureDataComponent creatureDataComponent2 = ((entity3 != null) ? ((Entity)entity3).GetComponent<CreatureDataComponent>() : null);
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
		buffer2[0] = ("Last is valid", lastRole?.Valid ?? false);
		buffer2[1] = ("Last is removing", creatureDataComponent?.GetRemoveState() ?? true);
		buffer2[2] = ("new is valid", newRole?.Valid ?? false);
		buffer2[3] = ("new is removing", creatureDataComponent2?.GetRemoveState() ?? true);
		instance2.Info((ELogModule)43, (ELogAuthor)114, "Bug 追踪 RoleTeamComponent OnChangeRole", (ReadOnlySpan<(string, object)>)buffer2);
		ETeamGroupType valueOrDefault = SceneTeamModel.Instance.CurrentGroupType.GetValueOrDefault();
		bool flag = SceneTeamDefine.needInheritTypeSet.Contains(valueOrDefault);
		CharacterSkillComponent characterSkillComponent = roleTeamComponent?.SkillComp;
		if (goDownWaitSkillEnd && characterSkillComponent != null && characterSkillComponent.CurrentSkill != null && !characterSkillComponent.IsMainSkillReadyEnd)
		{
			EntityHandle entityHandle = characterSkillComponent.SkillTarget;
			if (entityHandle == null && FormationDataController.Instance.GlobalIsInFight)
			{
				CharacterLockOnComponent? lockOnComp = roleTeamComponent.LockOnComp;
				lockOnComp?.DetectSoftLockTarget(new SkillTargetImpl());
				entityHandle = lockOnComp?.GetCurrentTarget();
			}
			CharacterBuffComponent buffComponent = roleTeamComponent.BuffComponent;
			if (entityHandle != null && buffComponent != null && buffComponent.HasBuffAuthority())
			{
				buffComponent.AddBuff(1101006002L, new AddBuffParam
				{
					InstigatorId = buffComponent.CreatureDataId,
					Reason = "战斗换人"
				});
			}
		}
		bool specialRollInAir = false;
		bool flag2 = false;
		BaseTagComponent baseTagComponent = roleTeamComponent?.TagComponent;
		if (baseTagComponent != null)
		{
			flag2 = baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.位置状态.攀爬"]) || baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.位置状态.水中"]) || baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.机甲通用.状态.水中"]);
			specialRollInAir = baseTagComponent.HasAllTag(new int[2]
			{
				GameplayTagDefine.EGameplayTagId["行为状态.位置状态.空中"],
				GameplayTagDefine.EGameplayTagId["行为状态.动作状态.特殊滚动"]
			});
		}
		component.PerformPossess();
		if (roleTeamComponent != null && roleTeamComponent != component)
		{
			Log instance3 = Log.Instance;
			(string, object) reference = ("Entity", ((ObjectBase)(((EntityComponent)roleTeamComponent).Entity?)).Id);
			instance3.Info((ELogModule)43, (ELogAuthor)49, "角色下场", new ReadOnlySpan<(string, object)>(in reference));
			if (GlobalData.GameInstance != null)
			{
				GlobalData.BpEventManager.当换人完成时.Broadcast();
			}
			component.ManipulateComp?.SetDataFromOldRole(lastRole);
			component.ManipulateInteractComp?.SetDataFromOldRole(lastRole);
			component.CharacterExploreComp?.SetDataFromOldRole(lastRole);
			component.RoleSceneInteractComp?.SetDataFromOldRole(lastRole);
			roleTeamComponent.ManipulateInteractComp?.ClearTarget();
			roleTeamComponent.ClearMovePlatformAttach();
			bool num = (roleTeamComponent.ShouldAiPossessWhenGoDown() | aiPossessWhenGoDown) && CharacterUtils.CanEntityPossessedByAi(lastRole) && !SceneTeamController.Instance.IsAiPossessDisabledByOnline();
			bool flag3 = roleTeamComponent.TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.切人不隐藏"]);
			if (!num && (flag || !flag3))
			{
				roleTeamComponent.SkillComp.StopGroup1Skill("RoleTeamComponent.OnChangeRole");
			}
			RoleInheritComponent.StateInherit(skill: roleTeamComponent.TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.技能中"]) && !roleTeamComponent.SkillComp.IsMainSkillReadyEnd, last: roleTeamComponent.InheritComp, newly: component.InheritComp, inheritType: component.QteComp.IsInQte ? ERoleInheritType.QTE : ERoleInheritType.NORMAL);
			if (num)
			{
				roleTeamComponent.GoDownWithAi(flag);
			}
			else
			{
				roleTeamComponent.GoDown(flag);
			}
			roleTeamComponent.CommitChangeRoleCoolDown(coolDownTime);
		}
		ETeamState? eTeamState = component?.GetTeamState();
		bool forceInherit = flag2 | forceInheritTransform | flag;
		bool? flag4;
		if (roleTeamComponent == null)
		{
			flag4 = null;
		}
		else
		{
			Entity entity4 = ((EntityComponent)roleTeamComponent).Entity;
			flag4 = ((entity4 == null) ? ((bool?)null) : entity4.GetComponent<CreatureDataComponent>()?.IsMecha());
		}
		bool? flag5 = flag4;
		bool? flag6;
		if (component == null)
		{
			flag6 = null;
		}
		else
		{
			Entity entity5 = ((EntityComponent)component).Entity;
			flag6 = ((entity5 == null) ? ((bool?)null) : entity5.GetComponent<CreatureDataComponent>()?.IsMecha());
		}
		bool doHeightDetect = flag5 != flag6;
		component.RefreshPosition(lastRole, specialRollInAir, allowRefreshTransform, forceInherit, doHeightDetect);
		component.GoBattle(!flag2 & useGoBattleSkill, doHeightDetect);
		FightCameraLogicComponent component2 = ((Entity)CameraController.Instance.MainModel.FightCamera).GetComponent<FightCameraLogicComponent>();
		if (component != null && component.TagComponent?.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.QTE"]) == true)
		{
			component2.ResetArmLocation(fading: true, component2.CameraLocationFadeTime, component2.DefaultCurveConfigs.GetValueOrDefault(EFightCameraDefault.QTE技能切人相机平滑曲线));
		}
		else if (component != null && component.GoBattleSkill)
		{
			component2.ResetArmLocation(fading: true, component2.CameraLocationFadeTime, component2.DefaultCurveConfigs.GetValueOrDefault(EFightCameraDefault.入场技切人相机平滑曲线));
		}
		else if (eTeamState == ETeamState.OnStageWithAi || eTeamState == ETeamState.OnStageWithoutControl)
		{
			component2.ResetArmLocation(fading: true, component2.CameraLocationFadeTime, component2.DefaultCurveConfigs.GetValueOrDefault(EFightCameraDefault.切场上角色时相机平滑曲线));
		}
	}

	public void OnGoDownAction()
	{
		ETeamGroupType valueOrDefault = SceneTeamModel.Instance.CurrentGroupType.GetValueOrDefault();
		bool flag = SceneTeamDefine.needInheritTypeSet.Contains(valueOrDefault);
		CharacterSkillComponent skillComp = SkillComp;
		if (skillComp != null && skillComp.CurrentSkill != null && !skillComp.IsMainSkillReadyEnd)
		{
			EntityHandle entityHandle = skillComp.SkillTarget;
			if (entityHandle == null && FormationDataController.Instance.GlobalIsInFight)
			{
				CharacterLockOnComponent? lockOnComp = LockOnComp;
				lockOnComp?.DetectSoftLockTarget(new SkillTargetImpl());
				entityHandle = lockOnComp?.GetCurrentTarget();
			}
			CharacterBuffComponent buffComponent = BuffComponent;
			if (entityHandle != null && buffComponent != null && buffComponent.HasBuffAuthority())
			{
				buffComponent.AddBuff(1101006002L, new AddBuffParam
				{
					InstigatorId = buffComponent.CreatureDataId,
					Reason = "战斗换人"
				});
			}
		}
		Log.Instance.Info((ELogModule)43, (ELogAuthor)114, "角色下场", new ReadOnlySpan<(string, object)>(("Entity", (object)((ObjectBase)((EntityComponent)this).Entity).Id)));
		ManipulateInteractComp?.ClearTarget();
		ClearMovePlatformAttach();
		if (flag || !TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.切人不隐藏"]))
		{
			SkillComp.StopGroup1Skill("RoleTeamComponent.OnChangeRole");
		}
		GoDown(flag, useEffect: true);
	}

	private void PerformPossess()
	{
		((EntityComponent)this).Entity.GetComponent<CharacterAiComponent>()?.SetAiEnableByPlayerControl(enable: false);
		AController characterController = (AController)(object)Global.CharacterController;
		TsBaseCharacter actor = ActorComp.Actor;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("roleActor", actor);
		buffer[1] = ("valid:", ((UnrealObject)actor).IsValid());
		instance.Info((ELogModule)35, (ELogAuthor)114, "RoleTeam PerformPossess", (ReadOnlySpan<(string, object)>)buffer);
		if ((object)characterController.Pawn != actor)
		{
			CacheSpecialMoveMode();
			((UActorComponent)((ACharacter)actor).Mesh).AddTickPrerequisiteActor((AActor)(object)characterController);
			characterController.Possess((APawn)(object)actor);
			MoveComp.StopMove(isStop: false, "RoleTeamComponent.PerformPossess");
			CharacterInputComponent? inputComp = InputComp;
			if (inputComp == null || !((EntityComponent)inputComp).Active)
			{
				InputComp?.SetActive(value: true);
			}
			RestoreSpecialMoveState();
		}
	}

	private void CacheSpecialMoveMode()
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		CharacterActorComponent? actorComp = ActorComp;
		UCharacterMovementComponent val = ((actorComp != null) ? ((ACharacter)actorComp.Actor).CharacterMovement : null);
		if (val == null || !((UnrealObject)val).IsValid())
		{
			ShouldRestoreMoveState = false;
			return;
		}
		bool flag = GetTeamState() == ETeamState.OnStageWithAi || GetTeamState() == ETeamState.OnStage;
		bool flag2 = InputComp?.IsDisableByReason(EDisableInputReason.SpecialMove) ?? false;
		ShouldRestoreMoveState = flag & flag2;
		if (ShouldRestoreMoveState)
		{
			CachedCustomMoveMode = val.CustomMovementMode;
			CachedMoveMode = val.MovementMode;
		}
	}

	private void RestoreSpecialMoveState()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		CharacterActorComponent? actorComp = ActorComp;
		UCharacterMovementComponent val = ((actorComp != null) ? ((ACharacter)actorComp.Actor).CharacterMovement : null);
		if (val == null || !((UnrealObject)val).IsValid())
		{
			ShouldRestoreMoveState = false;
		}
		if (ShouldRestoreMoveState)
		{
			ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
			{
				Mode = TEnumAsByte<EMovementMode>.op_Implicit(CachedMoveMode),
				CustomMode = CachedCustomMoveMode,
				Context = "[RoleTeamComponent Restore Special Move State]"
			});
		}
		ShouldRestoreMoveState = false;
	}

	private void RefreshPosition(EntityHandle? lastRole, bool specialRollInAir, bool allowRefresh, bool forceInherit, bool doHeightDetect)
	{
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		InheritedTransform = false;
		bool clearInputFacing = lastRole == null;
		if (AutoRunModel.Instance.IsInLogicTreeGmMode())
		{
			Log.Instance.Info((ELogModule)43, (ELogAuthor)49, "人物上场，GM推进中，继承位置", default(ReadOnlySpan<(string, object)>));
			InheritTransform(clearInputFacing, lastRole);
			return;
		}
		if (!allowRefresh)
		{
			Log.Instance.Info((ELogModule)43, (ELogAuthor)49, "人物上场，不允许改变位置", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (forceInherit)
		{
			Log.Instance.Info((ELogModule)43, (ELogAuthor)49, "人物上场，强制继承位置", default(ReadOnlySpan<(string, object)>));
			InheritTransform(clearInputFacing, lastRole);
			return;
		}
		if (QteComp.IsInQte)
		{
			Log.Instance.Info((ELogModule)43, (ELogAuthor)49, "人物上场，角色QTE中，不更新位置", default(ReadOnlySpan<(string, object)>));
			return;
		}
		object obj;
		if (lastRole == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = lastRole.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<BaseTagComponent>() : null);
		}
		BaseTagComponent baseTagComponent = (BaseTagComponent)obj;
		if (baseTagComponent == null || !baseTagComponent.HasAnyTag((IEnumerable<int>)new int[6]
		{
			GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.前台不受控制"],
			GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.前台Ai控制"],
			GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.前台"],
			GameplayTagDefine.EGameplayTagId["角色.BaseRole.技能通用标识.幻象变身中"],
			GameplayTagDefine.EGameplayTagId["角色.Common.切人不隐藏"],
			GameplayTagDefine.EGameplayTagId["功能.功能制作.被击硬直时间"]
		}))
		{
			Log.Instance.Info((ELogModule)43, (ELogAuthor)49, "人物上场，上个角色不在场，继承位置", default(ReadOnlySpan<(string, object)>));
			InheritTransform(clearInputFacing, lastRole);
			return;
		}
		Log.Instance.Info((ELogModule)43, (ELogAuthor)49, "人物上场，上个角色还在场，进行寻点", default(ReadOnlySpan<(string, object)>));
		bool flag = baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.BUFF通用标识.切人强制地面寻点"]);
		bool flag2 = specialRollInAir || (!flag && baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.位置状态.空中"]));
		if (doHeightDetect)
		{
			float? num;
			if (lastRole == null)
			{
				num = null;
			}
			else
			{
				WorldEntity? entity2 = lastRole.Entity;
				num = ((entity2 == null) ? ((float?)null) : ((Entity)entity2).GetComponent<BaseMoveComponent>()?.GetHeightAboveGround(DetectHeight));
			}
			float? num2 = num;
			bool flag3 = num2.HasValue && num2 >= DetectHeight;
			flag2 = (!flag & flag3) | flag2;
		}
		((EntityComponent)this).Entity.GetComponent<RoleQteComponent>().SetQtePosition(new IOffsetParam
		{
			Rotate = (flag2 ? 35f : 80f),
			Length = (flag2 ? 150f : 200f),
			Height = (flag2 ? (-100f) : 0f),
			ReferenceTarget = false,
			QteType = (flag2 ? EQteType.InAir : EQteType.OnLand)
		});
		EMovementMode mode = (EMovementMode)((!flag2) ? 1 : 3);
		MoveComp?.ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
		{
			Mode = mode,
			Context = "[RoleTeamComponent.RefreshPosition]"
		});
	}

	public bool InheritTransform(bool clearInputFacing = false, EntityHandle? lastRole = null)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		InheritedTransform = true;
		Nullable spawnTransform = SceneTeamModel.Instance.GetSpawnTransform();
		if (!spawnTransform.HasValue)
		{
			Log.Instance.Error((ELogModule)43, (ELogAuthor)49, "继承位置失败，获取角色Transform为空", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		FTransformDouble value = spawnTransform.Value;
		CharacterDriveVehicleComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterDriveVehicleComponent>();
		if (component == null || !component.IsOnVehicle)
		{
			if (MoveComp.IsStandardGravity)
			{
				FRotator val = new FRotator(0f, value.Rotator().Yaw, 0f);
				FQuat val2 = val.Quaternion();
				value.SetRotation(ref val2);
			}
			else
			{
				TempQuat.FromUeQuat(value.GetRotation());
				TempQuat.RotateVector(Vector.ForwardVectorProxy, TempVector);
				MathUtils.Instance.LookRotationUpFirst(TempVector, MoveComp.GravityUp, (object)TempRotator);
				TempRotator.Quaternion(TempQuat);
				FQuat val2 = TempQuat.ToUeQuat();
				value.SetRotation(ref val2);
			}
		}
		Log.Instance.Info((ELogModule)43, (ELogAuthor)49, "继承位置", new ReadOnlySpan<(string, object)>(("Location", (object)value.GetLocation())));
		ActorComp.SetActorTransform(value, "换人.上场", sweep: false);
		if (clearInputFacing)
		{
			ActorComp.SetInputFacing(OneOf<IVector, FVector>.op_Implicit((IVector)(object)ActorComp.ActorForwardProxy));
		}
		SceneTeamModel.Instance.SetLastTransform(null);
		if (FixMechaFeetLocation(lastRole))
		{
			return true;
		}
		CharacterUnifiedStateComponent stateComp = StateComp;
		CharacterFloatingComponent characterFloatingComponent = ((lastRole != null && lastRole.Valid) ? ((Entity)lastRole.Entity).GetComponent<CharacterFloatingComponent>() : null);
		bool flag = characterFloatingComponent != null && ((EntityComponent)characterFloatingComponent).Valid && characterFloatingComponent.WasNearGround;
		if (stateComp.PositionState == ECharPositionState.Ground && SceneTeamModel.Instance.LastEntityIsOnGround)
		{
			FixSwitchLocation("换人.地面修正", lastRole);
		}
		else if (stateComp.MoveState == ECharMoveState.Slide || stateComp.MoveState == ECharMoveState.NormalSki)
		{
			FixSwitchLocation("换人.滑行修正", lastRole);
		}
		else
		{
			if (!flag)
			{
				CharacterFloatingComponent? floatingComp = FloatingComp;
				if (floatingComp == null || !floatingComp.InFloatingState)
				{
					goto IL_023c;
				}
			}
			FixSwitchLocation("换人.悬浮修正", lastRole);
		}
		goto IL_023c;
		IL_023c:
		return true;
	}

	private void FixSwitchLocation(string context, EntityHandle? lastRole = null)
	{
		float num = 0f;
		CharacterFloatingComponent characterFloatingComponent = ((lastRole != null && lastRole.Valid) ? ((Entity)lastRole.Entity).GetComponent<CharacterFloatingComponent>() : null);
		if (characterFloatingComponent != null && ((EntityComponent)characterFloatingComponent).Valid && characterFloatingComponent.WasNearGround)
		{
			CharacterActorComponent component = ((Entity)lastRole.Entity).GetComponent<CharacterActorComponent>();
			if (component != null && ((EntityComponent)component).Valid)
			{
				num = ActorComp.HalfHeight - component.HalfHeight;
			}
			num -= characterFloatingComponent.WasNearGroundDist;
		}
		ActorComp.FixSwitchLocation(context, showLog: true, ignoreHalfHeight: true, num);
	}

	private bool FixMechaFeetLocation(EntityHandle? lastRole = null)
	{
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		if (lastRole != null)
		{
			WorldEntity? entity = lastRole.Entity;
			if (((entity != null) ? new bool?(((ObjectBase)entity).Valid) : ((bool?)null)) == true)
			{
				CreatureDataComponent component = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
				if (component == null || !component.IsMecha())
				{
					if (lastRole != null)
					{
						WorldEntity? entity2 = lastRole.Entity;
						if (((entity2 == null) ? ((bool?)null) : ((Entity)entity2).GetComponent<CreatureDataComponent>()?.IsMecha()) == true)
						{
							goto IL_009d;
						}
					}
					return false;
				}
				goto IL_009d;
			}
		}
		return false;
		IL_009d:
		if (ActorComp == null)
		{
			return false;
		}
		float halfHeight = ActorComp.HalfHeight;
		float num = ((Entity)lastRole.Entity).GetComponent<CharacterActorComponent>()?.HalfHeight ?? 0f;
		Vector actorLocationProxy = ActorComp.ActorLocationProxy;
		ActorComp.SetActorLocation(new FVectorDouble(actorLocationProxy.X, actorLocationProxy.Y, actorLocationProxy.Z - (double)num + (double)halfHeight), "机甲换人，同步FeetLocation");
		var (flag, val) = ActorComp.FixActorLocation(ActorComp.ScaledRadius, showLog: true, null, "机甲下机.陷地修正", bTryTwice: false);
		if (flag && val != null)
		{
			ActorComp.SetActorLocation(val.ToUeVector(false), "机甲下机.陷地修正", sweep: false);
		}
		return true;
	}

	private void GoBattle(bool useGoBattleSkill, bool doHeightDetect)
	{
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		if (QteComp.IsInQte)
		{
			GoBattleSkill = false;
		}
		else
		{
			bool flag = TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.BUFF通用标识.无QTE则强制出场技"]);
			LockOnComp.DetectSoftLockTarget(new SkillTargetImpl());
			EntityHandle currentTarget = LockOnComp.GetCurrentTarget();
			bool flag2 = TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.后台"]);
			bool flag3 = TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.前台Ai控制"]);
			GoBattleSkill = flag || (useGoBattleSkill && (flag2 | flag3) && currentTarget != null);
		}
		ClearWaiters();
		ClearOutGameRoleTags();
		SetTeamTag(ETeamState.OnStage);
		if (!PlotModel.Instance.InSeamlessFormation)
		{
			((EntityComponent)this).Entity.EnableByKey((EEntityDisableKey)1, true);
		}
		else
		{
			((EntityComponent)this).Entity.DisableByKey((EEntityDisableKey)1, true);
		}
		EnableByOutOfRange();
		EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.OnRoleGoUpEnable);
		TickProcessSystem.Instance.RegisterOnceTickProcess((ETickingGroup)5, true, (Action<float>)NextSpawnGoBattleMaterial);
		ActorComp.KuroMoveAlongFloor(Vector.ZeroVector, 0f, "GoBattle");
		if (!UiCameraModel.Instance.IsActivate())
		{
			CameraController.Instance.ExitCameraMode(ECustomCameraMode.Widget, 0f, (EViewTargetBlendFunction)0);
		}
		if (GoBattleSkill)
		{
			bool flag4 = StateComp.PositionState == ECharPositionState.Air;
			int num;
			if (StateComp.PositionState == ECharPositionState.Floating)
			{
				CharacterFloatingComponent? floatingComp = FloatingComp;
				num = ((floatingComp != null && !floatingComp.IsOnGround) ? 1 : 0);
			}
			else
			{
				num = 0;
			}
			bool flag5 = (byte)num != 0;
			if (doHeightDetect)
			{
				float? num2 = ((EntityComponent)this).Entity.GetComponent<BaseMoveComponent>()?.GetHeightAboveGround(DetectHeight);
				flag4 = flag4 || num2.GetValueOrDefault() >= DetectHeight;
			}
			ActorComp.Actor.FightCommand(flag4 | flag5);
		}
		EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.OnRoleGoUp);
	}

	private void NextSpawnGoBattleMaterial(float delta)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		TimerSystem.Instance.Next((TTimerAction)((float _) =>
		{
			SpawnGoBattleMaterial();
		}), (Stat)null, (string)null);
	}

	private void SpawnGoBattleMaterial()
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		if (!((EntityComponent)this).Entity.Active)
		{
			return;
		}
		if (SceneTeamModel.Instance.CurrentGroupType == ETeamGroupType.Plot)
		{
			int roleId = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>().GetRoleId();
			int baseRoleId = RoleConfig.Instance.GetBaseRoleId(roleId);
			UObject goBattleMaterial = (UObject)(object)PlotModel.Instance.GoBattleMaterial;
			if (goBattleMaterial != null && RoleModel.Instance.IsMainRole(baseRoleId))
			{
				ActorComp.Actor.CharRenderingComponent.AddMaterialControllerData(goBattleMaterial);
			}
			return;
		}
		if (GoBattleMaterial != null)
		{
			ActorComp.Actor.CharRenderingComponent.AddMaterialControllerDataGroup((UObject?)(object)GoBattleMaterial);
		}
		int id = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, new Nullable(ActorComp.ActorTransform), "/Game/Aki/Effect/EffectGroup/Common/DA_Fx_Group_ChangeRole_Play.DA_Fx_Group_ChangeRole_Play", "[RoleTeamComponent.SpawnGoBattleMaterial]", new EffectContext(((ObjectBase)((EntityComponent)this).Entity).Id));
		EffectSystem.Instance.SetAdditionTimeScale(ETimeScaleSourceType.SelfCentered, id, CharacterModel.Instance.InverseSelfCenteredTimeDilation);
		if (EffectSystem.Instance.IsValid(id))
		{
			EffectSystem.Instance.GetEffectActor(id).K2_AttachToComponent((USceneComponent?)(object)ActorComp.SkeletalMesh, FNameUtil.NONE, (EAttachmentRule)2, (EAttachmentRule)2, (EAttachmentRule)2, bWeldSimulatedBodies: true);
		}
	}

	public void ReplayExitSkillGoDown(EntityHandle myHandle)
	{
		if (!((EntityComponent)this).Entity.Active)
		{
			((EntityComponent)this).Entity.EnableByKey((EEntityDisableKey)1, true);
			if (!((EntityComponent)this).Entity.Active)
			{
				((EntityComponent)this).Entity.DisableByKey((EEntityDisableKey)1, true);
				Log.Instance.Info((ELogModule)43, (ELogAuthor)103, "延奏重放：解除GoDown后实体仍未激活，跳过退场技重放", new ReadOnlySpan<(string, object)>(("Entity", (object)((ObjectBase)((EntityComponent)this).Entity).Id)));
				return;
			}
			EventSystem.Instance.Emit(EEventName.OnReplayExitSkillStart, ((ObjectBase)((EntityComponent)this).Entity).Id);
		}
		QteComp.UseExitSkill(myHandle);
		ClearWaiters();
		InterruptDisableWithEffect();
		CharacterBuffComponent? buffComponent = BuffComponent;
		if (buffComponent != null && buffComponent.HasBuffAuthority())
		{
			BuffComponent.AddBuff(1101006002L, new AddBuffParam
			{
				InstigatorId = BuffComponent.CreatureDataId,
				Reason = "延奏重放退场技等待隐藏"
			});
		}
		GoDown(forceGoDown: false);
	}

	private void GoDown(bool forceGoDown, bool useEffect = false)
	{
		bool flag = TagComponent?.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.切人不隐藏"]) ?? false;
		bool flag2 = TagComponent?.HasTag(GameplayTagDefine.EGameplayTagId["功能.功能制作.被击硬直时间"]) ?? false;
		if (forceGoDown || (!flag && !flag2))
		{
			Log.Instance.Info((ELogModule)43, (ELogAuthor)49, "角色下场，立即隐藏", default(ReadOnlySpan<(string, object)>));
			SetTeamTag(ETeamState.UnderStage);
			if (!useEffect)
			{
				((EntityComponent)this).Entity.DisableByKey((EEntityDisableKey)1, true);
			}
			ActorComp.RestoreDefaultController();
			MoveComp?.StopAllAddMove();
			if (useEffect)
			{
				DisableRoleWithEffect();
			}
			else
			{
				EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.OnRoleGoDownFinish);
			}
			return;
		}
		AiIsStiffTagTask?.EndTask();
		AiIsStiffTagTask = null;
		AiNotHideTagTask?.EndTask();
		AiNotHideTagTask = null;
		Log.Instance.Info((ELogModule)43, (ELogAuthor)49, "角色下场，等待切人不隐藏Tag、硬直时间Tag移除再隐藏角色", default(ReadOnlySpan<(string, object)>));
		if (flag && NotHideTagTask == null)
		{
			NotHideTagTask = TagComponent.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["角色.Common.切人不隐藏"], (int tagId, bool tagExist) =>
			{
				if (!tagExist)
				{
					NotHideTagTask?.EndTask();
					NotHideTagTask = null;
					TryGoDown();
				}
			});
		}
		if (flag2 && IsStiffTagTask == null)
		{
			IsStiffTagTask = TagComponent.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["功能.功能制作.被击硬直时间"], (int tagId, bool tagExist) =>
			{
				if (!tagExist)
				{
					IsStiffTagTask?.EndTask();
					IsStiffTagTask = null;
					TryGoDown();
				}
			});
		}
		SetTeamTag(ETeamState.OnStageWithoutControl);
		ActorComp.RestoreDefaultController();
		MoveComp?.StopAllAddMove();
	}

	private void TryGoDown()
	{
		bool flag = NotHideTagTask == null && IsStiffTagTask == null;
		Log.Instance.Info((ELogModule)43, (ELogAuthor)49, "角色下场，尝试隐藏角色", new ReadOnlySpan<(string, object)>(("CanGoDown", (object)flag)));
		if (flag && SceneTeamModel.Instance.GetCurrentEntity?.Id != ((ObjectBase)((EntityComponent)this).Entity).Id)
		{
			DisableRoleWithEffect();
		}
	}

	private void GoDownWithAi(bool forceGoDown, bool useEffect = false)
	{
		bool flag = TagComponent?.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.切人不隐藏"]) ?? false;
		bool flag2 = TagComponent?.HasTag(GameplayTagDefine.EGameplayTagId["功能.功能制作.被击硬直时间"]) ?? false;
		if (forceGoDown || (!flag && !flag2))
		{
			if (!TrySetControlByAi("go down with ai"))
			{
				Log.Instance.Info((ELogModule)43, (ELogAuthor)114, "角色下场，AI接管失败，隐藏", default(ReadOnlySpan<(string, object)>));
				SetTeamTag(ETeamState.UnderStage);
				ActorComp.RestoreDefaultController();
				MoveComp?.StopAllAddMove();
				if (useEffect)
				{
					DisableRoleWithEffect();
					return;
				}
				((EntityComponent)this).Entity.DisableByKey((EEntityDisableKey)1, true);
				EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.OnRoleGoDownFinish);
			}
			else
			{
				EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.OnRoleGoDownFinishWithAi);
			}
			return;
		}
		IsStiffTagTask?.EndTask();
		IsStiffTagTask = null;
		NotHideTagTask?.EndTask();
		NotHideTagTask = null;
		Log.Instance.Info((ELogModule)43, (ELogAuthor)114, "角色下场，等待切人不隐藏Tag、硬直时间Tag移除再使用Ai接管", default(ReadOnlySpan<(string, object)>));
		if (flag && AiNotHideTagTask == null)
		{
			AiNotHideTagTask = TagComponent.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["角色.Common.切人不隐藏"], (int tagId, bool tagExist) =>
			{
				if (!tagExist)
				{
					AiNotHideTagTask?.EndTask();
					AiNotHideTagTask = null;
					TryGoDownWithAi();
				}
			});
		}
		if (flag2 && AiIsStiffTagTask == null)
		{
			AiIsStiffTagTask = TagComponent.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["功能.功能制作.被击硬直时间"], (int tagId, bool tagExist) =>
			{
				if (!tagExist)
				{
					AiIsStiffTagTask?.EndTask();
					AiIsStiffTagTask = null;
					TryGoDownWithAi();
				}
			});
		}
		SetTeamTag(ETeamState.OnStageWithAi);
		ActorComp.RestoreDefaultController();
		MoveComp?.StopAllAddMove();
	}

	private void TryGoDownWithAi()
	{
		bool flag = AiNotHideTagTask == null && AiIsStiffTagTask == null;
		Log.Instance.Info((ELogModule)43, (ELogAuthor)114, "角色下场，尝试ai接管角色", new ReadOnlySpan<(string, object)>(("CanGoDown", (object)flag)));
		if (!flag)
		{
			return;
		}
		if (TrySetControlByAi("go down with ai"))
		{
			EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.OnRoleGoDownFinishWithAi);
			return;
		}
		Log.Instance.Warn((ELogModule)43, (ELogAuthor)114, "角色下场，AI接管失败，隐藏", new ReadOnlySpan<(string, object)>(("CanGoDown", (object)flag)));
		if (SceneTeamModel.Instance.GetCurrentEntity?.Id != ((ObjectBase)((EntityComponent)this).Entity).Id)
		{
			DisableRoleWithEffect();
		}
	}

	public void InterruptDisableWithEffect()
	{
		if (WaitQuitEffectTimer != null)
		{
			TimerSystem.Instance.Remove(WaitQuitEffectTimer);
			WaitQuitEffectTimer = null;
		}
		int quitEffectHandle = QuitEffectHandle;
		if (quitEffectHandle != 0)
		{
			ActorComp.Actor.CharRenderingComponent.RemoveMaterialControllerData(quitEffectHandle);
			QuitEffectHandle = 0;
		}
	}

	public void DisableRoleWithEffect()
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Expected Obj, but got Unknown
		BaseTagComponent? tagComponent = TagComponent;
		if (tagComponent != null && tagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.禁用下场特效"]))
		{
			DisableRoleWithoutEffect();
			return;
		}
		if (!((EntityComponent)this).Entity.Active)
		{
			DisableRoleWithoutEffect();
			return;
		}
		if (WaitQuitEffectTimer != null)
		{
			Log.Instance.Info((ELogModule)43, (ELogAuthor)49, "角色下场，正在播放特效等待隐藏", default(ReadOnlySpan<(string, object)>));
			return;
		}
		Log.Instance.Info((ELogModule)43, (ELogAuthor)49, "角色下场，播放特效后再隐藏", default(ReadOnlySpan<(string, object)>));
		if (GoDownMaterial != null)
		{
			QuitEffectHandle = ActorComp.Actor.CharRenderingComponent.AddMaterialControllerData((UObject?)(object)GoDownMaterial);
		}
		WaitQuitEffectTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			WaitQuitEffectTimer = null;
			DisableRole();
		}), 300f, (Stat)null, (string)null, true, CharacterModel.Instance.InverseSelfCenteredTimeDilation);
		if (GameModeModel.Instance.IsMulti)
		{
			SceneTeamController.Instance.RoleGoDownPush(((EntityComponent)this).Entity);
		}
	}

	public void DisableRoleWithoutEffect()
	{
		Log.Instance.Info((ELogModule)43, (ELogAuthor)49, "角色下场，立刻隐藏", default(ReadOnlySpan<(string, object)>));
		if (WaitQuitEffectTimer != null)
		{
			TimerSystem.Instance.Remove(WaitQuitEffectTimer);
			WaitQuitEffectTimer = null;
		}
		DisableRole();
		if (GameModeModel.Instance.IsMulti)
		{
			SceneTeamController.Instance.RoleGoDownPush(((EntityComponent)this).Entity);
		}
	}

	private void DisableRole()
	{
		int quitEffectHandle = QuitEffectHandle;
		if (quitEffectHandle != 0)
		{
			ActorComp.Actor.CharRenderingComponent.RemoveMaterialControllerData(quitEffectHandle);
			QuitEffectHandle = 0;
		}
		SkillComp.StopAllSkills("RoleTeamComponent.DisableRole");
		UpdateStealthTag(onStageWithoutControl: false);
		SetTeamTag(ETeamState.UnderStage);
		CharacterMoveComponent? moveComp = MoveComp;
		if (moveComp != null)
		{
			UCharacterMovementComponent? characterMovement = moveComp.CharacterMovement;
			if (characterMovement != null)
			{
				characterMovement.SetDefaultMovementMode();
			}
		}
		((EntityComponent)this).Entity.DisableByKey((EEntityDisableKey)1, true);
		EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.OnRoleGoDownFinish);
	}

	public void CommitChangeRoleCoolDown(double coolDown)
	{
		double num = coolDown * 1000.0;
		ChangeRoleCdEndTime = num + Time.Instance.PlayerWorldTime;
		EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.OnChangeRoleCoolDownChanged, coolDown);
	}

	public bool IsChangeRoleCoolDown()
	{
		if (GetChangeRoleCoolDown() > 0.0)
		{
			return true;
		}
		ChangeRoleCdEndTime = -1.0;
		return false;
	}

	public double GetChangeRoleCoolDown()
	{
		if (!(ChangeRoleCdEndTime > 0.0))
		{
			return -1.0;
		}
		return ChangeRoleCdEndTime - Time.Instance.PlayerWorldTime;
	}

	public void SetTeamTag(ETeamState state)
	{
		TeamState = state;
		if (((EntityComponent)this).Entity.IsInit)
		{
			RefreshTeamTag();
		}
		if (state == ETeamState.OnStageWithAi)
		{
			CameraModel.Instance.MainModel.FightCamera?.LogicComponent?.CameraCollision?.RemoveAiControlCharacterFromIgnoreList(ActorComp.Actor);
		}
	}

	private void RefreshTeamTag()
	{
		if (!TeamState.HasValue)
		{
			return;
		}
		ETeamState? teamState = TeamState;
		if (!teamState.HasValue)
		{
			return;
		}
		switch (teamState.GetValueOrDefault())
		{
		case ETeamState.OnStage:
			TagComponent.AddTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.前台"]);
			UpdateStealthTag(onStageWithoutControl: false);
			if (TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.后台"]))
			{
				TagComponent.RemoveTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.后台"]);
			}
			if (TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.前台不受控制"]))
			{
				TagComponent.RemoveTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.前台不受控制"]);
			}
			if (TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.前台Ai控制"]))
			{
				TagComponent.RemoveTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.前台Ai控制"]);
			}
			break;
		case ETeamState.OnStageWithoutControl:
			TagComponent.AddTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.前台不受控制"]);
			UpdateStealthTag(onStageWithoutControl: true);
			if (TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.后台"]))
			{
				TagComponent.RemoveTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.后台"]);
			}
			if (TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.前台"]))
			{
				TagComponent.RemoveTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.前台"]);
			}
			if (TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.前台Ai控制"]))
			{
				TagComponent.RemoveTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.前台Ai控制"]);
			}
			break;
		case ETeamState.UnderStage:
			if (ActorComp.IsAutonomousProxy)
			{
				TagComponent.AddTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.后台"]);
			}
			if (TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.前台"]))
			{
				TagComponent.RemoveTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.前台"]);
			}
			if (TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.前台不受控制"]))
			{
				TagComponent.RemoveTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.前台不受控制"]);
			}
			if (TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.前台Ai控制"]))
			{
				TagComponent.RemoveTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.前台Ai控制"]);
			}
			ClearWhenGoDown();
			break;
		case ETeamState.OnStageWithAi:
			if (ActorComp.IsAutonomousProxy)
			{
				TagComponent.AddTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.前台Ai控制"]);
			}
			UpdateStealthTag(onStageWithoutControl: false);
			if (TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.后台"]))
			{
				TagComponent.RemoveTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.后台"]);
			}
			if (TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.前台"]))
			{
				TagComponent.RemoveTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.前台"]);
			}
			if (TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.前台不受控制"]))
			{
				TagComponent.RemoveTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.前台不受控制"]);
			}
			break;
		}
	}

	public ETeamState? GetTeamState()
	{
		return TeamState;
	}

	private void UpdateStealthTag(bool onStageWithoutControl)
	{
		if (onStageWithoutControl)
		{
			TagComponent?.AddTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.不被敌方子弹命中.前台不受控制"]);
		}
		else
		{
			TagComponent?.RemoveTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.不被敌方子弹命中.前台不受控制"]);
		}
	}

	public void OutOfControl()
	{
		SetTeamTag(ETeamState.OnStageWithoutControl);
		if (!((EntityComponent)this).Entity.IsInit)
		{
			DelayOutOfControl = true;
		}
		else
		{
			ExecuteOutOfControl();
		}
	}

	private void ExecuteOutOfControl()
	{
		SkillComp.StopAllSkills("RoleTeamComponent.OutOfControl");
		InputComp?.ClearMoveVectorCache();
		InputComp?.SetActive(value: false);
		ActorComp.ClearInput();
		MoveComp?.StopMove(isStop: true, "RoleTeamComponent.ExecuteOutOfControl");
		ActorComp.RestoreDefaultController();
		MoveComp?.StopAllAddMove();
	}

	public static void OnSimulateChangeRole(EntityHandle lastEntityHandle, EntityHandle newEntityHandle, bool onStageWithoutControl, Vector? location = null, Rotator? rotation = null)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		Entity entity = (Entity)(object)lastEntityHandle.Entity;
		Entity entity2 = (Entity)(object)newEntityHandle.Entity;
		if (entity2 == null || entity == null)
		{
			return;
		}
		entity2.GetComponent<RoleTeamComponent>().SimulateGoBattle();
		bool flag = location != null && rotation != null;
		if (entity2.IsInit)
		{
			CharacterActorComponent component = entity2.GetComponent<CharacterActorComponent>();
			if (flag)
			{
				component.SetActorLocationAndRotation(location.ToUeVector(false), rotation.ToUeRotator(), "SwitchRoleNotify");
			}
			else
			{
				component.SetActorTransform(entity.GetComponent<CharacterActorComponent>().ActorTransform, "SwitchRoleNotify", sweep: false);
				if (entity.GetComponent<BaseTagComponent>().HasAnyTag((IEnumerable<int>)SceneTeamDefine.needFixLocationTagList))
				{
					component.FixSwitchLocation("模拟端换人地面修正", showLog: true, ignoreHalfHeight: true);
				}
			}
			component.SetInputFacing(OneOf<IVector, FVector>.op_Implicit((IVector)(object)component.ActorForwardProxy));
		}
		UObject mainAnimInstance = (UObject)(object)entity2.GetComponent<CharacterAnimationComponent>().MainAnimInstance;
		UObject mainAnimInstance2 = (UObject)(object)entity.GetComponent<CharacterAnimationComponent>().MainAnimInstance;
		if (UKuroStaticLibrary.IsObjectClassByName(mainAnimInstance, CharacterNameDefines.Instance.ABP_BASEROLE) && UKuroStaticLibrary.IsObjectClassByName(mainAnimInstance2, CharacterNameDefines.Instance.ABP_BASEROLE))
		{
			((ABP_BaseRole_C)(object)mainAnimInstance).替换角色时同步动作数据((ABP_BaseRole_C)(object)mainAnimInstance2);
		}
		if (!flag)
		{
			CharacterMovementSyncComponent component2 = entity2.GetComponent<CharacterMovementSyncComponent>();
			CharacterMovementSyncComponent component3 = entity.GetComponent<CharacterMovementSyncComponent>();
			component2.CloneMoveSampleInfos(component3);
		}
		if (!onStageWithoutControl)
		{
			entity.GetComponent<RoleTeamComponent>().SimulateGoDown(onStageWithoutControl: false);
		}
	}

	public void SimulateGoBattle()
	{
		InterruptDisableWithEffect();
		((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>().SetVisible(visible: true);
		((EntityComponent)this).Entity.EnableByKey((EEntityDisableKey)1, true);
	}

	public void SimulateGoDown(bool onStageWithoutControl)
	{
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Expected Obj, but got Unknown
		if (onStageWithoutControl)
		{
			BaseTagComponent? tagComponent = TagComponent;
			if ((tagComponent == null || !tagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.禁用下场特效"])) && ((EntityComponent)this).Entity.Active)
			{
				if (WaitQuitEffectTimer != null)
				{
					Log.Instance.Info((ELogModule)43, (ELogAuthor)49, "模拟端角色下场，正在播放特效等待隐藏", default(ReadOnlySpan<(string, object)>));
					return;
				}
				Log.Instance.Info((ELogModule)43, (ELogAuthor)49, "模拟端角色下场，播放特效后再隐藏", default(ReadOnlySpan<(string, object)>));
				if (GoDownMaterial != null)
				{
					QuitEffectHandle = (ActorComp?.Actor?.CharRenderingComponent?.AddMaterialControllerData((UObject?)(object)GoDownMaterial)).GetValueOrDefault();
				}
				WaitQuitEffectTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
				{
					WaitQuitEffectTimer = null;
					SimulateDisableRole();
				}), 300f, (Stat)null, (string)null, true, CharacterModel.Instance.InverseSelfCenteredTimeDilation);
				return;
			}
		}
		SimulateDisableRole();
	}

	private void SimulateDisableRole()
	{
		((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>()?.SetVisible(visible: false);
		((EntityComponent)this).Entity.DisableByKey((EEntityDisableKey)1, true);
		EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.OnOtherRoleGoDownFinish);
	}

	public void ClearMovePlatformAttach()
	{
		DriveVehicleComp.IsAttachToMoveSceneItem = false;
		MoveComp.NeedRootMotionWhenAttached = false;
		MoveComp.CharacterMovement.bKuroStopUpdateBasedMovement = false;
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp != null)
		{
			AActor? owner = actorComp.Owner;
			if (owner != null)
			{
				owner.K2_DetachFromActor((EDetachmentRule)1, (EDetachmentRule)1, (EDetachmentRule)1);
			}
		}
		MovementSyncComp?.ClearBasePlatform();
	}

	public bool IsOutOfRangeDisabled()
	{
		return ((EntityComponent)this).Entity.HasDisableKey((EEntityDisableKey)12);
	}

	public void DisableByOutOfRange()
	{
		if (!IsOutOfRangeDisabled())
		{
			SkillComp?.StopAllSkills("RoleTeamComponent.DisableByOutOfRange");
			((EntityComponent)this).Entity.DisableByKey((EEntityDisableKey)12, true);
		}
	}

	public void EnableByOutOfRange()
	{
		if (IsOutOfRangeDisabled())
		{
			((EntityComponent)this).Entity.EnableByKey((EEntityDisableKey)12, true);
		}
	}

	public void ForceGoDownFromAiWithoutEffect(string reason)
	{
		ForceGoDownFromAi(reason, needEffect: false);
	}

	public void ForceGoDownFromAi(string reason, bool needEffect)
	{
		if (TeamState != ETeamState.OnStageWithAi)
		{
			return;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("Entity", ((ObjectBase)((EntityComponent)this).Entity).Id);
		buffer[1] = ("Reason", reason);
		buffer[2] = ("NeedEffect", needEffect);
		instance.Info((ELogModule)43, (ELogAuthor)114, "前台Ai接管角色强制下场", (ReadOnlySpan<(string, object)>)buffer);
		EnableByOutOfRange();
		ClearWaiters();
		InterruptDisableWithEffect();
		ShouldRestoreMoveState = false;
		ManipulateInteractComp?.ClearTarget();
		ClearMovePlatformAttach();
		SkillComp?.StopAllSkills("RoleTeamComponent.ForceGoDownFromAi");
		UpdateStealthTag(onStageWithoutControl: false);
		SetTeamTag(ETeamState.UnderStage);
		ActorComp.RestoreDefaultController();
		MoveComp?.StopAllAddMove();
		CharacterMoveComponent? moveComp = MoveComp;
		if (moveComp != null)
		{
			UCharacterMovementComponent? characterMovement = moveComp.CharacterMovement;
			if (characterMovement != null)
			{
				characterMovement.SetDefaultMovementMode();
			}
		}
		if (needEffect)
		{
			DisableRoleWithEffect();
			return;
		}
		((EntityComponent)this).Entity.DisableByKey((EEntityDisableKey)1, true);
		EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.OnRoleGoDownFinish);
	}

	public bool TryRestoreAiPossessAfterOnline()
	{
		if (!ActorComp.IsAutonomousProxy)
		{
			return false;
		}
		if (SceneTeamModel.Instance.GetCurrentTeamItem?.EntityHandle?.Id == ((ObjectBase)((EntityComponent)this).Entity).Id)
		{
			return false;
		}
		ETeamState? teamState = GetTeamState();
		if (teamState != ETeamState.UnderStage && teamState != ETeamState.OnStageWithoutControl)
		{
			return false;
		}
		BaseTagComponent? tagComponent = TagComponent;
		if (tagComponent != null && tagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.入队Ai接管"]))
		{
			BaseTagComponent? tagComponent2 = TagComponent;
			if (tagComponent2 != null && tagComponent2.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.Ai可接管"]))
			{
				GoBattleWithAi();
				return GetTeamState() == ETeamState.OnStageWithAi;
			}
		}
		return false;
	}

	protected bool ShouldAiPossessWhenGoDown()
	{
		if (SceneTeamController.Instance.IsAiPossessDisabledByOnline())
		{
			return false;
		}
		return TagComponent?.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.切人Ai接管"]) ?? false;
	}

	protected bool ShouldAiPossessWhenActive()
	{
		if (SceneTeamModel.Instance.GetCurrentTeamItem?.EntityHandle?.Id == ((ObjectBase)((EntityComponent)this).Entity).Id)
		{
			return false;
		}
		BaseTagComponent? tagComponent = TagComponent;
		if (tagComponent == null || !tagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.入队Ai接管"]))
		{
			return false;
		}
		return CanPossessedByAi();
	}

	protected bool CanPossessedByAi()
	{
		if (!ActorComp.IsAutonomousProxy)
		{
			return false;
		}
		if (SceneTeamController.Instance.IsAiPossessDisabledByOnline())
		{
			return false;
		}
		BaseDeathComponent component = ((EntityComponent)this).Entity.GetComponent<BaseDeathComponent>();
		if (component == null || component.IsDead())
		{
			return false;
		}
		CharacterAiComponent component2 = ((EntityComponent)this).Entity.GetComponent<CharacterAiComponent>();
		if (component2 == null)
		{
			return false;
		}
		if (TagComponent?.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.Ai可接管"]) != true)
		{
			return false;
		}
		return component2.HasAiConfig();
	}

	private void ClearOutGameRoleTags()
	{
		int[] outGameRoleTags = CharacterUnifiedStateComponent.outGameRoleTags;
		foreach (int value in outGameRoleTags)
		{
			TagComponent.RemoveTag(value);
		}
	}

	public bool TrySetControlByAi(string reason, bool sync = false)
	{
		CharacterAiComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterAiComponent>();
		if (component == null)
		{
			return false;
		}
		if (component.IsActorUnderControl() && TeamState == ETeamState.OnStageWithAi)
		{
			return true;
		}
		if (!CanPossessedByAi())
		{
			return false;
		}
		CacheSpecialMoveMode();
		ClearWaiters();
		InterruptDisableWithEffect();
		ClearOutGameRoleTags();
		SetTeamTag(ETeamState.OnStageWithAi);
		long creatureDataId = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>().GetCreatureDataId();
		EntityHandle entity = CreatureModel.Instance.GetEntity(creatureDataId);
		if (entity == null)
		{
			return false;
		}
		bool flag = CharacterUtils.SetEntityPossessedByAi(entity, reason);
		if (flag)
		{
			RestoreSpecialMoveState();
			((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>().SetVisible(visible: true);
			((EntityComponent)this).Entity.EnableByKey((EEntityDisableKey)1, true);
			if (GameModeModel.Instance.IsMulti & sync)
			{
				SceneTeamController.Instance.AiTakeControlPush(((EntityComponent)this).Entity);
				return flag;
			}
		}
		else
		{
			ShouldRestoreMoveState = false;
		}
		return flag;
	}

	public void ClearWhenGoDown()
	{
		int[] tagsShouldClearWhenGoDown = TagsShouldClearWhenGoDown;
		foreach (int num in tagsShouldClearWhenGoDown)
		{
			BaseTagComponent? tagComponent = TagComponent;
			if (tagComponent != null && tagComponent.HasTag(num))
			{
				TagComponent.RemoveTag(num);
			}
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		//IL_052c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0531: Unknown result type (might be due to invalid IL or missing references)
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		RoleTeamComponent roleTeamComponent = (RoleTeamComponent)(object)componentTemplate;
		if (roleTeamComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (roleTeamComponent.BuffComponent == null)
		{
			BuffComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BuffComponent), "BuffComponent"))
		{
			return false;
		}
		if (roleTeamComponent.TagComponent == null)
		{
			TagComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComponent), "TagComponent"))
		{
			return false;
		}
		if (roleTeamComponent.StateComp == null)
		{
			StateComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)StateComp), "StateComp"))
		{
			return false;
		}
		if (roleTeamComponent.FloatingComp == null)
		{
			FloatingComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)FloatingComp), "FloatingComp"))
		{
			return false;
		}
		if (roleTeamComponent.InheritComp == null)
		{
			InheritComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)InheritComp), "InheritComp"))
		{
			return false;
		}
		if (roleTeamComponent.SkillComp == null)
		{
			SkillComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SkillComp), "SkillComp"))
		{
			return false;
		}
		if (roleTeamComponent.QteComp == null)
		{
			QteComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)QteComp), "QteComp"))
		{
			return false;
		}
		if (roleTeamComponent.MoveComp == null)
		{
			MoveComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveComp), "MoveComp"))
		{
			return false;
		}
		if (roleTeamComponent.InputComp == null)
		{
			InputComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)InputComp), "InputComp"))
		{
			return false;
		}
		if (roleTeamComponent.LockOnComp == null)
		{
			LockOnComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LockOnComp), "LockOnComp"))
		{
			return false;
		}
		if (roleTeamComponent.ManipulateComp == null)
		{
			ManipulateComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ManipulateComp), "ManipulateComp"))
		{
			return false;
		}
		if (roleTeamComponent.ManipulateInteractComp == null)
		{
			ManipulateInteractComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ManipulateInteractComp), "ManipulateInteractComp"))
		{
			return false;
		}
		if (roleTeamComponent.CharacterExploreComp == null)
		{
			CharacterExploreComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CharacterExploreComp), "CharacterExploreComp"))
		{
			return false;
		}
		if (roleTeamComponent.RoleSceneInteractComp == null)
		{
			RoleSceneInteractComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)RoleSceneInteractComp), "RoleSceneInteractComp"))
		{
			return false;
		}
		if (roleTeamComponent.MovementSyncComp == null)
		{
			MovementSyncComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MovementSyncComp), "MovementSyncComp"))
		{
			return false;
		}
		if (roleTeamComponent.DriveVehicleComp == null)
		{
			DriveVehicleComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DriveVehicleComp), "DriveVehicleComp"))
		{
			return false;
		}
		if (roleTeamComponent.GoBattleMaterial == null)
		{
			GoBattleMaterial = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)GoBattleMaterial), "GoBattleMaterial"))
		{
			return false;
		}
		if (roleTeamComponent.GoDownMaterial == null)
		{
			GoDownMaterial = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)GoDownMaterial), "GoDownMaterial"))
		{
			return false;
		}
		ChangeRoleCdEndTime = roleTeamComponent.ChangeRoleCdEndTime;
		TeamState = roleTeamComponent.TeamState;
		GoBattleSkill = roleTeamComponent.GoBattleSkill;
		if (roleTeamComponent.NotHideTagTask == null)
		{
			NotHideTagTask = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)NotHideTagTask), "NotHideTagTask"))
		{
			return false;
		}
		if (roleTeamComponent.IsStiffTagTask == null)
		{
			IsStiffTagTask = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)IsStiffTagTask), "IsStiffTagTask"))
		{
			return false;
		}
		if (roleTeamComponent.AiNotHideTagTask == null)
		{
			AiNotHideTagTask = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AiNotHideTagTask), "AiNotHideTagTask"))
		{
			return false;
		}
		if (roleTeamComponent.AiIsStiffTagTask == null)
		{
			AiIsStiffTagTask = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AiIsStiffTagTask), "AiIsStiffTagTask"))
		{
			return false;
		}
		if (roleTeamComponent.AiPossessTagTask == null)
		{
			AiPossessTagTask = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AiPossessTagTask), "AiPossessTagTask"))
		{
			return false;
		}
		if (roleTeamComponent.CanAiPossessTagTask == null)
		{
			CanAiPossessTagTask = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CanAiPossessTagTask), "CanAiPossessTagTask"))
		{
			return false;
		}
		QuitEffectHandle = roleTeamComponent.QuitEffectHandle;
		if (roleTeamComponent.WaitQuitEffectTimer == null)
		{
			WaitQuitEffectTimer = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)WaitQuitEffectTimer), "WaitQuitEffectTimer"))
		{
			return false;
		}
		InheritedTransform = roleTeamComponent.InheritedTransform;
		DelayOutOfControl = roleTeamComponent.DelayOutOfControl;
		if (roleTeamComponent.TempVector != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempVector), "TempVector"))
		{
			return false;
		}
		if (roleTeamComponent.TempRotator != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempRotator), "TempRotator"))
		{
			return false;
		}
		if (roleTeamComponent.TempQuat != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempQuat), "TempQuat"))
		{
			return false;
		}
		ShouldRestoreMoveState = roleTeamComponent.ShouldRestoreMoveState;
		CachedMoveMode = roleTeamComponent.CachedMoveMode;
		CachedCustomMoveMode = roleTeamComponent.CachedCustomMoveMode;
		return true;
	}
}
