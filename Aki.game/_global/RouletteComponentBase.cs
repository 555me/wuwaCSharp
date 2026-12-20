using System;
using System.Collections.Generic;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

public abstract class RouletteComponentBase : UiPanelBase
{
	private UUIItem? SelectRingItem;

	protected int Angle = -1;

	protected int AreaIndex;

	private Nullable TempRotator = new FRotator(0f, 0f, 0f);

	protected int CurrentGridIndex = -1;

	protected int CurrentEquipGridIndex = -1;

	protected bool IsEmptyChoose = true;

	protected List<RouletteGridBase> RouletteGridList = new List<RouletteGridBase>();

	protected Dictionary<int, int>? AreaIndexToGridIndex = new Dictionary<int, int>();

	protected List<Action<EToggleState>> ToggleEventList = new List<Action<EToggleState>>();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		GetItem(2).SetUIActive(false);
		GetItem(3).SetUIActive(false);
		SelectRingItem = GetItem(2);
		EventSystem.Instance.Add(EEventName.OnRouletteOwnedVehiclesChanged, (Action)RefreshVehicleIntegrationGrid);
		EventSystem.Instance.Add(EEventName.OnRouletteVehicleIntegrationChanged, (Action)OnRouletteVehicleIntegrationChanged);
	}

	protected override void OnBeforeDestroy()
	{
		SelectRingItem = null;
		TempRotator = null;
		DestroyGridList();
		if (AreaIndexToGridIndex != null)
		{
			AreaIndexToGridIndex.Clear();
			AreaIndexToGridIndex = null;
		}
		ToggleEventList = new List<Action<EToggleState>>();
		EventSystem.Instance.Remove(EEventName.OnRouletteOwnedVehiclesChanged, (Action)RefreshVehicleIntegrationGrid);
		EventSystem.Instance.Remove(EEventName.OnRouletteVehicleIntegrationChanged, (Action)OnRouletteVehicleIntegrationChanged);
	}

	private void OnRouletteVehicleIntegrationChanged()
	{
		RefreshVehicleIntegrationGrid();
	}

	public void Reset()
	{
		AreaIndex = 0;
		Angle = -1;
		RefreshRouletteComponent();
	}

	private void RebuildGridList()
	{
		DestroyGridList();
		List<(List<int>, ERouletteComponentNode, ERouletteGridType)> rouletteInfoMap = GetRouletteInfoMap();
		if (rouletteInfoMap == null)
		{
			return;
		}
		int num = 0;
		Dictionary<ERouletteGridType, int> dictionary = new Dictionary<ERouletteGridType, int>
		{
			{
				ERouletteGridType.Explore,
				0
			},
			{
				ERouletteGridType.Function,
				0
			},
			{
				ERouletteGridType.EquipItem,
				0
			},
			{
				ERouletteGridType.DarkTide,
				0
			}
		};
		foreach (var item4 in rouletteInfoMap)
		{
			foreach (int item5 in item4.Item1)
			{
				if (AreaIndexToGridIndex != null)
				{
					AreaIndexToGridIndex[item5] = num;
				}
			}
			ERouletteComponentNode item = item4.Item2;
			ERouletteGridType item2 = item4.Item3;
			if (!dictionary.TryGetValue(item2, out var value))
			{
				value = 0;
			}
			RouletteData rouletteData = new RouletteData();
			rouletteData.Id = GetGridId(value, item2);
			rouletteData.GridIndex = num;
			rouletteData.DataIndex = value;
			rouletteData.GridType = item2;
			UUIItem item3 = GetItem((int)item);
			RouletteGridBase generator = RouletteGridGenerator.GetGenerator(item2);
			generator.SetRootActor(((UActorComponent)item3).GetOwner());
			GridDataDecorator(rouletteData);
			generator.RefreshGrid(rouletteData);
			bool flag = IsCurrentEquippedId(rouletteData);
			if (flag)
			{
				CurrentEquipGridIndex = rouletteData.GridIndex;
			}
			generator.SetGridEquipped(flag);
			InitGridEvent(generator);
			RouletteGridList.Add(generator);
			dictionary[item2] = value + 1;
			num++;
		}
	}

	protected virtual int GetGridId(int index, ERouletteGridType gridType)
	{
		return 0;
	}

	protected virtual List<(List<int>, ERouletteComponentNode, ERouletteGridType)>? GetRouletteInfoMap()
	{
		return null;
	}

	protected virtual void InitGridEvent(RouletteGridBase grid)
	{
		foreach (Action<EToggleState> toggleEvent in ToggleEventList)
		{
			grid.AddToggleStateChangeEvent(toggleEvent);
		}
	}

	protected virtual RouletteData GridDataDecorator(RouletteData data)
	{
		data.State = JudgeGridStateByData(data.Id, data.GridType);
		return data;
	}

	public void AddAllGridToggleCanExecuteChangeEvent(Func<RouletteData, EToggleState, bool> onItemClicked)
	{
		foreach (RouletteGridBase rouletteGrid in RouletteGridList)
		{
			rouletteGrid.BindOnCanToggleExecuteChange(onItemClicked);
		}
	}

	protected virtual bool IsCurrentEquippedId(RouletteData gridData)
	{
		return false;
	}

	protected virtual EGridBehavior JudgeGridStateByData(int id, ERouletteGridType gridType)
	{
		return EGridBehavior.Normal;
	}

	private void DestroyGridList()
	{
		foreach (RouletteGridBase rouletteGrid in RouletteGridList)
		{
			rouletteGrid.SetGridEquipped(bSelect: false);
			rouletteGrid.SetGridToggleState(bSelect: false);
		}
		RouletteGridList = new List<RouletteGridBase>();
	}

	protected virtual void GamepadReturnEmptyGrid()
	{
	}

	protected void RefreshCurrentGridIndex(int newAreaIndex)
	{
		AreaIndex = newAreaIndex;
		if (AreaIndexToGridIndex != null)
		{
			if (AreaIndexToGridIndex.TryGetValue(AreaIndex, out var value))
			{
				CurrentGridIndex = value;
				IsEmptyChoose = false;
			}
			else if (Info.Instance.IsInGamepad())
			{
				GamepadReturnEmptyGrid();
			}
			else
			{
				CurrentGridIndex = -1;
				IsEmptyChoose = true;
			}
		}
	}

	public RouletteGridBase? GetCurrentGrid()
	{
		if (CurrentGridIndex == -1)
		{
			return null;
		}
		if (CurrentGridIndex >= 0 && CurrentGridIndex < RouletteGridList.Count)
		{
			return RouletteGridList[CurrentGridIndex];
		}
		return null;
	}

	public void SetAllGridToggleSelfInteractive(bool bActive)
	{
		foreach (RouletteGridBase rouletteGrid in RouletteGridList)
		{
			rouletteGrid.SetToggleSelfInteractive(bActive);
		}
	}

	public (int, int) GetCurrentIndexAndAngle()
	{
		return (AreaIndex, Angle);
	}

	protected void RefreshRouletteComponent()
	{
		RefreshCurrentShowName();
		RefreshTips();
	}

	public void Refresh(int? newAreaIndex, int? newAngle)
	{
		if (newAreaIndex.HasValue && AreaIndex != newAreaIndex.Value)
		{
			bool flag = AreaIndex == 0;
			int num = AreaIndexToGridIndex?.GetValueOrDefault(AreaIndex, -1) ?? (-1);
			int num2 = AreaIndexToGridIndex?.GetValueOrDefault(newAreaIndex.Value, -1) ?? (-1);
			bool flag2 = num != num2;
			if (!flag & flag2)
			{
				SetCurrentToggleState(bSelect: false);
			}
			RefreshCurrentGridIndex(newAreaIndex.Value);
			if (!IsEmptyChoose & flag2)
			{
				SetCurrentToggleState(bSelect: true);
			}
			RefreshCurrentShowName();
			if (flag || IsEmptyChoose)
			{
				SetRingVisible(!IsEmptyChoose);
				if (!IsEmptyChoose)
				{
					SetRingRotate(newAngle ?? Angle);
				}
			}
			RefreshTips();
		}
		if (newAngle.HasValue && Angle != newAngle.Value)
		{
			Angle = newAngle.Value;
			if (!IsEmptyChoose)
			{
				SetRingRotate(Angle);
			}
		}
	}

	protected virtual void SetCurrentToggleState(bool bSelect)
	{
	}

	private void SetRingRotate(int angle)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		if (TempRotator.HasValue && SelectRingItem != null)
		{
			TempRotator = new FRotator(TempRotator.Value.Pitch, (float)angle, TempRotator.Value.Roll);
			UUIItem? selectRingItem = SelectRingItem;
			FRotator value = TempRotator.Value;
			selectRingItem.SetUIRelativeRotation(ref value);
		}
	}

	public void SetRingVisible(bool bVisible)
	{
		UUIItem? selectRingItem = SelectRingItem;
		if (selectRingItem != null)
		{
			selectRingItem.SetUIActive(bVisible);
		}
	}

	protected virtual void RefreshCurrentShowName()
	{
		string text = GetCurrentGrid()?.Data?.Name;
		text = text ?? "Text_ProbeToolFunctionNotice2_Text";
		RefreshName(text);
	}

	protected void RefreshName(string textId)
	{
		GetText(0).ShowTextNew(textId);
	}

	public void SetNameVisible(bool bVisible)
	{
		((UUIItem)GetText(0)).SetUIActive(bVisible);
	}

	protected virtual void RefreshTips()
	{
	}

	public void RefreshTipsByText(string? tipsText, bool needReplace = false)
	{
		if (tipsText != null)
		{
			UUIText text = GetText(1);
			LguiUtil.Instance.SetLocalTextNew(text, tipsText);
		}
	}

	public void SetTipsActive(bool bActive)
	{
		((UUIItem)GetText(1)).SetUIActive(bActive);
	}

	public void RefreshRouletteType()
	{
		RefreshRouletteItem();
		Reset();
		RebuildGridList();
	}

	protected virtual void RefreshRouletteItem()
	{
	}

	public void RefreshRoulettePlatformType()
	{
		Reset();
	}

	public void RefreshRouletteInputType()
	{
		Reset();
	}

	public void RefreshVehicleIntegrationGrid()
	{
		foreach (RouletteGridBase rouletteGrid in RouletteGridList)
		{
			RouletteData? data = rouletteGrid.Data;
			if (data != null && data.Id == 7013)
			{
				rouletteGrid.RefreshGrid(rouletteGrid.Data);
				break;
			}
		}
	}

	protected RouletteComponentBase()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
	}
}
