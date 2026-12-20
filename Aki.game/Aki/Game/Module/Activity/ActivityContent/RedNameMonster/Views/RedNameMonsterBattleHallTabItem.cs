using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.RedNameMonster.Views;

public class RedNameMonsterBattleHallTabItem : UiPanelBase
{
	private enum EComponents
	{
		TogSelf,
		PnlLevel01,
		PnlLevel02,
		PnlUnlock,
		PnlLock,
		PnlChecked,
		ItemRedDot
	}

	private int BossId;

	private ERedNameMonsterState TabState;

	private Action<int>? OnClickConfirm;

	public int GetBossId()
	{
		return BossId;
	}

	public RedNameMonsterBattleHallTabItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickToggleSelf));
		BtnBindInfo = list2;
	}

	public void DataInit(int bossId, Action<int> onClickConfirm)
	{
		BossId = bossId;
		OnClickConfirm = onClickConfirm;
		RefreshView();
	}

	public void RefreshView()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable redNameBossConfig = RedNameMonsterConfig.Instance.GetRedNameBossConfig(BossId);
		int tabState;
		if (redNameBossConfig.HasValue)
		{
			RedNameBoss value = redNameBossConfig.Value;
			tabState = (int)RedNameMonsterUtil.RedNameMonsterState(value.PlayId);
		}
		else
		{
			tabState = 1;
		}
		TabState = (ERedNameMonsterState)tabState;
		RefreshLevel();
		RefreshTabState();
		RefreshRedDot();
	}

	public void RefreshRedDot()
	{
		ActivityRedNameMonsterData myActivityData = ActivityRedNameMonsterController.Instance.MyActivityData;
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(myActivityData?.HasNewBossUnlockedRedDot(BossId) ?? false);
		}
	}

	private void RefreshLevel()
	{
		int item = RedNameMonsterUtil.GetBossLevelAndNeedCount(BossId).Level;
		UUIItem? item2 = GetItem(1);
		if (item2 != null)
		{
			item2.SetUIActive(item == 1);
		}
		UUIItem? item3 = GetItem(2);
		if (item3 != null)
		{
			item3.SetUIActive(item >= 2);
		}
	}

	private void RefreshTabState()
	{
		bool flag = TabState == ERedNameMonsterState.Checked;
		bool flag2 = !flag && !RedNameMonsterUtil.IsBossUnlocked(BossId);
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(!flag && !flag2);
		}
		UUIItem? item2 = GetItem(4);
		if (item2 != null)
		{
			item2.SetUIActive(flag2);
		}
		UUIItem? item3 = GetItem(5);
		if (item3 != null)
		{
			item3.SetUIActive(flag);
		}
	}

	public void SetSelected(bool selected)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)(selected ? 1 : 0), false, false, false);
		}
	}

	private void OnClickToggleSelf(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			OnClickConfirm?.Invoke(BossId);
		}
	}
}
