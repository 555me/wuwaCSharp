using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using CSharpScript.Game.Module.Battle;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.SkillButtonUi;

public class SkillButtonUiController : UiControllerBase
{
	private readonly Stat ChangeRoleStat = Stat.Create("[ChangeRole]SkillButtonUiController", "", "");

	private readonly HashSet<ISkillButtonUiEventInterface> EventInterfaceMap = new HashSet<ISkillButtonUiEventInterface>();

	private ESkillButtonStatusType StatusType;

	private static SkillButtonUiController? _Instance;

	public static SkillButtonUiController Instance => _Instance;

	protected override bool OnInit()
	{
		return true;
	}

	protected override bool OnClear()
	{
		EventInterfaceMap.Clear();
		return true;
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
		EventSystem.Instance.Add(EEventName.OnUpdateSceneTeam, (Action)OnFormationLoaded);
		EventSystem.Instance.Add<EOperationType, EOperationType>(EEventName.ShowTypeChange, ShowTypeChange);
		EventSystem.Instance.Add<ERemoveEntityType, EntityHandle>(EEventName.RemoveEntity, OnRemoveEntity);
		EventSystem.Instance.Add(EEventName.OnMultiSkillIdChanged, (Delegate)new Action<int, MultiSkillInfo, int>(MultiSkillIdChanged));
		EventSystem.Instance.Add(EEventName.OnMultiSkillEnable, (Delegate)new Action<int, MultiSkillInfo, int>(MultiSkillEnable));
		EventSystem.Instance.Add(EEventName.OnChangeSelectedExploreId, (Action)OnEquipExplorePhantomSkill);
		EventSystem.Instance.Add(EEventName.CharSkillCountChanged, (Delegate)new Action<GroupSkillCdInfo>(OnSkillCountChanged));
		EventSystem.Instance.Add(EEventName.CharSkillRemainCdChanged, (Delegate)new Action<GroupSkillCdInfo>(OnSkillRemainCdChanged));
		EventSystem.Instance.Add(EEventName.OnAimStateChanged, (Action)OnAimStateChanged);
		EventSystem.Instance.Add<bool, bool>(EEventName.BattleUiFollowerAimStateChanged, OnBattleUiFollowerAimStateChanged);
		EventSystem.Instance.Add(EEventName.OnActionKeyChanged, (Delegate)new Action<string>(OnActionKeyChanged));
		EventSystem.Instance.Add<EInputAction, bool>(EEventName.BattleInputEnableChanged, OnInputEnableChanged);
		EventSystem.Instance.Add<EInputAction, bool>(EEventName.BattleInputVisibleChanged, OnInputVisibleChanged);
		EventSystem.Instance.Add<bool, bool>(EEventName.BattleUiFollowerAimStateChanged, OnFollowerAimStateChanged);
		EventSystem.Instance.Add(EEventName.OnPlayerFollowerPossessed, (Delegate)new Action<EntityHandle>(OnFollowShooterPossessed));
		EventSystem.Instance.Add(EEventName.OnPlayerFollowerUnPossessed, (Action)OnFollowShooterUnPossessed);
		EventSystem.Instance.Add<VehiclePassengerInfo, bool>(EEventName.OnEnterVehicle, OnEnterVehicle);
		EventSystem.Instance.Add<VehiclePassengerInfo, bool>(EEventName.OnLeaveVehicle, OnLeaveVehicle);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.OpenView, OnOpenView);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnCloseView);
		EventSystem.Instance.Add(EEventName.GuideLimitActionInput, (Delegate)new Action<string, bool>(OnGuideLimitActionInput));
		EventSystem.Instance.Add<bool>(EEventName.BattleUiMotorcycleStateChanged, OnBattleUiMotorcycleStateChanged);
		EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, InputControllerChange);
		InputDistributeController.Instance.BindAction("组合主键", OnInputCombineButton);
		InputDistributeController.Instance.BindActionIgnoreLimit("通用交互", OnInputInteractButton);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnChangeRole, (Delegate)new Action<EntityHandle, EntityHandle>(OnChangeRole));
		EventSystem.Instance.Remove(EEventName.OnUpdateSceneTeam, (Action)OnFormationLoaded);
		EventSystem.Instance.Remove(EEventName.ShowTypeChange, (Delegate)new Action<EOperationType, EOperationType>(ShowTypeChange));
		EventSystem.Instance.Remove(EEventName.RemoveEntity, (Delegate)new Action<ERemoveEntityType, EntityHandle>(OnRemoveEntity));
		EventSystem.Instance.Remove(EEventName.OnMultiSkillIdChanged, (Delegate)new Action<int, MultiSkillInfo, int>(MultiSkillIdChanged));
		EventSystem.Instance.Remove(EEventName.OnMultiSkillEnable, (Delegate)new Action<int, MultiSkillInfo, int>(MultiSkillEnable));
		EventSystem.Instance.Remove(EEventName.OnChangeSelectedExploreId, (Action)OnEquipExplorePhantomSkill);
		EventSystem.Instance.Remove(EEventName.CharSkillCountChanged, (Delegate)new Action<GroupSkillCdInfo>(OnSkillCountChanged));
		EventSystem.Instance.Remove(EEventName.CharSkillRemainCdChanged, (Delegate)new Action<GroupSkillCdInfo>(OnSkillRemainCdChanged));
		EventSystem.Instance.Remove(EEventName.OnAimStateChanged, (Action)OnAimStateChanged);
		EventSystem.Instance.Remove(EEventName.BattleUiFollowerAimStateChanged, (Delegate)new Action<bool, bool>(OnBattleUiFollowerAimStateChanged));
		EventSystem.Instance.Remove(EEventName.OnActionKeyChanged, (Delegate)new Action<string>(OnActionKeyChanged));
		EventSystem.Instance.Remove(EEventName.BattleInputEnableChanged, (Delegate)new Action<EInputAction, bool>(OnInputEnableChanged));
		EventSystem.Instance.Remove(EEventName.BattleInputVisibleChanged, (Delegate)new Action<EInputAction, bool>(OnInputVisibleChanged));
		EventSystem.Instance.Remove(EEventName.BattleUiFollowerAimStateChanged, (Delegate)new Action<bool, bool>(OnFollowerAimStateChanged));
		EventSystem.Instance.Remove(EEventName.OnPlayerFollowerPossessed, (Delegate)new Action<EntityHandle>(OnFollowShooterPossessed));
		EventSystem.Instance.Remove(EEventName.OnPlayerFollowerUnPossessed, (Action)OnFollowShooterUnPossessed);
		EventSystem.Instance.Remove<VehiclePassengerInfo, bool>(EEventName.OnEnterVehicle, OnEnterVehicle);
		EventSystem.Instance.Remove<VehiclePassengerInfo, bool>(EEventName.OnLeaveVehicle, OnLeaveVehicle);
		EventSystem.Instance.Remove(EEventName.OpenView, (Delegate)new Action<EUiViewName, int>(OnOpenView));
		EventSystem.Instance.Remove(EEventName.CloseView, (Delegate)new Action<EUiViewName, int>(OnCloseView));
		EventSystem.Instance.Remove(EEventName.GuideLimitActionInput, (Delegate)new Action<string, bool>(OnGuideLimitActionInput));
		EventSystem.Instance.Remove(EEventName.BattleUiMotorcycleStateChanged, (Delegate)new Action<bool>(OnBattleUiMotorcycleStateChanged));
		EventSystem.Instance.Remove(EEventName.InputControllerChange, (Delegate)new Action<EInputControllerType, EInputControllerType>(InputControllerChange));
		InputDistributeController.Instance.UnBindAction("组合主键", OnInputCombineButton);
		InputDistributeController.Instance.UnBindActionIgnoreLimit("通用交互", OnInputInteractButton);
	}

	private static void MultiSkillIdChanged(int entityId, MultiSkillInfo? info, int visionEntityId)
	{
		SkillButtonUiModel.Instance.ExecuteMultiSkillIdChanged(entityId, info, visionEntityId);
	}

	private static void MultiSkillEnable(int entityId, MultiSkillInfo? info, int visionEntityId)
	{
		SkillButtonUiModel.Instance.ExecuteMultiSkillEnable(entityId, info, visionEntityId);
	}

	private void OnChangeRole(EntityHandle newEntityHandle, EntityHandle? oldEntityHandle)
	{
		RefreshSkillButtonData(newEntityHandle, ESkillButtonRefreshReason.ChangeRole);
	}

	private static void OnFormationLoaded()
	{
		SkillButtonUiModel.Instance.CheckAndRemoveInvalidEntityData();
		SkillButtonUiModel.Instance.CreateAllSkillButtonEntityData();
	}

	private void ShowTypeChange(EOperationType eOperationType, EOperationType operationType)
	{
		SkillButtonUiModel.Instance.RefreshSkillButtonIndexOnOperationTypeChanged();
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity != null)
		{
			RefreshSkillButtonData(getCurrentEntity);
		}
	}

	private static void OnRemoveEntity(ERemoveEntityType removeType, EntityHandle? handle)
	{
		SkillButtonUiModel.Instance.OnRemoveEntity(handle);
	}

	private static void RefreshSkillButtonData(EntityHandle? entityHandle, ESkillButtonRefreshReason refreshReason = ESkillButtonRefreshReason.None)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		bool desktopOrPad = (int)Info.Instance.OperationType == 2;
		SkillButtonUiModel.Instance.RefreshSkillButtonData(entityHandle, desktopOrPad, refreshReason);
	}

	public int GetRoleId(Entity? entity)
	{
		CreatureDataComponent component = entity.GetComponent<CreatureDataComponent>();
		if (component == null)
		{
			return 0;
		}
		int roleId = component.GetRoleId();
		return RoleConfig.Instance.GetBaseRoleId(roleId);
	}

	public void AddEventInterface(ISkillButtonUiEventInterface eventInterface)
	{
		if (eventInterface != null)
		{
			EventInterfaceMap.Add(eventInterface);
		}
	}

	public void RemoveEventInterface(ISkillButtonUiEventInterface eventInterface)
	{
		if (eventInterface != null)
		{
			EventInterfaceMap.Remove(eventInterface);
		}
	}

	private void OnEquipExplorePhantomSkill()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		int currentExploreSkillId = RouletteModel.Instance.CurrentExploreSkillId;
		Nullable exploreConfigById = RouletteConfig.Instance.GetExploreConfigById(currentExploreSkillId);
		if (exploreConfigById.HasValue)
		{
			ExploreTools value = exploreConfigById.Value;
			if (value.SkillType == 5)
			{
				goto IL_003d;
			}
		}
		SkillButtonUiModel.Instance.RefreshSkillButtonExplorePhantomSkillId(ESkillButtonType.幻象1);
		goto IL_003d;
		IL_003d:
		foreach (ISkillButtonUiEventInterface item in EventInterfaceMap)
		{
			item.EquipExplorePhantomSkill();
		}
	}

	private void OnSkillCountChanged(GroupSkillCdInfo? groupSkillCdInfo)
	{
		SkillButtonUiModel.Instance.OnSkillCdChanged(groupSkillCdInfo);
		foreach (ISkillButtonUiEventInterface item in EventInterfaceMap)
		{
			item.SkillCountChanged(groupSkillCdInfo);
		}
	}

	private void OnSkillRemainCdChanged(GroupSkillCdInfo? groupSkillCdInfo)
	{
		SkillButtonUiModel.Instance.OnSkillCdChanged(groupSkillCdInfo);
		foreach (ISkillButtonUiEventInterface item in EventInterfaceMap)
		{
			item.SkillRemainCdChanged(groupSkillCdInfo);
		}
	}

	private static void OnBattleUiFollowerAimStateChanged(bool b, bool b1)
	{
		OnAimStateChanged();
	}

	private static void OnAimStateChanged()
	{
		SkillButtonUiModel.Instance.OnAimStateChanged();
	}

	private static void OnActionKeyChanged(string actionName)
	{
		SkillButtonUiModel.Instance.OnActionKeyChanged(actionName);
	}

	private static void OnInputEnableChanged(EInputAction inputAction, bool enable)
	{
		SkillButtonUiModel.Instance.OnInputEnableChanged(inputAction, enable);
	}

	private static void OnFollowerAimStateChanged(bool isAiming, bool b)
	{
		SkillButtonUiModel.Instance.SkillButtonFormationData?.RefreshOnFollowerAimStateChange(isAiming);
	}

	private static void OnInputVisibleChanged(EInputAction inputAction, bool visible)
	{
		SkillButtonUiModel.Instance.OnInputVisibleChanged(inputAction, visible);
	}

	private static void OnFollowShooterPossessed(EntityHandle follower)
	{
		SkillButtonUiModel.Instance.CreateSkillButtonFollowerEntityData(follower);
	}

	private static void OnFollowShooterUnPossessed()
	{
		SkillButtonUiModel.Instance.ClearSkillButtonFollowerEntityData();
	}

	private static void OnEnterVehicle(VehiclePassengerInfo info, bool byChangeRole)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (info.IsRolePassenger(control: true))
		{
			EntityHandle entityById = CreatureModel.Instance.GetEntityById(((ObjectBase)(info.VehicleEntity?)).Id ?? 0);
			if (entityById != null && entityById.Valid)
			{
				SkillButtonUiModel.Instance.CreateSkillButtonVehicleEntityData(entityById, info.VehicleType);
			}
		}
	}

	private static void OnLeaveVehicle(VehiclePassengerInfo info, bool byChangeRole)
	{
		if (info.IsRolePassenger(control: true))
		{
			SkillButtonUiModel.Instance.ClearSkillButtonVehicleEntityData();
		}
	}

	private static void OnOpenView(EUiViewName viewName, int viewId)
	{
		if (!(viewName == EUiViewName.MenuView))
		{
			return;
		}
		foreach (SkillButtonUiGamepadDataBase value in SkillButtonUiModel.Instance.GamepadDataMap.Values)
		{
			value.AddChangeKeyReason(EGamepadChangeKeyReason.MenuView);
		}
	}

	private static void OnCloseView(EUiViewName viewName, int viewId)
	{
		if (!(viewName == EUiViewName.MenuView))
		{
			return;
		}
		foreach (SkillButtonUiGamepadDataBase value in SkillButtonUiModel.Instance.GamepadDataMap.Values)
		{
			value.RemoveChangeKeyReason(EGamepadChangeKeyReason.MenuView);
			value.RefreshSwitchInteractOpen();
		}
	}

	private void HandlePressCombineButton(string actionName, bool bPress)
	{
		if (!(actionName != "组合主键"))
		{
			BattleUiMotorcycleData? motorcycleData = BattleUiModel.Instance.MotorcycleData;
			if (motorcycleData != null && motorcycleData.LastDriving)
			{
				SetIsPressMotorcycleCombineButton(bPress);
			}
			else
			{
				SetIsPressCombineButton(bPress);
			}
		}
	}

	private void OnGuideLimitActionInput(string actionName, bool bPress)
	{
		HandlePressCombineButton(actionName, bPress);
	}

	private void OnBattleUiMotorcycleStateChanged(bool isDriving)
	{
		if (InputDistributeModel.Instance.IsActionInPress("组合主键"))
		{
			if (StatusType == ESkillButtonStatusType.Motorcycle)
			{
				SetIsPressMotorcycleCombineButton(isPress: false);
				SetIsPressCombineButton(isPress: true);
			}
			else if (StatusType == ESkillButtonStatusType.Normal)
			{
				SetIsPressCombineButton(isPress: false);
				SetIsPressMotorcycleCombineButton(isPress: true);
			}
		}
	}

	private static void InputControllerChange(EInputControllerType last, EInputControllerType now)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		SkillButtonUiModel.Instance.OnInputControllerChange(last, now);
	}

	private void OnInputCombineButton(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification inputIdentification)
	{
		HandlePressCombineButton(actionName, actionType == InputDistributeDefine.EActionType.Press);
	}

	private void SetIsPressCombineButton(bool isPress)
	{
		StatusType = ESkillButtonStatusType.Normal;
		SkillButtonUiModel.Instance.GetGamepadDataByType(ESkillButtonGamepadDataType.Normal)?.SetIsPressCombineButton(isPress);
		EventSystem.Instance.Emit(EEventName.BattleUiPressCombineButtonChanged, isPress);
	}

	private void SetIsPressMotorcycleCombineButton(bool isPress)
	{
		StatusType = ESkillButtonStatusType.Motorcycle;
		SkillButtonUiModel.Instance.GetGamepadDataByType(ESkillButtonGamepadDataType.Motorcycle)?.SetIsPressCombineButton(isPress);
		EventSystem.Instance.Emit(EEventName.BattleUiPressMotorcycleCombineButtonChanged, isPress);
	}

	private void OnInputInteractButton(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification inputIdentification)
	{
		bool bPress = actionType == InputDistributeDefine.EActionType.Press;
		SkillButtonUiModel.Instance.GamepadData?.SwitchInteractData.InputInteractButton(bPress);
	}

	public void PlayExtraEffect(ESkillButtonType buttonType, ESkillButtonExtraEffect effectType, float duration = 0f)
	{
		SkillButtonTypeFormationData skillButtonTypeFormationData = SkillButtonUiModel.Instance.SkillButtonFormationData?.GetSkillButtonTypeFormationData(buttonType);
		if (skillButtonTypeFormationData != null)
		{
			skillButtonTypeFormationData.ExtraEffect = effectType;
			skillButtonTypeFormationData.ExtraEffectDuration = duration;
			EventSystem.Instance.Emit(EEventName.OnSkillButtonExtraEffectRefresh, buttonType);
		}
	}

	public static SkillButtonUiController GetOrCreateInstance()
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
		_Instance = new SkillButtonUiController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SkillButtonUiController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
