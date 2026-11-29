using System;
using System.Collections.Generic;
using CSharpScript.Core.Framework;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.TreasureHunt;
using CSharpScript.Game.Ui;
using UnrealEngine;

[TickController(0)]
public class HudUnitController : UiControllerBase
{
	private readonly HashSet<EHudUnitType> DelayCreateHudList = new HashSet<EHudUnitType>();

	private readonly Dictionary<EHudUnitType, int> HudCount = new Dictionary<EHudUnitType, int>();

	private static HudUnitController? _Instance;

	public static HudUnitController Instance => _Instance;

	protected override bool OnInit()
	{
		return true;
	}

	protected override bool OnClear()
	{
		HudUnitManager.Instance.Clear();
		DelayCreateHudList.Clear();
		HudCount.Clear();
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		HudUnitManager.Instance.Clear();
		DelayCreateHudList.Clear();
		HudCount.Clear();
		return true;
	}

	protected override void OnTick(float delta)
	{
		HudUnitManager.Instance.Tick(delta);
	}

	protected override void OnAfterTick(float delta)
	{
		HudUnitManager.Instance.AfterTick(delta);
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
		EventSystem.Instance.Add<VehiclePassengerInfo, bool>(EEventName.OnEnterVehicle, OnEnterVehicle);
		EventSystem.Instance.Add<VehiclePassengerInfo, bool>(EEventName.OnLeaveVehicle, OnLeaveVehicle);
		BattleUiModel.Instance.ChildViewData.AddCallback(EBattleUiChild.BattleHud, OnBattleUiChildVisibleChanged);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
		EventSystem.Instance.Remove<VehiclePassengerInfo, bool>(EEventName.OnEnterVehicle, OnEnterVehicle);
		EventSystem.Instance.Remove<VehiclePassengerInfo, bool>(EEventName.OnLeaveVehicle, OnLeaveVehicle);
		BattleUiModel.Instance.ChildViewData.RemoveCallback(EBattleUiChild.BattleHud, OnBattleUiChildVisibleChanged);
	}

	private void OnBattleUiChildVisibleChanged()
	{
		UUIItem battleViewUnit = UiLayer.Instance.GetBattleViewUnit(1);
		UUIItem battleViewUnit2 = UiLayer.Instance.GetBattleViewUnit(3);
		bool childVisible = BattleUiModel.Instance.ChildViewData.GetChildVisible(EBattleUiChild.BattleHud);
		battleViewUnit.SetUIActive(childVisible);
		battleViewUnit2.SetUIActive(childVisible);
		if (childVisible)
		{
			if (!GameModeModel.Instance.WorldDone)
			{
				Log.Instance.Info((ELogModule)35, (ELogAuthor)17, "WorldDone前不允许打开hud", default(ReadOnlySpan<(string, object)>));
				return;
			}
			HudUnitManager.Instance.ShowHud();
			if (DelayCreateHudList.Count <= 0)
			{
				return;
			}
			foreach (EHudUnitType delayCreateHud in DelayCreateHudList)
			{
				HudUnitManager.Instance.HudUnitHandleClassMap.TryGetValue(delayCreateHud, out Type value);
				if (value != null)
				{
					HudUnitManager.Instance.TryNew(value);
				}
			}
			DelayCreateHudList.Clear();
		}
		else
		{
			HudUnitManager.Instance.HideHud();
		}
	}

	public void OnInputControllerChange(EInputControllerType last, EInputControllerType now)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		HudUnitManager.Instance.RefreshHudOnInputControllerChanged(last, now);
	}

	public void OnEnterVehicle(VehiclePassengerInfo info, bool byChangeRole)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (info.IsRolePassenger(control: true) && TreasureHuntModel.Instance.IsEnableCompassTrack(info.VehicleType))
		{
			TryCreateHud(EHudUnitType.TreasureCompass);
		}
	}

	public void OnLeaveVehicle(VehiclePassengerInfo info, bool byChangeRole)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (info.IsRolePassenger(control: true) && TreasureHuntModel.Instance.IsEnableCompassTrack(info.VehicleType))
		{
			TryDestroyHud(EHudUnitType.TreasureCompass);
		}
	}

	public void TryCreateHud(EHudUnitType type)
	{
		if (!GameModeModel.Instance.WorldDone)
		{
			Log.Instance.Info((ELogModule)35, (ELogAuthor)17, "WorldDone前不允许打开hud, 缓存起来", default(ReadOnlySpan<(string, object)>));
			DelayCreateHudList.Add(type);
			return;
		}
		HudUnitManager.Instance.HudUnitHandleClassMap.TryGetValue(type, out Type value);
		if (value != null)
		{
			HudUnitManager.Instance.TryNew(value);
		}
	}

	public void TryDestroyHud(EHudUnitType type)
	{
		if (!DelayCreateHudList.Remove(type))
		{
			HudUnitManager.Instance.HudUnitHandleClassMap.TryGetValue(type, out Type value);
			if (value != null)
			{
				HudUnitManager.Instance.Destroy(value);
			}
		}
	}

	public void TryCreateHudWithCount(EHudUnitType hudUnitType)
	{
		if (!HudCount.ContainsKey(hudUnitType) || HudCount[hudUnitType] <= 0)
		{
			TryCreateHud(hudUnitType);
			HudCount.Add(hudUnitType, 1);
		}
		else
		{
			HudCount[hudUnitType]++;
		}
	}

	public void TryDestroyHudWithCount(EHudUnitType hudUnitType)
	{
		if (HudCount.ContainsKey(hudUnitType) && HudCount[hudUnitType] > 0)
		{
			HudCount[hudUnitType]--;
			if (HudCount[hudUnitType] <= 0)
			{
				TryDestroyHud(hudUnitType);
				HudCount.Remove(hudUnitType);
			}
		}
	}

	public bool GetIsInitHud()
	{
		return HudUnitManager.Instance.GetIsInitHud();
	}

	public static HudUnitController GetOrCreateInstance()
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
		_Instance = new HudUnitController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static HudUnitController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
