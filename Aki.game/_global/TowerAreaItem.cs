using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class TowerAreaItem : GridProxyAbstract<int>
{
	private enum EChildType
	{
		LockItem,
		AreaNumberText,
		AreaNameText,
		StarText,
		TowerBtn,
		UnLockItem,
		FinishItem,
		StarItem,
		NormalEffectItem,
		DarkEffectItem
	}

	private bool IsLock = true;

	private int AreaNumber = -1;

	private LevelSequencePlayer? LevelSequencePlayer;

	private int TowerData = -1;

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnClickTowerBtn));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(GetRootItem());
		LevelSequencePlayer.BindSequenceCloseEvent(FinishSequenceEvent);
		EventSystem.Instance.Add(EEventName.OnTowerRefresh, (Action)OnTowerRefresh);
		((UUIItem)GetText(1)).SetUIActive(false);
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		TowerConfig value = TowerClimbConfig.Instance.GetTowerInfo(data).Value;
		TowerData = data;
		AreaNumber = value.AreaNum;
		LguiUtil.Instance.SetLocalTextNew(GetText(2), value.AreaName);
		RefreshTowerStar(value);
	}

	private void RefreshTowerStar(TowerConfig towerInfo)
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		int areaAllStars = TowerModel.Instance.GetAreaAllStars(towerInfo.Difficulty, towerInfo.AreaNum);
		UUIText text = GetText(3);
		IsLock = TowerModel.Instance.CurrentTowerLock;
		UUIItem? item = GetItem(8);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		UUIItem? item2 = GetItem(9);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		if (IsLock)
		{
			GetItem(0).SetUIActive(true);
			GetItem(5).SetUIActive(false);
			GetItem(6).SetUIActive(false);
			text.SetText("0/" + areaAllStars, true);
			FColor color = FColor.FromHex("#ADADAD");
			((UUIItem)text).SetColor(color);
			GetItem(7).SetColor(color);
		}
		else
		{
			GetItem(0).SetUIActive(false);
			int areaStars = TowerModel.Instance.GetAreaStars(towerInfo.Difficulty, towerInfo.AreaNum);
			text.SetText(areaStars + "/" + areaAllStars, true);
			bool flag = areaAllStars == areaStars;
			GetItem(5).SetUIActive(!flag);
			GetItem(6).SetUIActive(flag);
			FColor color2 = FColor.FromHex(flag ? "#FFD12F" : "#ECE5D8");
			((UUIItem)text).SetColor(color2);
			GetItem(7).SetColor(color2);
		}
	}

	private void OnClickTowerBtn()
	{
		if (IsLock)
		{
			ScrollingTipsController.Instance.ShowTipsById("NeedClearLastDifficulty");
			return;
		}
		LevelSequencePlayer.StopCurrentSequence();
		LevelSequencePlayer.PlaySequencePurely("Click", blockClick: true);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnTowerRefresh, (Action)OnTowerRefresh);
		IsLock = true;
		LevelSequencePlayer?.Clear();
		LevelSequencePlayer = null;
	}

	private void FinishSequenceEvent(string name)
	{
		if (name == "Click")
		{
			UiManager.Instance.OpenView(EUiViewName.TowerFloorView, AreaNumber);
		}
	}

	private void OnTowerRefresh()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		TowerConfig value = TowerClimbConfig.Instance.GetTowerInfo(TowerData).Value;
		RefreshTowerStar(value);
	}
}
