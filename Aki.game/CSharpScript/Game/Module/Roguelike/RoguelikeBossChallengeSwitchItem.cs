using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeBossChallengeSwitchItem : UiPanelBase
{
	private class EComponents
	{
		public const int BtnSwitchL = 0;

		public const int BtnSwitchR = 1;

		public const int TxtBossName = 2;

		public const int PnlPagePointLayout = 3;

		public const int UiItemPagePoint = 4;
	}

	private Action<ERoguelikeBossChallengeSwitchDirection>? OnBossChangedCallback;

	private GenericLayout<RoguelikeBossChallengePagePointItem, bool>? PagePointLayout;

	private List<int> BossIdList = new List<int>();

	private int CurrentIndex;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnBtnSwitchLeftClick));
		num++;
		span2[num] = (1, new Action(OnBtnSwitchRightClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		PagePointLayout = new GenericLayout<RoguelikeBossChallengePagePointItem, bool>((UUILayoutBase)(object)GetHorizontalLayout(3), CreatePagePointItem);
	}

	protected override void OnBeforeDestroy()
	{
		OnBossChangedCallback = null;
		PagePointLayout = null;
		BossIdList = new List<int>();
	}

	public void SetOnBossChangedCallback(Action<ERoguelikeBossChallengeSwitchDirection> callback)
	{
		OnBossChangedCallback = callback;
	}

	public void RefreshBossList(List<int> idList)
	{
		BossIdList = idList;
		CurrentIndex = 0;
		RefreshSwitchButtonVisible();
		RefreshPagePointLayout();
		RefreshBossName();
	}

	public void SetSelectedIndex(int index)
	{
		if (index >= 0 && index < BossIdList.Count)
		{
			CurrentIndex = index;
			RefreshSwitchButtonVisible();
			PagePointLayout?.SelectGridProxy(CurrentIndex, fireEvent: true);
			RefreshBossName();
		}
	}

	public int GetCurrentIndex()
	{
		return CurrentIndex;
	}

	public int GetCurrentBossId()
	{
		if (CurrentIndex >= 0 && CurrentIndex < BossIdList.Count)
		{
			return BossIdList[CurrentIndex];
		}
		return 0;
	}

	private void RefreshSwitchButtonVisible()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		bool uIActive = BossIdList.Count > 1;
		((ULGUIBehaviour)GetButton(0)).RootUIComp.Get().SetUIActive(uIActive);
		((ULGUIBehaviour)GetButton(1)).RootUIComp.Get().SetUIActive(uIActive);
	}

	private void RefreshBossName()
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentIndex >= 0 && CurrentIndex < BossIdList.Count)
		{
			int id = BossIdList[CurrentIndex];
			Nullable val = RoguelikeConfig.Instance?.GetRogueTowerConfig(id);
			if (val.HasValue)
			{
				LguiUtil instance = LguiUtil.Instance;
				UUIText? text = GetText(2);
				RogueTower value = val.Value;
				instance.SetLocalTextNew(text, value.Name);
			}
		}
	}

	private void RefreshPagePointLayout()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		bool flag = BossIdList.Count > 1;
		((ULGUIBehaviour)GetHorizontalLayout(3)).RootUIComp.Get().SetUIActive(flag);
		if (flag)
		{
			List<bool> list = new List<bool>();
			for (int i = 0; i < BossIdList.Count; i++)
			{
				list.Add(i == CurrentIndex);
			}
			PagePointLayout?.RefreshByData(list, () =>
			{
				PagePointLayout?.SelectGridProxy(CurrentIndex, fireEvent: true);
			});
		}
	}

	private RoguelikeBossChallengePagePointItem CreatePagePointItem()
	{
		return new RoguelikeBossChallengePagePointItem();
	}

	private void OnBtnSwitchLeftClick()
	{
		if (BossIdList.Count > 1)
		{
			CurrentIndex = (CurrentIndex - 1 + BossIdList.Count) % BossIdList.Count;
			PagePointLayout?.SelectGridProxy(CurrentIndex, fireEvent: true);
			RefreshBossName();
			OnBossChangedCallback?.Invoke(ERoguelikeBossChallengeSwitchDirection.Left);
		}
	}

	private void OnBtnSwitchRightClick()
	{
		if (BossIdList.Count > 1)
		{
			CurrentIndex = (CurrentIndex + 1) % BossIdList.Count;
			PagePointLayout?.SelectGridProxy(CurrentIndex, fireEvent: true);
			RefreshBossName();
			OnBossChangedCallback?.Invoke(ERoguelikeBossChallengeSwitchDirection.Right);
		}
	}
}
