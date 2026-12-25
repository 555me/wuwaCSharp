using System;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.Character.Common.Component.Move.StrictSplineMove;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.SplineMoveTask;

public sealed class CharacterMontageSplineMoveTask : SplineMoveTaskBase
{
	private enum EMontageStage
	{
		Start,
		Loop,
		End
	}

	private const string Context = "CharacterMontageSplineMoveTask";

	private readonly MoveWithSpline EventParam;

	private readonly ISplineType SplineData;

	private readonly Action<bool>? Callback;

	private BaseMoveComponent MoveComp;

	private CharacterInputComponent InputComp;

	private UAnimInstance AnimInstance;

	private MontageManager MontageManager;

	private UAnimMontage? Montage;

	private bool InputDisabled;

	private EMontageStage Stage;

	private int MontageHandleId;

	private int MoveHandleId;

	private CharacterMontageSplineMoveTask(EntityHandle entityHandle, MoveWithSpline eventParam, ISplineType splineData, Action<bool>? callback)
		: base(entityHandle)
	{
		EventParam = eventParam;
		SplineData = splineData;
		Callback = callback;
	}

	public static CharacterMontageSplineMoveTask Create(EntityHandle entityHandle, MoveWithSpline eventParam, ISplineType splineData, Action<bool>? callback)
	{
		return new CharacterMontageSplineMoveTask(entityHandle, eventParam, splineData, callback);
	}

	protected override void OnStartTask()
	{
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		WorldEntity entity = EntityHandle.Entity;
		MoveComp = ((Entity)entity).GetComponent<BaseMoveComponent>();
		CharacterAnimationComponent component = ((Entity)entity).GetComponent<CharacterAnimationComponent>();
		InputComp = ((Entity)entity).GetComponent<CharacterInputComponent>();
		AnimInstance = component.MainAnimInstance;
		MontageManager = component.MontageManager;
		((Entity)entity).GetComponent<CharacterSkillComponent>()?.EndOwnerAndFollowSkills();
		if (!IsTaskRunning)
		{
			return;
		}
		MoveComp.StopMoveNew("CharacterMontageSplineMoveTask");
		if (!IsTaskRunning)
		{
			return;
		}
		((Entity)entity).GetComponent<CharacterActorComponent>().ClearInput();
		InputComp.ClearMoveVectorCache();
		InputDisabled = true;
		InputComp.SetActive(value: false, EDisableInputReason.SpecialMove);
		if (IsTaskRunning)
		{
			EventSystem.Instance.AddWithTarget(entity, EEventName.CharOnRoleDeadTargetSelf, OnDead);
			EventSystem.Instance.Add<bool>(EEventName.TeleportStart, OnTeleport);
			EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnBeforeChangeRole, OnBeforeChangeRole);
			Stage = EMontageStage.Start;
			IThreeStageSplineMoveMontage customMoveMontage = ((IPlayerSplineMoveTarget)EventParam.MoveTarget).CustomMoveMontage;
			int num = MontageManager.PlayMontage(new IPlayMontageParam
			{
				MontagePath = customMoveMontage.MontagePath,
				InSectionToStartMontageAt = CharacterNameDefines.Instance.START_SECTION,
				IsLoop = true,
				OnStartCallback = (int handleId, EPerformGroup _) =>
				{
					MontageHandleId = handleId;
				},
				OnPlayCallback = OnMontagePlayed,
				OnEndCallback = OnMontageEnded
			});
			if (num <= 0 && IsTaskRunning)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("EntityId", EntityHandle.Id);
				buffer[1] = ("SplineId", EventParam.SplineEntityId);
				buffer[2] = ("MontagePath", customMoveMontage.MontagePath);
				buffer[3] = ("HandleId", num);
				instance.Error((ELogModule)122, (ELogAuthor)43, "[CharacterMontageSplineMoveTask] 蒙太奇播放请求失败", (ReadOnlySpan<(string, object)>)buffer);
				EndTask(success: false);
			}
		}
	}

	private void OnMontagePlayed(UAnimMontage? montage)
	{
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		if (IsTaskRunning)
		{
			if (montage == null)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("EntityId", EntityHandle.Id);
				buffer[1] = ("SplineId", EventParam.SplineEntityId);
				instance.Error((ELogModule)122, (ELogAuthor)43, "样条移动蒙太奇加载或播放失败", (ReadOnlySpan<(string, object)>)buffer);
				EndTask(success: false);
			}
			else if (!CheckMontageSections(montage))
			{
				EndTask(success: false);
			}
			else
			{
				Montage = montage;
				AnimInstance.Montage_SetNextSection(CharacterNameDefines.Instance.START_SECTION, CharacterNameDefines.Instance.LOOP_SECTION, montage);
				AnimInstance.Montage_SetNextSection(CharacterNameDefines.Instance.END_SECTION, CharacterNameDefines.Instance.NULL_SECTION, montage);
			}
		}
	}

	private bool CheckMontageSections(UAnimMontage montage)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		TArray<FCompositeSection> compositeSections = montage.CompositeSections;
		for (int i = 0; i < compositeSections.Num(); i++)
		{
			FName sectionName = compositeSections.Get(i).SectionName;
			flag |= sectionName.Equals(CharacterNameDefines.Instance.START_SECTION);
			flag2 |= sectionName.Equals(CharacterNameDefines.Instance.LOOP_SECTION);
			flag3 |= sectionName.Equals(CharacterNameDefines.Instance.END_SECTION);
			if (flag & flag2 & flag3)
			{
				return true;
			}
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray6<(string, object)> buffer = default;
		buffer[0] = ("EntityId", EntityHandle.Id);
		buffer[1] = ("SplineId", EventParam.SplineEntityId);
		buffer[2] = ("Montage", montage);
		buffer[3] = ("HasStart", flag);
		buffer[4] = ("HasLoop", flag2);
		buffer[5] = ("HasEnd", flag3);
		instance.Error((ELogModule)122, (ELogAuthor)43, "[CharacterMontageSplineMoveTask] 蒙太奇缺少 Start、Loop 或 End 片段", (ReadOnlySpan<(string, object)>)buffer);
		return false;
	}

	protected override void OnTickTask(double delta)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		FName val;
		if (Stage == EMontageStage.Start && Montage != null)
		{
			val = AnimInstance.Montage_GetCurrentSection(Montage);
			if (val.Equals(CharacterNameDefines.Instance.LOOP_SECTION))
			{
				Stage = EMontageStage.Loop;
				StartStrictSplineMove();
				return;
			}
		}
		if (Stage == EMontageStage.Loop && MoveComp.MoveController.GetCurrentMoveHandleId() != MoveHandleId)
		{
			EndTask(success: false);
		}
		else if (Stage == EMontageStage.Loop && MoveHandleId > 0 && Montage != null && MontageHandleId > 0 && MontageManager.IsMontagePlaying(MontageHandleId))
		{
			val = AnimInstance.Montage_GetCurrentSection(Montage);
			if (val.Equals(CharacterNameDefines.Instance.END_SECTION))
			{
				AnimInstance.Montage_JumpToSection(CharacterNameDefines.Instance.LOOP_SECTION, Montage);
			}
		}
	}

	private void StartStrictSplineMove()
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Invalid comparison between Unknown and I4
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Invalid comparison between Unknown and I4
		ISplineType splineData = SplineData;
		IPatrolSpline val = (IPatrolSpline)(object)((splineData is IPatrolSpline) ? splineData : null);
		MoveToLocationController moveController = MoveComp.MoveController;
		StrictSplineMoveConfig strictSplineMoveConfig = new StrictSplineMoveConfig();
		strictSplineMoveConfig.SplineId = EventParam.SplineEntityId;
		strictSplineMoveConfig.Direction = EStrictSplineMoveDirection.Forward;
		strictSplineMoveConfig.EntryMode = ((EventParam.IsForceToFirstPoint == true) ? EStrictSplineEntryMode.TeleportToStart : EStrictSplineEntryMode.SmoothEnter);
		strictSplineMoveConfig.IsFly = EventParam.IsFollowStrictly ?? (((val != null) ? val.IsFloating : ((bool?)null)) == true);
		StrictSplineMoveConfig strictSplineMoveConfig2 = strictSplineMoveConfig;
		Nullable moveState = EventParam.MoveState;
		if (!moveState.HasValue)
		{
			goto IL_00e0;
		}
		EMoveSpeed valueOrDefault = moveState.GetValueOrDefault();
		ECharMoveState? moveState2;
		if ((int)valueOrDefault != 1)
		{
			if ((int)valueOrDefault != 2)
			{
				goto IL_00e0;
			}
			moveState2 = ECharMoveState.Run;
		}
		else
		{
			moveState2 = ECharMoveState.Walk;
		}
		goto IL_00ec;
		IL_00ec:
		strictSplineMoveConfig2.MoveState = moveState2;
		strictSplineMoveConfig.DontStopMontage = true;
		strictSplineMoveConfig.Callback = OnStrictSplineMoveEnded;
		int num = moveController.StrictSplineMove(strictSplineMoveConfig, "CharacterMontageSplineMoveTask");
		if (!IsTaskRunning)
		{
			if (num > 0)
			{
				MoveComp.StopMoveByHandleId(num, "CharacterMontageSplineMoveTask");
			}
		}
		else if (num == 0)
		{
			EndTask(success: false);
		}
		else if (Stage == EMontageStage.Loop)
		{
			MoveHandleId = num;
		}
		return;
		IL_00e0:
		moveState2 = null;
		goto IL_00ec;
	}

	private void OnStrictSplineMoveEnded(ELevelEventState result)
	{
		if (IsTaskRunning)
		{
			MoveHandleId = 0;
			if (result != ELevelEventState.Success)
			{
				EndTask(success: false);
				return;
			}
			Stage = EMontageStage.End;
			MontageManager.StopMontage(new IStopMontageParam
			{
				HandleId = MontageHandleId,
				Method = EStopMethod.BlendToEndSection
			});
		}
	}

	private void OnMontageEnded(UAnimMontage? montage, bool interrupted)
	{
		MontageHandleId = 0;
		if (IsTaskRunning)
		{
			EndTask(!interrupted && Stage == EMontageStage.End);
		}
	}

	protected override void OnEndTask(bool success)
	{
		EventSystem.Instance.RemoveWithTarget(EntityHandle.Entity, EEventName.CharOnRoleDeadTargetSelf, OnDead);
		EventSystem.Instance.Remove<bool>(EEventName.TeleportStart, OnTeleport);
		EventSystem.Instance.Remove<EntityHandle, EntityHandle>(EEventName.OnBeforeChangeRole, OnBeforeChangeRole);
		if (MontageHandleId > 0)
		{
			MontageManager.ClearCallback(MontageHandleId);
			MontageManager.StopMontage(new IStopMontageParam
			{
				HandleId = MontageHandleId,
				Method = EStopMethod.BlendOut,
				ImmediatelyCallback = true
			});
			MontageHandleId = 0;
		}
		if (MoveHandleId > 0)
		{
			MoveComp.StopMoveByHandleId(MoveHandleId, "CharacterMontageSplineMoveTask");
			MoveHandleId = 0;
		}
		if (InputDisabled)
		{
			InputDisabled = false;
			InputComp.ClearMoveVectorCache();
			InputComp.SetActive(value: true, EDisableInputReason.SpecialMove);
		}
		Callback?.Invoke(success);
	}

	private void OnDead()
	{
		EndTask(success: false);
	}

	private void OnTeleport(bool _)
	{
		EndTask(success: false);
	}

	private void OnBeforeChangeRole(EntityHandle next, EntityHandle? previous)
	{
		if (previous?.Id == EntityHandle.Id && next.Id != EntityHandle.Id)
		{
			EndTask(success: false);
		}
	}
}
