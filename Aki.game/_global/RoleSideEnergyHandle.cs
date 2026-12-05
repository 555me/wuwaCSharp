using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class RoleSideEnergyHandle : HudUnitHandleBase
{
	[StaticVariableRuleIgnore]
	private static readonly Dictionary<string, Type> _roleSideEnergyUnitClassMap = new Dictionary<string, Type> { 
	{
		"UiItem_LupaEmerge",
		typeof(RoleSideEnergyUnit)
	} };

	private BattleUiRoleData? RoleData;

	private int EntityId;

	private readonly Dictionary<int, RoleSideEnergyBarInfo> BarInfoMap = new Dictionary<int, RoleSideEnergyBarInfo>();

	private bool IsCalcScreenPos;

	private readonly Vector2D ScreenPos = new Vector2D();

	private bool InScreen;

	protected override void OnInitialize()
	{
		base.OnInitialize();
		Refresh();
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<int, GameplayCue, bool, int>(EEventName.CharOnBuffAddRoleSideEnergyBar, OnAddRoleSideEnergy);
		EventSystem.Instance.Add<int, int>(EEventName.BattleUiCurRoleDataChangedNextTick, OnChangeRole);
		EventSystem.Instance.Add(EEventName.SeamlessTravelUIRefresh, (Action)RefreshShow);
		EventSystem.Instance.Add<Entity>(EEventName.BattleUiRemoveRoleData, OnRemoveEntity);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove<int, GameplayCue, bool, int>(EEventName.CharOnBuffAddRoleSideEnergyBar, OnAddRoleSideEnergy);
		EventSystem.Instance.Remove<int, int>(EEventName.BattleUiCurRoleDataChangedNextTick, OnChangeRole);
		EventSystem.Instance.Remove(EEventName.SeamlessTravelUIRefresh, (Action)RefreshShow);
		EventSystem.Instance.Remove<Entity>(EEventName.BattleUiRemoveRoleData, OnRemoveEntity);
	}

	private void OnAddRoleSideEnergy(int entityId, GameplayCue cue, bool isAdd, int handleId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (EntityId == entityId)
		{
			if (isAdd)
			{
				AddEnergyBar(cue, handleId);
			}
			else
			{
				RemoveEnergyBar(handleId);
			}
		}
	}

	private void OnChangeRole(int newEntityId, int oldEntityId)
	{
		Refresh();
		RefreshAllUnitVisible();
	}

	private void RefreshShow()
	{
		Refresh();
		RefreshAllUnitVisible();
	}

	private void OnRemoveEntity(Entity entity)
	{
		foreach (var (handleId, roleSideEnergyBarInfo2) in BarInfoMap)
		{
			if (roleSideEnergyBarInfo2.RoleSideEnergyUnit != null)
			{
				RemoveEnergyBar(handleId);
			}
		}
	}

	private void RefreshAllUnitVisible()
	{
		foreach (RoleSideEnergyBarInfo value in BarInfoMap.Values)
		{
			if (value.RoleSideEnergyUnit != null)
			{
				value.RoleSideEnergyUnit.SetVisible(value.EntityId == EntityId);
			}
		}
	}

	private void Refresh()
	{
		BattleUiRoleData curRoleData = BattleUiModel.Instance.GetCurRoleData();
		if (curRoleData != RoleData)
		{
			if (curRoleData != null && curRoleData.EntityHandle?.Valid == true)
			{
				RoleData = curRoleData;
				EntityId = ((ObjectBase)(curRoleData.EntityHandle.Entity?)).Id ?? 0;
			}
			else
			{
				RoleData = null;
				EntityId = 0;
			}
			RefreshEnergyBar();
		}
	}

	private void RefreshEnergyBar()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (RoleData == null)
		{
			return;
		}
		foreach (GameplayCueBase item in ((Entity)RoleData.EntityHandle.Entity).GetComponent<CharacterGameplayCueComponent>().GetAllCurrentCueRef())
		{
			GameplayCue cueConfig = item.CueConfig;
			if (cueConfig.CueType == 20)
			{
				AddEnergyBar(cueConfig, item.BuffHandleId);
			}
		}
	}

	private void AddEnergyBar(GameplayCue cueConfig, int handleId)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		if (BarInfoMap.ContainsKey(handleId))
		{
			return;
		}
		RoleSideEnergyBarInfo barInfo = new RoleSideEnergyBarInfo();
		barInfo.EntityId = EntityId;
		barInfo.BuffCueConfig = cueConfig;
		BarInfoMap[handleId] = barInfo;
		Type type = (_roleSideEnergyUnitClassMap.TryGetValue(cueConfig.Path, out Type value) ? value : null);
		if (type == null)
		{
			type = typeof(RoleSideEnergyUnit);
		}
		UniTaskExtensions.ContinueWith<RoleSideEnergyUnit>(NewHudUnit<RoleSideEnergyUnit>(type, cueConfig.Path), (Action<RoleSideEnergyUnit>)((RoleSideEnergyUnit unit) =>
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			if (unit != null)
			{
				if (!barInfo.BuffCueConfig.HasValue)
				{
					DestroyHudUnit(unit);
				}
				else
				{
					BattleUiRoleData roleData = BattleUiModel.Instance.GetRoleData(barInfo.EntityId);
					if (roleData == null)
					{
						DestroyHudUnit(unit);
					}
					else
					{
						barInfo.RoleSideEnergyUnit = unit;
						unit.InitInfo(barInfo.BuffCueConfig.Value, roleData);
						unit.SetVisible(barInfo.EntityId == EntityId);
					}
				}
			}
		}));
	}

	private void RemoveEnergyBar(int handleId)
	{
		if (BarInfoMap.TryGetValue(handleId, out RoleSideEnergyBarInfo value))
		{
			BarInfoMap.Remove(handleId);
			value.BuffCueConfig = null;
			if (value.RoleSideEnergyUnit != null)
			{
				DestroyHudUnit(value.RoleSideEnergyUnit);
				value.RoleSideEnergyUnit = null;
			}
		}
	}

	protected override void OnTick(float delta)
	{
		IsCalcScreenPos = false;
		foreach (RoleSideEnergyBarInfo value in BarInfoMap.Values)
		{
			if (value.RoleSideEnergyUnit != null && value.EntityId == EntityId)
			{
				if (!IsCalcScreenPos)
				{
					CalcScreenPos();
					IsCalcScreenPos = true;
				}
				if (InScreen)
				{
					value.RoleSideEnergyUnit.RefreshTargetPosition(delta, ScreenPos);
				}
			}
		}
	}

	private void CalcScreenPos()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		InScreen = false;
		BattleUiRoleData? roleData = RoleData;
		object obj;
		if (roleData == null)
		{
			obj = null;
		}
		else
		{
			EntityHandle? entityHandle = roleData.EntityHandle;
			if (entityHandle == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity = entityHandle.Entity;
				obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterActorComponent>() : null);
			}
		}
		CharacterActorComponent characterActorComponent = (CharacterActorComponent)obj;
		if (characterActorComponent != null)
		{
			TsBaseCharacter actor = characterActorComponent.Actor;
			if (actor != null && ((UnrealObject)actor).IsValid())
			{
				FVectorDouble actorLocation = characterActorComponent.ActorLocation;
				InScreen = HudUnitUtils.PositionUtil.ProjectWorldToScreen(actorLocation, ScreenPos);
			}
		}
	}

	public RoleSideEnergyHandle()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected Obj, but got Unknown
	}
}
