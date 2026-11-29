using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.BossRush;

internal class BossRushMainViewScrollItem : GridProxyAbstract<BossRushLevelDetailInfo>
{
	private class EBossRushMainViewScrollItemComponent
	{
		public const int MonsterTexture = 0;

		public const int LockPanelItem = 1;

		public const int UnLockPanelItem = 2;

		public const int ScoreText = 3;

		public const int UnlockTime = 4;

		public const int Button = 5;

		public const int LockTexture = 6;

		public const int UnFinishItem = 7;
	}

	private BossRushLevelDetailInfo? CurrentData;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUITexture));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (5, new Action(OnClickButton));
		BtnBindInfo = list2;
	}

	private void OnClickButton()
	{
		BossRushLevelDetailInfo? currentData = CurrentData;
		if (currentData == null || !currentData.GetUnLockState())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("BossRushLevelLock");
			return;
		}
		BossRushTeamInfo bossRushTeamInfoByActivityId = BossRushModel.Instance.GetBossRushTeamInfoByActivityId(BossRushModel.Instance.CurrentSelectActivityId);
		bossRushTeamInfoByActivityId.Clear();
		bossRushTeamInfoByActivityId.SetCurrentSelectLevel(CurrentData);
		BossRushModel.Instance.CurrentSelectLevelDetailData = CurrentData;
		BossRushModel.Instance.CurrentTeamInfo = CurrentData.ConvertToTeamInfo();
		EventSystem.Instance.Emit(EEventName.RequestChangeBossRushView, EUiTabViewName.BossRushLevelDetailView);
	}

	public override void Refresh(BossRushLevelDetailInfo data, bool isSelected, int gridIndex)
	{
		CurrentData = data;
		RefreshLockState(data);
		RefreshScore(data);
		RefreshUnlockTime(data);
		RefreshMonsterTexture(data);
	}

	private void RefreshMonsterTexture(BossRushLevelDetailInfo data)
	{
		SetTextureByPath(data.GetMonsterTexturePath(), GetTexture(0));
		UUITexture texture = GetTexture(6);
		((UUIItem)texture).SetUIActive(!data.GetUnLockState());
		SetTextureByPath(data.GetMonsterTexturePath(), texture);
	}

	private void RefreshLockState(BossRushLevelDetailInfo data)
	{
		bool unLockState = data.GetUnLockState();
		GetItem(1).SetUIActive(unLockState);
		GetItem(2).SetUIActive(!unLockState);
	}

	private void RefreshScore(BossRushLevelDetailInfo data)
	{
		if (data.GetUnLockState())
		{
			int score = data.GetScore();
			bool flag = score > 0;
			UUIText? text = GetText(3);
			((UUIItem)text).SetUIActive(flag);
			text.SetText(score.ToString(), true);
			GetItem(7).SetUIActive(!flag);
		}
	}

	private void RefreshUnlockTime(BossRushLevelDetailInfo data)
	{
		if (!data.GetUnLockState())
		{
			GetText(4).SetText(data.GetUnlockTimeText(), true);
		}
	}

	public UUIItem GetButtonItem()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(5);
		Nullable val = ((button != null) ? new Nullable(((ULGUIBehaviour)button).RootUIComp) : ((Nullable)null));
		if (!val.HasValue)
		{
			return null;
		}
		return TWeakObjectPtr<UUIItem>.op_Implicit(val.GetValueOrDefault());
	}
}
