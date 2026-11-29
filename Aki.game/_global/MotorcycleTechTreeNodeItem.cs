using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class MotorcycleTechTreeNodeItem : GridProxyAbstract<MotorTechTreeNode>
{
	private class EMotorTreeNodeItemComponent
	{
		public const int TogItem = 0;

		public const int ActivateBgItem = 1;

		public const int SprActivate = 2;

		public const int TexIconActivate = 3;

		public const int LockBgItem = 4;

		public const int TexIconLock = 5;

		public const int RedDotItem = 6;

		public const int LockItem = 7;

		public const int LevelLayout = 8;
	}

	public MotorTechTreeNode? Node;

	private GenericLayout<MotorcycleTechTreeLevelItem, IMotorTechLevelPoint>? LevelLayout;

	private LevelSequencePlayer? SeqPlayer;

	private bool HasPlayedSequence;

	public Action<MotorTechTreeNode, UUIExtendToggle>? OnClickToggleBack;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIItem)),
			(2, typeof(UUISprite)),
			(4, typeof(UUIItem)),
			(3, typeof(UUITexture)),
			(5, typeof(UUITexture)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIHorizontalLayout))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnTechTreeNodeClick)) };
	}

	protected override void OnStart()
	{
		LevelLayout = new GenericLayout<MotorcycleTechTreeLevelItem, IMotorTechLevelPoint>((UUILayoutBase)(object)GetHorizontalLayout(8), InitLevelItem);
		SeqPlayer = new LevelSequencePlayer(RootItem);
	}

	protected override void OnBeforeShow()
	{
		if (Node != null)
		{
			SeqPlayer.StopSequenceByKey("Start");
			SeqPlayer.PlayLevelSequenceByName("Start");
		}
	}

	public void PlayNodeSequence()
	{
		if (!HasPlayedSequence)
		{
			SeqPlayer.StopSequenceByKey("Start");
			SeqPlayer.PlayLevelSequenceByName("Start");
			HasPlayedSequence = true;
		}
	}

	public void RefreshNodeData(MotorTechTreeNode? treeNode)
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		if (treeNode == null)
		{
			return;
		}
		Node = treeNode;
		Nullable motorTechConfig = MotorConfig.Instance.GetMotorTechConfig(treeNode.NodeId);
		if (!motorTechConfig.HasValue)
		{
			return;
		}
		EMotorTechTreeNodeStatus status = treeNode.Status;
		bool flag = status == EMotorTechTreeNodeStatus.Lock;
		bool flag2 = status == EMotorTechTreeNodeStatus.Activated;
		bool flag3 = status == EMotorTechTreeNodeStatus.CanUnlock;
		bool flag4 = MotorcycleDevelopModel.Instance.IsPreNodeActivated(treeNode);
		bool uIActive = flag || !flag4;
		UUIItem item = GetItem(1);
		UUISprite sprite = GetSprite(2);
		UUITexture texture = GetTexture(3);
		UUIItem item2 = GetItem(6);
		item.SetUIActive(false);
		((UUIItem)sprite).SetUIActive(false);
		Nullable val = ((UUIItem)texture).changeColor;
		((UUIItem)texture).SetChangeColor(false, ref val);
		item2.SetUIActive(false);
		GetItem(4).SetUIActive(uIActive);
		GetItem(7).SetUIActive(uIActive);
		bool flag5 = MotorcycleDevelopModel.Instance.CanUpgradeNode(treeNode);
		MotorTech value;
		if (flag3)
		{
			item.SetUIActive(true);
			((UUIItem)sprite).SetUIActive(false);
			item2.SetUIActive(flag4 & flag5);
		}
		else if (flag2)
		{
			int nodeLevel = treeNode.NodeLevel;
			value = motorTechConfig.Value;
			bool flag6 = nodeLevel >= value.GetTechLvArray().Length;
			item.SetUIActive(true);
			((UUIItem)sprite).SetUIActive(true);
			val = ((UUIItem)texture).changeColor;
			((UUIItem)texture).SetChangeColor(true, ref val);
			item2.SetUIActive(!flag6 & flag5);
		}
		int nodeLevel2 = treeNode.NodeLevel;
		List<IMotorTechLevelPoint> list = new List<IMotorTechLevelPoint>();
		int num = 0;
		while (true)
		{
			int num2 = num;
			value = motorTechConfig.Value;
			if (num2 >= value.GetTechLvArray().Length)
			{
				break;
			}
			MotorTechLevelPoint item3 = new MotorTechLevelPoint
			{
				TargetLevel = num + 1,
				CurLevel = nodeLevel2
			};
			list.Add(item3);
			num++;
		}
		value = motorTechConfig.Value;
		SetTextureByPath(value.Icon, GetTexture(3));
		value = motorTechConfig.Value;
		SetTextureByPath(value.Icon, GetTexture(5));
		LevelLayout.RefreshByData(list);
	}

	public override void Refresh(MotorTechTreeNode data, bool isSelected, int gridIndex)
	{
		RefreshNodeData(data);
	}

	private MotorcycleTechTreeLevelItem InitLevelItem()
	{
		return new MotorcycleTechTreeLevelItem();
	}

	public void SelectNode()
	{
		OnSelectTechTreeNode();
	}

	private void OnTechTreeNodeClick(EToggleState toggleState)
	{
		OnSelectTechTreeNode();
	}

	private void OnSelectTechTreeNode()
	{
		OnClickToggleBack?.Invoke(Node, GetExtendToggle(0));
	}
}
