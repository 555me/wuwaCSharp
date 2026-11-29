using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

internal class MemoryFragmentTabItem : GridProxyAbstract<TabItemData>
{
	private class ETabItem
	{
		public const int TabToggle = 0;

		public const int NumText = 1;

		public const int NameText = 2;

		public const int DoneSprite = 3;

		public const int RedDot = 4;

		public const int HaveItem = 5;

		public const int NoneItem = 6;

		public const int TextNumNone = 7;
	}

	private TabItemData? Data;

	private LevelSequencePlayer? LevelSequencePlayer;

	private bool SelectState;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnTabToggleClick));
		BtnBindInfo = list2;
	}

	private void OnTabToggleClick(EToggleState toggleState)
	{
		if (Data != null)
		{
			Data.TabCallBack(GridIndex);
		}
	}

	private LevelSequencePlayer GetLevelSequencePlayer()
	{
		if (LevelSequencePlayer == null)
		{
			LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		}
		return LevelSequencePlayer;
	}

	public override void Refresh(TabItemData data, bool isSelected, int gridIndex)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		bool flag = GridIndex == data.GetCurrentSelectTabIndex();
		EToggleState val = (EToggleState)(flag ? 1 : 0);
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState(val, false, false, false);
		}
		if (data.FragmentCollectData != null)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(7), data.FragmentCollectData.GetTitle());
			LguiUtil.Instance.SetLocalTextNew(GetText(2), data.FragmentCollectData.GetTitle());
			UUIItem? item = GetItem(3);
			if (item != null)
			{
				item.SetUIActive(data.FragmentCollectData.GetIfGetReward());
			}
			RefreshRedDot();
			RefreshHaveItem();
			RefreshNoneItem();
			RefreshNumText();
			if (SelectState != flag)
			{
				RefreshToggleAnimation(val);
			}
			SelectState = flag;
		}
	}

	private void RefreshToggleAnimation(EToggleState targetState)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		string text = (((int)targetState == 1) ? "Select" : "Unselect");
		TabItemData? data = Data;
		if (data != null && data.NeedSwitchAnimation)
		{
			LevelSequencePlayer levelSequencePlayer = GetLevelSequencePlayer();
			if (levelSequencePlayer.GetCurrentSequence() == text)
			{
				levelSequencePlayer?.ReplaySequenceByKey(text);
			}
			else
			{
				levelSequencePlayer?.PlaySequencePurely(text);
			}
		}
		else
		{
			LevelSequencePlayer levelSequencePlayer2 = GetLevelSequencePlayer();
			levelSequencePlayer2?.StopSequenceByKey("Select");
			levelSequencePlayer2?.PlaySequencePurely(text);
			levelSequencePlayer2.StopSequenceByKey(text, needEvent: false, toLastFrame: true);
		}
	}

	private void RefreshNumText()
	{
		if (Data?.FragmentCollectData == null)
		{
			return;
		}
		if (Data.FragmentCollectData.GetIfUnlock())
		{
			string text = (GridIndex + 1).ToString().PadLeft(2, '0');
			UUIText? text2 = GetText(1);
			if (text2 != null)
			{
				text2.SetText(text, true);
			}
		}
		else
		{
			UUIText? text3 = GetText(1);
			if (text3 != null)
			{
				text3.SetText("", true);
			}
		}
	}

	private void RefreshHaveItem()
	{
		if (Data?.FragmentCollectData != null)
		{
			bool ifUnlock = Data.FragmentCollectData.GetIfUnlock();
			UUIItem? item = GetItem(5);
			if (item != null)
			{
				item.SetUIActive(ifUnlock);
			}
		}
	}

	private void RefreshNoneItem()
	{
		if (Data?.FragmentCollectData != null)
		{
			bool uIActive = !Data.FragmentCollectData.GetIfUnlock();
			UUIItem? item = GetItem(6);
			if (item != null)
			{
				item.SetUIActive(uIActive);
			}
		}
	}

	private void RefreshRedDot()
	{
		if (Data?.FragmentCollectData != null)
		{
			RedDotController.Instance.UnBindGivenUi(ERedDotName.FragmentMemoryReward, GetItem(4), Data.FragmentCollectData.GetId());
			RedDotController.Instance.BindRedDot(ERedDotName.FragmentMemoryReward, GetItem(4), null, Data.FragmentCollectData.GetId());
		}
	}
}
