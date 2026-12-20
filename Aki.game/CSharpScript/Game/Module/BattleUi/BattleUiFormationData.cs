using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using AkiClient.Game.Aki.Data.Fight.UI;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi;

public class BattleUiFormationData
{
	[StaticVariableRuleIgnore]
	private static readonly Dictionary<int, EFollowType> FollowerMap = new Dictionary<int, EFollowType>
	{
		[658750002] = EFollowType.FollowShoot,
		[658750003] = EFollowType.FollowShoot,
		[658750000] = EFollowType.FollowNoAim
	};

	[StaticVariableRuleIgnore]
	private static readonly IReadOnlyDictionary<EFollowType, FollowHudInfo> FollowTypeToHudInfo = new Dictionary<EFollowType, FollowHudInfo>
	{
		[EFollowType.FollowShoot] = new FollowHudInfo(EHudUnitType.FollowShootAim, EEventName.SetFollowShootAimVisible),
		[EFollowType.FollowAutoAim] = new FollowHudInfo(EHudUnitType.FollowShootAutoAim, EEventName.SetFollowShootAutoAimVisible),
		[EFollowType.FollowVisionCar] = new FollowHudInfo(EHudUnitType.FollowShootVisionCar, EEventName.SetFollowShootAutoAimVisible),
		[EFollowType.TDFollowShootAim] = new FollowHudInfo(EHudUnitType.TDFollowShootAim, EEventName.SetTDFollowShootAimVisible),
		[EFollowType.FollowOnlyAutoAim] = new FollowHudInfo(EHudUnitType.FollowShootOnlyAutoAim, EEventName.SetFollowShootAutoAimVisible),
		[EFollowType.FollowAutoAimNoRing] = new FollowHudInfo(EHudUnitType.FollowShootAutoAimNoRing, EEventName.SetFollowShootAutoAimVisible)
	};

	private UDataTable? EnvironmentPropertyDataTable;

	public List<int> EnvironmentPropertyList = new List<int>();

	public Dictionary<int, SUiEnvironmentProperty> UiEnvironmentPropertyMap = new Dictionary<int, SUiEnvironmentProperty>();

	private bool IsInit;

	private EntityHandle? FollowerEntityHandle;

	private EFollowType FollowType;

	private string SightResId = string.Empty;

	private bool FollowerEnable;

	private bool AutoMovingSettingInternal;

	private bool AutoSprintSettingInternal;

	private ETeamDisplayModeInSkillOp TeamDisplayModeInteranl;

	public bool AutoMovingSettingEnable
	{
		get
		{
			return AutoMovingSettingInternal;
		}
		set
		{
			if (AutoMovingSettingInternal != value)
			{
				AutoMovingSettingInternal = value;
				EventSystem.Instance.Emit(EEventName.AutoMovingSettingChanged, value);
			}
		}
	}

	public bool AutoSprintSettingEnable
	{
		get
		{
			return AutoSprintSettingInternal;
		}
		set
		{
			if (AutoSprintSettingInternal != value)
			{
				AutoSprintSettingInternal = value;
				EventSystem.Instance.Emit(EEventName.AutoSprintSettingChanged, value);
			}
		}
	}

	public ETeamDisplayModeInSkillOp TeamDisplayMode
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return TeamDisplayModeInteranl;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			if (TeamDisplayModeInteranl != value)
			{
				TeamDisplayModeInteranl = value;
				EventSystem.Instance.Emit<ETeamDisplayModeInSkillOp>(EEventName.TeamDisplayModeChanged, value);
			}
		}
	}

	public void Init()
	{
		IsInit = true;
		string stringConfig = ConfigCommonParamById.GetStringConfig("EnvironmentPropertyInfoPath");
		ResourceSystem.Instance.LoadAsync<UDataTable>(stringConfig, (Action<UDataTable, string>)((UDataTable? table, string _) =>
		{
			if (IsInit)
			{
				EnvironmentPropertyDataTable = table;
				if (table != null)
				{
					List<string> list = new List<string>();
					DataTableUtil.GetDataTableAllRowNamesFromTable(table, list);
					foreach (string item in list)
					{
						if (int.TryParse(item, out var result) && result != 0)
						{
							SUiEnvironmentProperty dataTableRow = DataTableUtil.GetDataTableRow<SUiEnvironmentProperty>(table, item);
							UiEnvironmentPropertyMap[result] = dataTableRow;
							EnvironmentPropertyList.Add(result);
						}
					}
				}
			}
		}), 100, "js_undefined");
	}

	public void OnLeaveLevel()
	{
	}

	public void Clear()
	{
		IsInit = false;
		EnvironmentPropertyDataTable = null;
		EnvironmentPropertyList.Clear();
		UiEnvironmentPropertyMap.Clear();
		ClearFollowerEntity();
		AutoMovingSettingEnable = false;
	}

	public SUiEnvironmentProperty? GetUiEnvironmentProperty(int formationPropertyId)
	{
		if (!IsInit)
		{
			return null;
		}
		if (GlobalData.IsPlayInEditor)
		{
			return DataTableUtil.GetDataTableRow<SUiEnvironmentProperty>(EnvironmentPropertyDataTable, formationPropertyId.ToString());
		}
		return UiEnvironmentPropertyMap.GetValueOrDefault(formationPropertyId);
	}

	public void AddFollower(EntityHandle handle)
	{
		if (handle != FollowerEntityHandle)
		{
			ClearFollowerEntity();
			FollowerEntityHandle = handle;
			FollowShooterComponent component = ((Entity)handle.Entity).GetComponent<FollowShooterComponent>();
			EFollowType? eFollowType = (EFollowType?)component?.FollowShooterConfig?.AimType;
			if (!eFollowType.HasValue || eFollowType == EFollowType.Default)
			{
				eFollowType = FollowerMap.GetValueOrDefault(handle.PbDataId, EFollowType.Default);
			}
			FollowType = eFollowType.Value;
			SightResId = component?.FollowShooterConfig?.SightResId ?? "";
			SetFollowerEnable(component?.GetEnable() ?? false);
		}
	}

	public void RefreshFollowerConfig(EntityHandle entityHandle)
	{
		ClearFollowerEntity();
		AddFollower(entityHandle);
	}

	public void RemoveFollower()
	{
		ClearFollowerEntity();
	}

	public void ChangePlayerFollowerEnable(bool isEnable)
	{
		if (FollowerEntityHandle != null)
		{
			SetFollowerEnable(isEnable);
		}
	}

	private void SetFollowerEnable(bool value)
	{
		if (FollowerEnable == value)
		{
			return;
		}
		FollowerEnable = value;
		EventSystem.Instance.Emit(EEventName.BattleUiFollowerAimStateChanged, value, FollowType == EFollowType.Default);
		if (FollowTypeToHudInfo.TryGetValue(FollowType, out FollowHudInfo value2))
		{
			if (FollowerEnable)
			{
				HudUnitController.Instance.TryCreateHud(value2.HudUnitType);
			}
			EventSystem.Instance.Emit(value2.EventName, value);
		}
	}

	public EFollowType GetFollowType()
	{
		return FollowType;
	}

	public string GetSightResId()
	{
		return SightResId;
	}

	public bool GetFollowerAiming()
	{
		if (FollowerEnable)
		{
			return FollowType != EFollowType.FollowNoAim;
		}
		return false;
	}

	public bool GetFollowerEnable()
	{
		return FollowerEnable;
	}

	public EntityHandle? GetFollowerEntityHandle()
	{
		return FollowerEntityHandle;
	}

	private void ClearFollowerEntity()
	{
		if (FollowerEnable)
		{
			SetFollowerEnable(value: false);
		}
		FollowerEntityHandle = null;
		if (FollowTypeToHudInfo.TryGetValue(FollowType, out FollowHudInfo value))
		{
			HudUnitController.Instance.TryDestroyHud(value.HudUnitType);
		}
		FollowType = EFollowType.Default;
	}
}
