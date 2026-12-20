using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol.Summon;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class LockCursorHandle : HudUnitHandleBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadLockCursorUnit_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LockCursorHandle _003C_003E4__this;

		private Awaiter<LockCursorUnit?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LockCursorHandle lockCursorHandle = _003C_003E4__this;
			try
			{
				Awaiter<LockCursorUnit> val;
				if (num != 0)
				{
					val = lockCursorHandle.NewHudUnit<LockCursorUnit>(typeof(LockCursorUnit), "UiItem_SuoDing", showAfterCreate: false).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<LockCursorUnit>, _003CLoadLockCursorUnit_003Ed__23>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				LockCursorUnit result = val.GetResult();
				if (result != null)
				{
					lockCursorHandle.IsLoading = false;
					lockCursorHandle.LockCursorUnit = result;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private static readonly FName HIT_CASE_SOCKET = new FName("HitCase");

	private readonly Vector2D ScreenPos = new Vector2D();

	private LockCursorUnit? LockCursorUnit;

	private bool IsLoading;

	private bool ReleaseGamepadLock;

	private bool HasLockCursorUnitBeforeGamepadLock;

	private int LockExecutionEntityId;

	private EntityHandle? TmpTargetEntity;

	private string? TmpTargetSocketName;

	private EntityHandle? TmpSelfEntity;

	private bool TmpIsPlayerLock;

	protected override void OnInitialize()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		base.OnInitialize();
		if (!IsLoading)
		{
			IsLoading = true;
			UniTaskExtensions.Forget(LoadLockCursorUnit());
		}
	}

	protected override void OnAddEvents()
	{
		InputDistributeController.Instance.BindAction("锁定目标", OnLockInput);
		EventSystem.Instance.Add<bool, EBehaviorType>(EEventName.OnPressOrReleaseBehaviorButton, OnPressOrReleaseBehaviorButton);
		EventSystem.Instance.Add<bool, int>(EEventName.BreakWeaknessPanelLogicVisibleChange, OnBreakWeaknessPanelLogicVisibleChange);
	}

	protected override void OnRemoveEvents()
	{
		InputDistributeController.Instance.UnBindAction("锁定目标", OnLockInput);
		EventSystem.Instance.Remove<bool, EBehaviorType>(EEventName.OnPressOrReleaseBehaviorButton, OnPressOrReleaseBehaviorButton);
		EventSystem.Instance.Remove<bool, int>(EEventName.BreakWeaknessPanelLogicVisibleChange, OnBreakWeaknessPanelLogicVisibleChange);
	}

	private void OnLockInput(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification identification)
	{
		if (Info.Instance.IsInGamepad())
		{
			if (actionType == InputDistributeDefine.EActionType.Press)
			{
				HasLockCursorUnitBeforeGamepadLock = LockCursorUnit != null;
			}
			else
			{
				ReleaseGamepadLock = true;
			}
		}
		if (LockCursorUnit == null)
		{
			return;
		}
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
		if (obj == null || !((BaseTagComponent)obj).HasTag(GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止锁定目标"]))
		{
			if (actionType == InputDistributeDefine.EActionType.Press)
			{
				ActivateUnlockTimeDown();
			}
			else
			{
				DeactivateUnlockTimeDown();
			}
		}
	}

	private void OnPressOrReleaseBehaviorButton(bool bPress, EBehaviorType behaviorType)
	{
		if (behaviorType == EBehaviorType.LockTarget)
		{
			if (bPress)
			{
				ActivateUnlockTimeDown();
			}
			else
			{
				DeactivateUnlockTimeDown();
			}
		}
	}

	private void OnBreakWeaknessPanelLogicVisibleChange(bool logicVisible, int monsterEntityId)
	{
		if (logicVisible)
		{
			LockExecutionEntityId = monsterEntityId;
		}
		else
		{
			LockExecutionEntityId = 0;
		}
	}

	protected override void OnDestroyed()
	{
		ClearTargetInfo();
		LockCursorUnit = null;
	}

	private void ActivateUnlockTimeDown()
	{
		LockCursorUnit? lockCursorUnit = LockCursorUnit;
		if (lockCursorUnit != null && lockCursorUnit.IsForceLockState())
		{
			float time = ((Entity)SceneTeamModel.Instance.GetCurrentEntity.Entity).GetComponent<CharacterInputComponent>().GetBpInputComp().UnlockLongPressTime * (float)TimeUtil.Instance.InverseMillisecond;
			LockCursorUnit.ActivateUnlockTimeDown(time);
		}
	}

	private void DeactivateUnlockTimeDown()
	{
		LockCursorUnit?.DeactivateUnlockTimeDown();
	}

	protected override void OnTick(float delta)
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		base.OnTick(delta);
		if (IsLoading)
		{
			return;
		}
		RefreshTargetInfo();
		if (ReleaseGamepadLock)
		{
			ReleaseGamepadLock = false;
			if (!HasLockCursorUnitBeforeGamepadLock && TmpTargetEntity == null && !IsAim())
			{
				BattleUiControl.Instance.ResetFocus();
			}
		}
		if (TmpTargetEntity == null || TmpTargetEntity.Id == LockExecutionEntityId)
		{
			Deactivate();
			return;
		}
		Nullable worldLocation = GetWorldLocation(TmpTargetEntity, TmpTargetSocketName);
		if (!worldLocation.HasValue)
		{
			Deactivate();
			return;
		}
		if (!HudUnitUtils.PositionUtil.ProjectWorldToScreen(worldLocation.Value, ScreenPos))
		{
			Deactivate();
			return;
		}
		Activate();
		if (LockCursorUnit != null)
		{
			LockCursorUnit.Refresh(TmpTargetEntity, TmpSelfEntity, TmpIsPlayerLock);
			LockCursorUnit.GetRootItem().SetAnchorOffset(ScreenPos.ToUeVector2D(false));
		}
		ClearTargetInfo();
	}

	private bool IsAim()
	{
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity == null || !getCurrentEntity.Valid)
		{
			return false;
		}
		return ((Entity)getCurrentEntity.Entity).GetComponent<CharacterUnifiedStateComponent>()?.DirectionState == ECharDirectionState.AimDirection;
	}

	public void Activate()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (LockCursorUnit != null)
		{
			LockCursorUnit.Activate();
		}
		else if (!IsLoading)
		{
			IsLoading = true;
			UniTaskExtensions.Forget(LoadLockCursorUnit());
		}
	}

	[AsyncStateMachine(typeof(_003CLoadLockCursorUnit_003Ed__23))]
	private UniTask LoadLockCursorUnit()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadLockCursorUnit_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadLockCursorUnit_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Deactivate()
	{
		ClearTargetInfo();
		if (LockCursorUnit != null)
		{
			LockCursorUnit.Deactivate();
		}
	}

	private void RefreshTargetInfo()
	{
		ClearTargetInfo();
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity == null || !getCurrentEntity.Valid)
		{
			return;
		}
		ShowTargetInfo targetInfo = ((Entity)getCurrentEntity.Entity).CheckGetComponent<CharacterLockOnComponent>().GetTargetInfo();
		EntityHandle? showTarget = targetInfo.ShowTarget;
		if (showTarget != null && showTarget.Valid)
		{
			TmpTargetEntity = targetInfo.ShowTarget;
			TmpTargetSocketName = targetInfo.SocketName;
			TmpSelfEntity = getCurrentEntity;
			TmpIsPlayerLock = true;
			return;
		}
		RoleDriveVehicleComponent component = ((Entity)getCurrentEntity.Entity).GetComponent<RoleDriveVehicleComponent>();
		object obj;
		if (component == null)
		{
			obj = null;
		}
		else
		{
			Entity? vehicleEntity = component.VehicleEntity;
			obj = ((vehicleEntity != null) ? vehicleEntity.GetComponent<BaseLockOnComponent>() : null);
		}
		BaseLockOnComponent baseLockOnComponent = (BaseLockOnComponent)obj;
		if (baseLockOnComponent != null)
		{
			ShowTargetInfo targetInfo2 = baseLockOnComponent.GetTargetInfo();
			EntityHandle? showTarget2 = targetInfo2.ShowTarget;
			if (showTarget2 != null && showTarget2.Valid)
			{
				TmpTargetEntity = targetInfo2.ShowTarget;
				TmpTargetSocketName = targetInfo2.SocketName;
				return;
			}
		}
		BaseTagComponent component2 = ((Entity)getCurrentEntity.Entity).GetComponent<BaseTagComponent>();
		if (component2 == null || !component2.HasTag(GameplayTagDefine.EGameplayTagId["角色.BaseRole.技能通用标识.幻象变身中"]))
		{
			return;
		}
		EntityHandle summonedEntity = PhantomUtil.GetSummonedEntity((Entity)(object)getCurrentEntity.Entity, (ESummonType)1);
		if (summonedEntity == null || !summonedEntity.Valid)
		{
			return;
		}
		CharacterLockOnComponent characterLockOnComponent = ((Entity)summonedEntity.Entity).CheckGetComponent<CharacterLockOnComponent>();
		if (characterLockOnComponent != null)
		{
			ShowTargetInfo targetInfo3 = characterLockOnComponent.GetTargetInfo();
			EntityHandle? showTarget3 = targetInfo3.ShowTarget;
			if (showTarget3 != null && showTarget3.Valid)
			{
				TmpTargetEntity = targetInfo3.ShowTarget;
				TmpTargetSocketName = targetInfo3.SocketName;
				TmpSelfEntity = summonedEntity;
			}
		}
	}

	private void ClearTargetInfo()
	{
		TmpTargetEntity = null;
		TmpTargetSocketName = null;
		TmpSelfEntity = null;
		TmpIsPlayerLock = false;
	}

	private Nullable GetWorldLocation(EntityHandle? targetEntity, string? targetSocketName)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		if (targetEntity == null || !targetEntity.Valid)
		{
			return null;
		}
		if (!(((Entity)targetEntity.Entity).GetComponent<BaseActorComponent>().Owner is TsBaseCharacter tsBaseCharacter))
		{
			return null;
		}
		USkeletalMeshComponent mesh = ((ACharacter)tsBaseCharacter).Mesh;
		FName val = HIT_CASE_SOCKET;
		if (!string.IsNullOrEmpty(targetSocketName))
		{
			Nullable dynamicFName = FNameUtil.GetDynamicFName(targetSocketName);
			if (dynamicFName.HasValue)
			{
				FName value = dynamicFName.Value;
				if (((USceneComponent)mesh).DoesSocketExist(value))
				{
					val = value;
				}
			}
		}
		else if (!((USceneComponent)mesh).DoesSocketExist(val))
		{
			val = HIT_CASE_SOCKET;
		}
		return ((USceneComponent)mesh).D_GetSocketLocation(val);
	}

	public LockCursorHandle()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
	}

	static LockCursorHandle()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
	}
}
