using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class FishingTechNodeItem : UiPanelBase
{
	private class EComponentDefine
	{
		public const int Toggle = 0;

		public const int IconTexture = 1;

		public const int LockItem = 2;

		public const int RedDotItem = 3;
	}

	private IFishingTechNode? Node;

	public Action<IFishingTechNode, UUIExtendToggle>? OnClickToggleBack;

	public IFishingTechNode? CurrentNode => Node;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		EventSystem.Instance.Add<int>(EEventName.OnFishingTechNodeRefresh, OnFishingTechNodeRefresh);
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.OnUndeterminedClicked.Add((Action)OnClickToggleOnUndetermined);
		}
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnFishingTechNodeRefresh, (Delegate)new Action<int>(OnFishingTechNodeRefresh));
		RedDotController.Instance.UnBindGivenUi(ERedDotName.FishingNormalTechNode, GetItem(3), Node.ConfigId);
	}

	private void OnClickToggle(EToggleState toggleState)
	{
		OnClickToggleBack?.Invoke(Node, GetExtendToggle(0));
	}

	private void OnClickToggleOnUndetermined()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)1, false, false, false);
		OnClickToggleBack?.Invoke(Node, GetExtendToggle(0));
	}

	private void OnFishingTechNodeRefresh(int nodeId)
	{
		IFishingTechNode? node = Node;
		if (node == null || node.ConfigId != nodeId)
		{
			IFishingTechNode? node2 = Node;
			if (node2 == null || node2.PreNode != nodeId)
			{
				return;
			}
		}
		RefreshNode(Node);
		EventSystem.Instance.Emit(EEventName.OnFishingTechNodeRedDotRefresh, Node.ConfigId);
	}

	public void SelectNode()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)1, false, false, false);
		OnClickToggleBack?.Invoke(Node, GetExtendToggle(0));
	}

	public void RefreshNode(IFishingTechNode node)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		if (node != null)
		{
			if (Node != null)
			{
				RedDotController.Instance.UnBindGivenUi(ERedDotName.FishingNormalTechNode, GetItem(3), Node.ConfigId);
			}
			Node = node;
			FishingTech fishingTechById = FishingConfig.Instance.GetFishingTechById(Node.ConfigId);
			SetTextureByPath(fishingTechById.Icon, GetTexture(1));
			bool nodePreNodeUnlock = FishingModel.Instance.GetNodePreNodeUnlock(Node.ConfigId);
			GetItem(2).SetUIActive(!nodePreNodeUnlock);
			if (!FishingModel.Instance.GetFishingTechUnlock(Node.ConfigId))
			{
				GetExtendToggle(0).SetToggleState((EToggleState)2, false, false, false);
			}
			else
			{
				GetExtendToggle(0).SetToggleState((EToggleState)0, false, false, false);
			}
			RedDotController.Instance.BindRedDot(ERedDotName.FishingNormalTechNode, GetItem(3), null, Node.ConfigId);
			EventSystem.Instance.Emit(EEventName.OnFishingTechNodeRedDotRefresh, Node.ConfigId);
		}
	}
}
