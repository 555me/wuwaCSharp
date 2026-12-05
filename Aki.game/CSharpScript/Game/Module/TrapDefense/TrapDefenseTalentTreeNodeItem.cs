using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseTalentTreeNodeItem : UiPanelBase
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
	}

	private TrapDefenseTalentTreeNodeData Data;

	private LevelSequencePlayer SeqPlayer;

	private bool NodeUnlockStateCache = true;

	protected override void OnRegisterComponent()
	{
		int num = 13;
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
		TrapDefenseModel.Instance.ViewModelTalentTree.AddDelegateOnNodeSelect(OnSelectedNodeChange);
		SeqPlayer = new LevelSequencePlayer(RootItem);
	}

	protected override void OnBeforeDestroy()
	{
		TrapDefenseModel.Instance.ViewModelTalentTree.RemoveDelegateOnNodeSelect(OnSelectedNodeChange);
	}

	public void Refresh(TrapDefenseTalentTreeNodeData data)
	{
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		GetItem(5).SetUIActive(!data.IsUnlock);
		GetItem(6).SetUIActive(Data.IsUnlock);
		bool flag = TrapDefenseModel.Instance.TalentTreeData.CanNodeUnlock(Data);
		bool flag2 = TrapDefenseModel.Instance.TalentTreeData.CanNodeAfford(Data);
		GetItem(11).SetUIActive((flag & flag2) && !data.IsUnlock);
		GetItem(12).SetUIActive((flag & flag2) && !data.IsUnlock);
		UUISprite sprite = GetSprite(7);
		bool flag3 = !data.IsUnlock;
		Nullable val = ((UUIItem)sprite).changeColor;
		((UUIItem)sprite).SetChangeColor(flag3, ref val);
		SetSpriteByPath(data.Icon, sprite, setSize: false);
		string sequenceName = (data.IsUnlock ? "Loop" : "Start1");
		SeqPlayer.PlayLevelSequenceByName(sequenceName);
		if (data.IsUnlock && !NodeUnlockStateCache)
		{
			SeqPlayer.PlayLevelSequenceByName("Start2");
		}
		NodeUnlockStateCache = data.IsUnlock;
	}

	public (UUIItem, UUIItem) GetUpLines()
	{
		return (GetItem(2), GetItem(0));
	}

	public (UUIItem, UUIItem) GetDownLines()
	{
		return (GetItem(3), GetItem(1));
	}

	public (UUIItem, UUIItem) GetMidLines()
	{
		return (GetItem(10), GetItem(9));
	}

	public UUIItem[] GetAllLines()
	{
		return new UUIItem[6]
		{
			GetItem(2),
			GetItem(0),
			GetItem(3),
			GetItem(1),
			GetItem(9),
			GetItem(10)
		};
	}

	public void SetNodeActive(bool isActive)
	{
		GetItem(8).SetUIActive(isActive);
	}

	private void OnClick(EToggleState state)
	{
		TrapDefenseModel.Instance.ViewModelTalentTree.SelectNode(Data, shouldScroll: false);
	}

	private void OnSelectedNodeChange(TrapDefenseTalentTreeNodeData node, bool _)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (node == Data)
		{
			GetExtendToggle(4).SetToggleState((EToggleState)1, false, false, false);
		}
		else
		{
			GetExtendToggle(4).SetToggleState((EToggleState)0, false, false, false);
		}
	}
}
