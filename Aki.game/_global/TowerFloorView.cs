using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class TowerFloorView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EChildType
	{
		TitleItem = 0,
		TowerFloorLayout = 1,
		ShowBuffLayout = 2,
		TargetStarLayout = 3,
		MonsterLayout = 4,
		CostText = 5,
		ResetBtn = 6,
		ChallengeBtn = 7,
		BgTexture = 8,
		BtnPanelItem = 9,
		LockItem = 10,
		ElementItem = 12,
		ElementLayout = 13,
		FloorContentItem = 14,
		QuickPassItem = 15
	}

	private int TowerId = -1;

	private GenericLayout<TowerFloorItem, int>? TowerFloorLayout;

	private GenericLayout<TowerBuffShowItem, long>? BuffShowLayout;

	private GenericLayout<TowerStarsComplexItem, (bool, TowerTarget)>? TargetStarLayout;

	private GenericLayout<TowerMonsterItem, int>? MonsterLayout;

	private GenericLayout<TowerElementItem, int>? ElementLayout;

	private TowerTitleItem? TitleItem;

	private LevelSequencePlayer? LevelSequencePlayer;

	private readonly List<int> HavePlaySwitchSequence = new List<int>();

	protected override void OnRegisterComponent()
	{
		int num = 15;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (2, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (3, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (4, typeof(UUIGridLayout));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUITexture));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (6, new Action(OnClickResetBtn));
		num++;
		span2[num] = (7, new Action(OnClickChallengeBtn));
		BtnBindInfo = list2;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnTowerRefresh, (Action)RefreshTower);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnTowerRefresh, (Action)RefreshTower);
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(GetRootItem());
		int currentSelectDifficulties = TowerModel.Instance.CurrentSelectDifficulties;
		TowerFloorLayout = new GenericLayout<TowerFloorItem, int>((UUILayoutBase)(object)GetVerticalLayout(1), InitFloorItem);
		TowerModel.Instance.DefaultFloor = -1;
		int[] difficultyAreaAllFloor = TowerModel.Instance.GetDifficultyAreaAllFloor(currentSelectDifficulties, (int)OpenParam);
		if (TowerModel.Instance.NeedOpenConfirmView)
		{
			TowerModel.Instance.DefaultFloor = TowerModel.Instance.NeedOpenConfirmViewTowerId;
		}
		else
		{
			int[] array = difficultyAreaAllFloor;
			foreach (int num in array)
			{
				if (!TowerModel.Instance.GetHaveChallengeFloorAndFormation(num))
				{
					TowerModel.Instance.DefaultFloor = num;
					break;
				}
			}
			if (TowerModel.Instance.DefaultFloor == -1 && difficultyAreaAllFloor.Length != 0)
			{
				TowerModel.Instance.DefaultFloor = difficultyAreaAllFloor[0];
			}
		}
		TowerFloorLayout.RefreshByData(difficultyAreaAllFloor);
		BuffShowLayout = new GenericLayout<TowerBuffShowItem, long>((UUILayoutBase)(object)GetVerticalLayout(2), InitBuffItem);
		TargetStarLayout = new GenericLayout<TowerStarsComplexItem, (bool, TowerTarget)>((UUILayoutBase)(object)GetVerticalLayout(3), InitTargetStarItem);
		MonsterLayout = new GenericLayout<TowerMonsterItem, int>((UUILayoutBase)(object)GetGridLayout(4), InitMonsterItem);
		TitleItem = new TowerTitleItem(GetItem(0), () =>
		{
			UiViewBase viewByName = UiManager.Instance.GetViewByName(EUiViewName.TowerNormalView);
			UiViewBase viewByName2 = UiManager.Instance.GetViewByName(EUiViewName.TowerVariationView);
			if (TowerModel.Instance.CheckInTower())
			{
				if (viewByName == null && viewByName2 == null)
				{
					TowerController.Instance.BackToTowerView(() =>
					{
						CloseMe();
					});
				}
				else
				{
					CloseMe();
				}
			}
			else
			{
				CloseMe();
			}
		});
		ElementLayout = new GenericLayout<TowerElementItem, int>((UUILayoutBase)(object)GetHorizontalLayout(13), InitElementItem);
		string text = null;
		switch (currentSelectDifficulties)
		{
		case 1:
			text = "Text_LowRisk_Text";
			break;
		case 2:
			text = "Text_HighRisk_Text";
			break;
		case 3:
			text = "Text_Variation_Text";
			break;
		case 4:
			text = "Text_OverLock_Text";
			break;
		}
		string towerAreaName = TowerClimbConfig.Instance.GetTowerAreaName((difficultyAreaAllFloor.Length != 0) ? difficultyAreaAllFloor[0] : 0);
		TitleItem.RefreshText(text ?? "", towerAreaName);
		RefreshView(TowerModel.Instance.DefaultFloor, isLock: false);
		if (TowerModel.Instance.NeedOpenConfirmView)
		{
			UiManager.Instance.OpenView(EUiViewName.TowerApplyFloorDataView);
		}
		AddHomeBtnExtraCallback();
	}

	private void AddHomeBtnExtraCallback()
	{
		UiBehaviourHomeBtn?.AddExtraAsyncCallback([AsyncStateMachine(typeof(_003C_003Ec._003C_003CAddHomeBtnExtraCallback_003Eb__15_0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec._003C_003CAddHomeBtnExtraCallback_003Eb__15_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec._003C_003CAddHomeBtnExtraCallback_003Eb__15_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
	}

	private void RefreshTower()
	{
		RefreshView(TowerId, !TowerModel.Instance.GetFloorIsUnlock(TowerId));
		int[] difficultyAreaAllFloor = TowerModel.Instance.GetDifficultyAreaAllFloor(TowerModel.Instance.CurrentSelectDifficulties, (int)OpenParam);
		TowerModel.Instance.DefaultFloor = TowerId;
		TowerFloorLayout.RefreshByData(difficultyAreaAllFloor);
	}

	protected override void OnBeforeDestroy()
	{
		TowerFloorLayout = null;
		BuffShowLayout = null;
		TargetStarLayout = null;
		MonsterLayout = null;
		TitleItem?.Destroy();
		LevelSequencePlayer?.Clear();
		LevelSequencePlayer = null;
		TowerModel.Instance.CurrentSelectFloor = -1;
	}

	private TowerFloorItem InitFloorItem()
	{
		TowerFloorItem towerFloorItem = new TowerFloorItem();
		towerFloorItem.BindOnClickToggle(RefreshView);
		return towerFloorItem;
	}

	private TowerBuffShowItem InitBuffItem()
	{
		return new TowerBuffShowItem();
	}

	private TowerStarsComplexItem InitTargetStarItem()
	{
		return new TowerStarsComplexItem();
	}

	private TowerMonsterItem InitMonsterItem()
	{
		return new TowerMonsterItem();
	}

	private TowerElementItem InitElementItem()
	{
		return new TowerElementItem();
	}

	private void RefreshView(int towerId, bool isLock)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		TowerId = towerId;
		TowerModel.Instance.CurrentSelectFloor = towerId;
		TowerConfig value = TowerClimbConfig.Instance.GetTowerInfo(towerId).Value;
		BuffShowLayout.RefreshByData(value.ShowBuffs());
		MonsterLayout.RefreshByData(value.ShowMonsters(), () =>
		{
			GetItem(14).SetAnchorOffsetY(0f);
		});
		if (value.RecommendElement() != null && value.RecommendElement().Length != 0)
		{
			UUIItem? item = GetItem(12);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			ElementLayout.RefreshByData(value.RecommendElement());
		}
		else
		{
			UUIItem? item2 = GetItem(12);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
		}
		List<(bool, TowerTarget)> list = new List<(bool, TowerTarget)>();
		List<int> floorStarsIndex = TowerModel.Instance.GetFloorStarsIndex(towerId);
		IReadOnlyList<int> readOnlyList = value.TargetConfig();
		for (int num = 0; num < 3; num++)
		{
			if (num < readOnlyList.Count)
			{
				Nullable targetConfig = TowerClimbConfig.Instance.GetTargetConfig(readOnlyList[num]);
				(bool, TowerTarget) item3 = (floorStarsIndex?.Contains(num) ?? false, targetConfig.Value);
				list.Add(item3);
			}
		}
		TargetStarLayout.RefreshByData(list);
		GetText(5).SetText(value.Cost.ToString(), true);
		GetItem(9).SetUIActive(!isLock);
		GetItem(10).SetUIActive(isLock);
		SetTextureByPath(value.BgPath, GetTexture(8));
		TowerFloorInfo floorData = TowerModel.Instance.GetFloorData(TowerId);
		if (floorData == null || floorData.Formation.Count == 0)
		{
			((ULGUIBehaviour)GetButton(6)).RootUIComp.Get().SetUIActive(false);
		}
		else
		{
			((ULGUIBehaviour)GetButton(6)).RootUIComp.Get().SetUIActive(true);
		}
		bool haveChallengeFloor = TowerModel.Instance.GetHaveChallengeFloor(TowerId);
		LevelSequencePlayer?.StopCurrentSequence(needEvent: false, toLastFrame: true);
		if (!HavePlaySwitchSequence.Contains(TowerId) && !haveChallengeFloor)
		{
			LevelSequencePlayer?.PlayLevelSequenceByName("BuffShow");
			HavePlaySwitchSequence.Add(TowerId);
		}
		LevelSequencePlayer?.PlayLevelSequenceByName("Switch");
		GetItem(15).SetUIActive(floorData?.IsQuickPass ?? false);
	}

	private void OnClickResetBtn()
	{
		UiManager.Instance.OpenView(EUiViewName.TowerResetView, TowerId);
	}

	private void OnClickChallengeBtn()
	{
		TowerModel.Instance.OpenTowerFormationView(TowerId);
	}
}
