using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeTalentTreeNodeItem : UiPanelBase
{
	private class EComponentDefine
	{
		public const int ItemDashedLineUp = 0;

		public const int ItemDashedLineDown = 1;

		public const int ItemSolidLineUp = 2;

		public const int ItemSolidLineDown = 3;

		public const int Toggle = 4;

		public const int ItemLock = 5;

		public const int ItemUnlock = 6;

		public const int SpriteIcon = 7;

		public const int ItemNode = 8;

		public const int ItemMidLineDashed = 9;

		public const int ItemMidLineSolid = 10;

		public const int ItemLevelUpIcon = 11;

		public const int ItemLoopAnim = 12;

		public const int TexIcon = 13;
	}

	private RoguelikeTalentTreeNodeData? Data;

	private LevelSequencePlayer? SequencePlayer;

	private bool NodeUnlockStateCache = true;

	protected override void OnRegisterComponent()
	{
		int num = 14;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action<EToggleState>(OnClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		SequencePlayer = new LevelSequencePlayer(RootItem);
		GetItem(2).SetUIActive(true);
		GetItem(0).SetUIActive(false);
		GetItem(3).SetUIActive(true);
		GetItem(1).SetUIActive(false);
		GetItem(10).SetUIActive(true);
		GetItem(9).SetUIActive(false);
	}

	protected override void OnBeforeShow()
	{
		EventSystem.Instance.Add<int>(EEventName.RoguelikeTalentLevelUp, OnSkillLevelUp);
	}

	protected override void OnBeforeHide()
	{
		EventSystem.Instance.Remove(EEventName.RoguelikeTalentLevelUp, (Delegate)new Action<int>(OnSkillLevelUp));
	}

	protected override void OnBeforeDestroy()
	{
		if (Data != null)
		{
			Data.SetNodeToggleState = null;
		}
	}

	private void OnSkillLevelUp(int skillId)
	{
		if (Data != null)
		{
			Refresh(Data);
		}
	}

	public void Refresh(RoguelikeTalentTreeNodeData data)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		Data.SetNodeToggleState = SetToggleState;
		bool isLock = data.State == ETalentTreeNodeState.Lock;
		bool flag = data.State == ETalentTreeNodeState.Unlock;
		bool flag2 = data.State == ETalentTreeNodeState.Active;
		bool flag3 = data.CanAfford();
		RefreshIsLock(isLock);
		GetItem(11).SetUIActive(flag & flag3);
		GetItem(12).SetUIActive(flag & flag3);
		RogueTalentTreeDesc descConfig = data.DescConfig;
		string talentIcon = descConfig.TalentIcon;
		bool flag4 = talentIcon.Contains("Atlas");
		UUITexture texture = GetTexture(13);
		((UUIItem)texture).SetUIActive(!flag4);
		UUISprite sprite = GetSprite(7);
		((UUIItem)sprite).SetUIActive(flag4);
		if (flag4)
		{
			bool flag5 = !flag2;
			Nullable val = ((UUIItem)sprite).changeColor;
			((UUIItem)sprite).SetChangeColor(flag5, ref val);
			SetSpriteByPath(talentIcon, sprite, setSize: false);
		}
		else
		{
			bool flag6 = !flag2;
			Nullable val = ((UUIItem)texture).changeColor;
			((UUIItem)texture).SetChangeColor(flag6, ref val);
			SetTextureByPath(talentIcon, texture);
		}
		string sequenceName = (flag2 ? "Loop" : "Start1");
		SequencePlayer.PlayLevelSequenceByName(sequenceName);
		if (flag2 && !NodeUnlockStateCache)
		{
			SequencePlayer.PlayLevelSequenceByName("Start2");
		}
		NodeUnlockStateCache = flag2;
	}

	private void RefreshIsLock(bool isLock)
	{
		GetItem(5).SetUIActive(isLock);
		GetItem(6).SetUIActive(!isLock);
	}

	public UUIItem GetUpLine()
	{
		return GetItem(2);
	}

	public UUIItem GetDownLine()
	{
		return GetItem(3);
	}

	public UUIItem GetMidLine()
	{
		return GetItem(10);
	}

	public List<UUIItem> GetAllLines()
	{
		int num = 3;
		List<UUIItem> list = new List<UUIItem>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<UUIItem> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = GetItem(2);
		num2++;
		span[num2] = GetItem(3);
		num2++;
		span[num2] = GetItem(10);
		return list;
	}

	public void SetNodeActive(bool isActive)
	{
		GetItem(8).SetUIActive(isActive);
	}

	private void OnClick(EToggleState toggleState)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		if (Data != null)
		{
			RoguelikeModel.Instance.GetTalentTreeViewModel().OnClickNode?.Invoke((int)toggleState == 1, Data);
		}
	}

	private void SetToggleState(bool isSelected, bool bFireEvent)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(4).SetToggleState((EToggleState)(isSelected ? 1 : 0), bFireEvent, false, false);
	}
}
