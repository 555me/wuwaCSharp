using System;
using System.Collections.Generic;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.MotorParkour;
using CSharpScript.Game.Module.SkillButtonUi;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi;

public class BattleUiMotorcycleData
{
	[StaticVariableRuleIgnore]
	private static readonly EBattleUiChild[] PadHideChildren = new EBattleUiChild[2]
	{
		EBattleUiChild.SkillButton,
		EBattleUiChild.Joystick
	};

	[StaticVariableRuleIgnore]
	private static readonly EBattleUiChild[] PadHideChildrenInRoundJoystick = new EBattleUiChild[2]
	{
		EBattleUiChild.SkillButton,
		EBattleUiChild.MotorcycleMobileJoystick
	};

	[StaticVariableRuleIgnore]
	private static readonly int[] NitrogenTagIds = new int[3]
	{
		GameplayTagDefine.EGameplayTagId["载具.摩托.移动.冲刺.玩家输入"],
		GameplayTagDefine.EGameplayTagId["载具.摩托.移动.冲刺.路网自动"],
		GameplayTagDefine.EGameplayTagId["载具.摩托.移动.翱翔冲刺.玩家输入"]
	};

	[StaticVariableRuleIgnore]
	private static readonly int ParkourTagId = GameplayTagDefine.EGameplayTagId["载具.摩托.移动.高速行驶"];

	[StaticVariableRuleIgnore]
	private static readonly int FirstPersonTagId = GameplayTagDefine.EGameplayTagId["载具.摩托.第一人称"];

	[StaticVariableRuleIgnore]
	private static readonly int HideHudTag = GameplayTagDefine.EGameplayTagId["载具.摩托.功能开关.禁用HUD界面"];

	[StaticVariableRuleIgnore]
	private static readonly Stat NextTickStat = Stat.Create("BattleUiMotorcycleDataNextTick", "", "");

	private bool IsDrivingInternal;

	public bool LastDriving;

	private TimerHandle? NextTickTimerId;

	private EOperationType CurOperationType;

	private bool IsShowBulletJumpLeftClickInternal = true;

	private bool IsDynamicJoystick;

	private bool IsRoundJoystick;

	private bool IsRoundJoystickButtonLayout;

	public bool IsPressJoyStick;

	private EntityHandle? CurRoleEntityHandle;

	public int MotorcycleEntityId;

	private int LastMotorcycleEntityId;

	public EntityHandle? MotorcycleEntityHandle;

	public BaseTagComponent? MotorcycleTagComponent;

	private readonly List<ITagTask> MotorcycleTagTaskList = new List<ITagTask>();

	private bool HasNitrogenTag;

	private bool HasParkourTag;

	private bool HasFirstPersonTag;

	private bool HasHideHudTag;

	private bool InMotorParkourDungeon;

	private bool AutoAcceleratorSettingInternal;

	private bool AutoNitrogenSettingInternal;

	private bool DriftAcceleratorSettingInternal;

	private readonly HashSet<string> HideHudReasonSet = new HashSet<string>();

	public EMotorcycleHudColorState HudColorState;

	public bool IsNeedCacheUi;

	public bool DebugLog;

	public bool IsDriving
	{
		get
		{
			return IsDrivingInternal;
		}
		set
		{
			if (IsDrivingInternal != value)
			{
				IsDrivingInternal = value;
				EnableNextTick();
			}
		}
	}

	public bool IsShowBulletJumpLeftClick
	{
		get
		{
			return IsShowBulletJumpLeftClickInternal;
		}
		set
		{
			if (IsShowBulletJumpLeftClickInternal != value)
			{
				IsShowBulletJumpLeftClickInternal = value;
				EventSystem.Instance.Emit(EEventName.BattleUiMotorcycleBulletJumpChanged);
			}
		}
	}

	public bool AutoAcceleratorSettingEnable
	{
		get
		{
			return AutoAcceleratorSettingInternal;
		}
		set
		{
			if (AutoAcceleratorSettingInternal != value)
			{
				AutoAcceleratorSettingInternal = value;
				EventSystem.Instance.Emit(EEventName.MotorcycleAutoAcceleratorSettingChanged, value);
			}
		}
	}

	public bool AutoNitrogenSettingEnable
	{
		get
		{
			return AutoNitrogenSettingInternal;
		}
		set
		{
			if (AutoNitrogenSettingInternal != value)
			{
				AutoNitrogenSettingInternal = value;
				EventSystem.Instance.Emit(EEventName.MotorcycleAutoNitrogenSettingChanged, value);
			}
		}
	}

	public bool DriftAcceleratorSettingEnable
	{
		get
		{
			return DriftAcceleratorSettingInternal;
		}
		set
		{
			if (DriftAcceleratorSettingInternal != value)
			{
				DriftAcceleratorSettingInternal = value;
				EventSystem.Instance.Emit(EEventName.MotorcycleDriftAcceleratorSettingChanged, value);
			}
		}
	}

	public bool IsMotorSoaring { get; set; }

	public void Init()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		CurOperationType = Info.Instance.OperationType;
	}

	public void Clear()
	{
		if (IsDriving)
		{
			OnLeaveVehicle();
		}
		HideHudReasonSet.Clear();
		ClearNextTick();
		IsMotorSoaring = false;
	}

	private void EnableNextTick()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected Obj, but got Unknown
		if (NextTickTimerId == null)
		{
			NextTickTimerId = TimerSystem.Instance.Next((TTimerAction)NextTick, NextTickStat, (string)null);
		}
	}

	private void ClearNextTick()
	{
		if (NextTickTimerId != null)
		{
			if (TimerSystem.Instance.Has(NextTickTimerId))
			{
				TimerSystem.Instance.Remove(NextTickTimerId);
			}
			NextTickTimerId = null;
		}
	}

	private void NextTick(float delta)
	{
		NextTickTimerId = null;
		if (LastDriving != IsDriving)
		{
			LastDriving = IsDriving;
			LastMotorcycleEntityId = MotorcycleEntityId;
			RefreshChildVisible(!IsDriving);
			SkillButtonUiModel.Instance.ChangeGamepadData(IsDriving ? ESkillButtonGamepadDataType.Motorcycle : ESkillButtonGamepadDataType.Normal);
			SkillButtonUiModel.Instance.RefreshVisibleByBehaviorType(EBehaviorType.Aim);
			EventSystem.Instance.Emit(EEventName.BattleUiMotorcycleStateChanged, IsDrivingInternal);
			EventSystem.Instance.Emit(EEventName.RefreshInputData, "驾驶摩托车状态改变", (int?)0);
		}
		else if (LastMotorcycleEntityId != MotorcycleEntityId)
		{
			LastMotorcycleEntityId = MotorcycleEntityId;
			SkillButtonUiModel.Instance.RefreshVisibleByBehaviorType(EBehaviorType.Aim);
			EventSystem.Instance.Emit(EEventName.BattleUiMotorcycleStateChanged, IsDrivingInternal);
		}
	}

	public void EnterVehicle(VehiclePassengerInfo info)
	{
		if (((ObjectBase)(info.PassengerEntity?)).Id == CurRoleEntityHandle?.Id)
		{
			RefreshEnterOrLeaveVehicle();
		}
	}

	public void LeaveVehicle(VehiclePassengerInfo info)
	{
		if (IsDriving)
		{
			RefreshEnterOrLeaveVehicle();
		}
	}

	public void OnChangeRole(EntityHandle newEntityHandle, EntityHandle? oldEntityHandle)
	{
		CurRoleEntityHandle = newEntityHandle;
		RefreshEnterOrLeaveVehicle();
	}

	private void RefreshEnterOrLeaveVehicle()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Invalid comparison between Unknown and I4
		EntityHandle? curRoleEntityHandle = CurRoleEntityHandle;
		if (curRoleEntityHandle == null || !curRoleEntityHandle.Valid)
		{
			OnLeaveVehicle();
			return;
		}
		CharacterDriveVehicleComponent component = ((Entity)CurRoleEntityHandle.Entity).GetComponent<CharacterDriveVehicleComponent>();
		if (component == null || (int)component.VehicleType.GetValueOrDefault() != 5)
		{
			OnLeaveVehicle();
			return;
		}
		int num = ((ObjectBase)(component.VehicleEntity?)).Id ?? 0;
		if (num == 0)
		{
			OnLeaveVehicle();
		}
		else
		{
			OnEnterVehicle(num);
		}
	}

	private void OnEnterVehicle(int motorcycleEntityId)
	{
		if (MotorcycleEntityId == motorcycleEntityId)
		{
			return;
		}
		OnLeaveVehicle();
		MotorcycleEntityId = motorcycleEntityId;
		MotorcycleEntityHandle = CreatureModel.Instance.GetEntityById(MotorcycleEntityId);
		EntityHandle? motorcycleEntityHandle = MotorcycleEntityHandle;
		if (motorcycleEntityHandle != null && motorcycleEntityHandle.Valid)
		{
			MotorcycleTagComponent = ((Entity)MotorcycleEntityHandle.Entity).GetComponent<BaseTagComponent>();
		}
		InMotorParkourDungeon = MotorParkourController.Instance.CheckInMotorParkourDungeon();
		if (MotorcycleTagComponent != null)
		{
			int[] nitrogenTagIds = NitrogenTagIds;
			foreach (int tagId in nitrogenTagIds)
			{
				ListenForTagAddOrRemove(MotorcycleTagComponent, tagId, OnNitrogenTagChange);
			}
			if (InMotorParkourDungeon)
			{
				ListenForTagAddOrRemove(MotorcycleTagComponent, ParkourTagId, OnParkourTagChange);
			}
			ListenForTagAddOrRemove(MotorcycleTagComponent, FirstPersonTagId, OnFirstPersonTagChange);
			ListenForTagAddOrRemove(MotorcycleTagComponent, HideHudTag, OnHideHudTagChange);
			ListenForTagAddOrRemove(MotorcycleTagComponent, GameplayTagDefine.EGameplayTagId["载具.摩托.状态.空中.翱翔"], OnFlyTagChanged);
			ListenForTagAddOrRemove(MotorcycleTagComponent, GameplayTagDefine.EGameplayTagId["载具.摩托.状态.空中"], OnMotorcycleTagChanged);
			ListenForTagAddOrRemove(MotorcycleTagComponent, GameplayTagDefine.EGameplayTagId["载具.摩托.浮游炮.自动开启"], OnMotorcycleCannonTagChanged);
		}
		IsDriving = true;
		ListenMotorSoaring();
	}

	private void OnLeaveVehicle()
	{
		if (!IsDriving)
		{
			return;
		}
		UnListenMotorSoaring();
		MotorcycleEntityId = 0;
		MotorcycleEntityHandle = null;
		MotorcycleTagComponent = null;
		foreach (ITagTask motorcycleTagTask in MotorcycleTagTaskList)
		{
			motorcycleTagTask.EndTask();
		}
		MotorcycleTagTaskList.Clear();
		HasNitrogenTag = false;
		HasParkourTag = false;
		HasFirstPersonTag = false;
		HasHideHudTag = false;
		IsDriving = false;
	}

	private void ListenForTagAddOrRemove(BaseTagComponent tagComponent, int tagId, BaseTagComponent.TTagSwitchedCallback callback)
	{
		ITagTask tagTask = tagComponent.ListenForTagAddOrRemove(tagId, callback);
		if (tagTask != null)
		{
			MotorcycleTagTaskList.Add(tagTask);
		}
		callback(tagId, tagComponent.HasTag(tagId));
	}

	private void OnNitrogenTagChange(int tagId, bool tagExists)
	{
		HasNitrogenTag = tagExists;
		RefreshHudColorState();
	}

	private void OnParkourTagChange(int tagId, bool tagExists)
	{
		HasParkourTag = tagExists;
		RefreshHudColorState();
	}

	private void OnFirstPersonTagChange(int tagId, bool tagExists)
	{
		HasFirstPersonTag = tagExists;
	}

	private void OnHideHudTagChange(int tagId, bool tagExists)
	{
		HasHideHudTag = tagExists;
		SetHudVisible(!HasHideHudTag, "HideHudTag");
	}

	private void OnFlyTagChanged(int tagId, bool tagExists)
	{
		if (!tagExists && Info.Instance.IsInGamepad())
		{
			EventSystem.Instance.Emit(EEventName.RefreshInputData, "摩托车退出滑翔状态(手柄)", (int?)2);
		}
		EventSystem.Instance.Emit(EEventName.BattleUiMotorcycleFlyTagChanged, tagId, tagExists);
	}

	private void OnMotorcycleTagChanged(int tagId, bool tagExists)
	{
		EventSystem.Instance.Emit(EEventName.BattleUiMotorcycleFlyTagChanged, tagId, tagExists);
	}

	private void OnMotorcycleCannonTagChanged(int tagId, bool tagExists)
	{
		EventSystem.Instance.Emit(EEventName.BattleUiMotorcycleCannonTagChanged, tagId, tagExists);
	}

	private void RefreshHudColorState()
	{
		EMotorcycleHudColorState hudColorState = HudColorState;
		if (HasParkourTag && InMotorParkourDungeon)
		{
			HudColorState = EMotorcycleHudColorState.Parkour;
		}
		else if (HasNitrogenTag)
		{
			HudColorState = EMotorcycleHudColorState.Nitrogen;
		}
		else
		{
			HudColorState = EMotorcycleHudColorState.Normal;
		}
		if (hudColorState != HudColorState)
		{
			EventSystem.Instance.Emit(EEventName.BattleUiMotorcycleHudColorStateChanged, HudColorState);
		}
	}

	public void ShowTypeChange(EOperationType last, EOperationType now)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if ((int)now != 0 && CurOperationType != now)
		{
			if (IsDriving)
			{
				RefreshChildVisible(bVisible: true);
				CurOperationType = now;
				RefreshChildVisible(bVisible: false);
			}
			else
			{
				CurOperationType = now;
			}
		}
	}

	private void RefreshChildVisible(bool bVisible)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)CurOperationType == 1)
		{
			BattleUiModel.Instance.ChildViewData?.SetChildrenVisible(EBattleUiVisibleReason.DriveMotorcycle, IsRoundJoystick ? PadHideChildrenInRoundJoystick : PadHideChildren, bVisible);
		}
	}

	public void SetIsDynamicJoystick(bool isDynamicJoystick)
	{
		IsDynamicJoystick = isDynamicJoystick;
		EventSystem.Instance.Emit(EEventName.OnSetMotorcycleJoystickMode, isDynamicJoystick);
	}

	public bool GetIsDynamicJoystick()
	{
		return IsDynamicJoystick;
	}

	public void SetIsRoundJoystick(bool isRoundJoystick)
	{
		if (IsRoundJoystick != isRoundJoystick)
		{
			if (IsDriving)
			{
				RefreshChildVisible(bVisible: true);
				IsRoundJoystick = isRoundJoystick;
				RefreshChildVisible(bVisible: false);
			}
			else
			{
				IsRoundJoystick = isRoundJoystick;
			}
			EventSystem.Instance.Emit(EEventName.OnMotorcycleRoundJoystickChanged, isRoundJoystick);
		}
	}

	public bool GetIsRoundJoystick()
	{
		return IsRoundJoystick;
	}

	public void SetIsRoundJoystickButtonLayout(bool isRoundJoystickButtonLayout)
	{
		if (IsRoundJoystickButtonLayout != isRoundJoystickButtonLayout)
		{
			IsRoundJoystickButtonLayout = isRoundJoystickButtonLayout;
			SkillButtonUiModel.Instance.RefreshMotorPadSkillButtonIndexOnJoystickChange(isRoundJoystickButtonLayout);
			EventSystem.Instance.Emit(EEventName.OnMotorcycleRoundJoystickChanged, IsRoundJoystick);
		}
	}

	public bool GetIsRoundJoystickButtonLayout()
	{
		return IsRoundJoystickButtonLayout;
	}

	public void SetHudVisible(bool bVisible, string reason)
	{
		bool flag = HideHudReasonSet.Count <= 0;
		if (bVisible)
		{
			HideHudReasonSet.Remove(reason);
		}
		else
		{
			HideHudReasonSet.Add(reason);
		}
		bool flag2 = HideHudReasonSet.Count <= 0;
		if (flag != flag2)
		{
			EventSystem.Instance.Emit(EEventName.BattleUiMotorcycleHudVisibleChanged, flag2);
		}
	}

	public bool GetHudVisible()
	{
		return HideHudReasonSet.Count <= 0;
	}

	public bool IsInFirstPersonMode()
	{
		return HasFirstPersonTag;
	}

	public void SetNeedCacheUi(bool isNeedCache)
	{
		if (IsNeedCacheUi != isNeedCache)
		{
			IsNeedCacheUi = isNeedCache;
			EventSystem.Instance.Emit(EEventName.OnSetBattleUiChildCacheState, EBattleUiChildCacheType.Motorcycle, isNeedCache);
		}
	}

	private void ListenMotorSoaring()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Invalid comparison between Unknown and I4
		EntityHandle motorcycleEntityHandle = MotorcycleEntityHandle;
		if (motorcycleEntityHandle != null && motorcycleEntityHandle.Valid)
		{
			EventSystem.Instance.AddWithTarget((object)motorcycleEntityHandle.Entity, EEventName.MotorSubStateModeChange, (Delegate)new Action<EMotorSubState, EMotorSubState>(MotorSubStateModeChange));
			EMotorSubState motorSubState = ((Entity)motorcycleEntityHandle.Entity).GetComponent<MotorcycleMoveComponent>().MotorSubState;
			IsMotorSoaring = (int)motorSubState == 5;
		}
	}

	private void UnListenMotorSoaring()
	{
		IsMotorSoaring = false;
		EntityHandle motorcycleEntityHandle = MotorcycleEntityHandle;
		if (motorcycleEntityHandle != null && motorcycleEntityHandle.Valid && EventSystem.Instance.HasWithTarget((object)motorcycleEntityHandle.Entity, EEventName.MotorSubStateModeChange, (Delegate)new Action<EMotorSubState, EMotorSubState>(MotorSubStateModeChange)))
		{
			EventSystem.Instance.RemoveWithTarget((object)motorcycleEntityHandle.Entity, EEventName.MotorSubStateModeChange, (Delegate)new Action<EMotorSubState, EMotorSubState>(MotorSubStateModeChange));
		}
	}

	private void MotorSubStateModeChange(EMotorSubState newValue, EMotorSubState oldValue)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Invalid comparison between Unknown and I4
		IsMotorSoaring = (int)newValue == 5;
	}
}
