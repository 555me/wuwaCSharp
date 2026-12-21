using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class FishingRoleTechItem : GridProxyAbstract<IFishingTechNode>
{
	private class EComponentDefine
	{
		public const int NameText = 0;

		public const int DesText = 1;

		public const int LockItem = 2;

		public const int EnableItem = 3;

		public const int MaxItem = 4;

		public const int IconTexture = 5;

		public const int Toggle = 6;

		public const int TechLevelText = 7;

		public const int RedDotItem = 8;

		public const int ScrollViewBar = 9;
	}

	public Action<IFishingTechNode, UUIExtendToggle>? OnClickToggleBack;

	public IFishingTechNode? Node;

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIScrollbarComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (6, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		GetItem(3).SetUIActive(false);
	}

	public override void Refresh(IFishingTechNode data, bool isSelected, int gridIndex)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		FishingTech fishingTechById = FishingConfig.Instance.GetFishingTechById(data.ConfigId);
		if (Node != null)
		{
			RedDotController.Instance.UnBindGivenUi(ERedDotName.FishingRoleTechNode, GetItem(8));
		}
		Node = data;
		GetScrollScrollbar(9).SetValue(0f, true);
		EventSystem.Instance.Emit(EEventName.OnFishingTechNodeRedDotRefresh, Node.ConfigId);
		RedDotController.Instance.BindRedDot(ERedDotName.FishingRoleTechNode, GetItem(8), null, Node.ConfigId);
		SetTextureByPath(fishingTechById.Icon, GetTexture(5));
		LguiUtil.Instance.SetLocalTextNew(GetText(0), fishingTechById.Name);
		int techNodeCurrentLevel = FishingModel.Instance.GetTechNodeCurrentLevel(data.ConfigId);
		LguiUtil.Instance.SetLocalTextNew(GetText(7), "PrefabTextItem_3692737534_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(techNodeCurrentLevel));
		int effectLength = fishingTechById.EffectLength;
		if (techNodeCurrentLevel >= effectLength)
		{
			GetItem(4).SetUIActive(true);
			GetItem(2).SetUIActive(false);
			int techEffectId = fishingTechById.Effect(effectLength - 1);
			FishingTechEffect fishingTechEffectById = FishingConfig.Instance.GetFishingTechEffectById(techEffectId);
			LguiUtil.Instance.SetLocalTextNew(GetText(1), fishingTechEffectById.Desc, fishingTechEffectById.ShowParams());
			return;
		}
		GetItem(4).SetUIActive(false);
		bool nodePreNodeUnlock = FishingModel.Instance.GetNodePreNodeUnlock(Node.ConfigId);
		GetItem(2).SetUIActive(!nodePreNodeUnlock);
		int techEffectId2 = fishingTechById.Effect(techNodeCurrentLevel);
		FishingTechEffect fishingTechEffectById2 = FishingConfig.Instance.GetFishingTechEffectById(techEffectId2);
		if (techNodeCurrentLevel == 0)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(1), fishingTechEffectById2.Desc, fishingTechEffectById2.ShowParams());
			return;
		}
		int techEffectId3 = fishingTechById.Effect(techNodeCurrentLevel - 1);
		FishingTechEffect fishingTechEffectById3 = FishingConfig.Instance.GetFishingTechEffectById(techEffectId3);
		List<string> list = new List<string>();
		int showParamsLength = fishingTechEffectById3.ShowParamsLength;
		for (int i = 0; i < showParamsLength; i++)
		{
			string item = fishingTechEffectById3.ShowParams(i) + "->" + fishingTechEffectById2.ShowParams(i);
			list.Add(item);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(1), fishingTechEffectById2.Desc, list.ToArray());
	}

	protected override void OnBeforeDestroy()
	{
		RedDotController.Instance.UnBindGivenUi(ERedDotName.FishingRoleTechNode, GetItem(8), Node.ConfigId);
	}

	private void OnClickToggle(EToggleState toggleState)
	{
		OnClickToggleBack?.Invoke(Node, GetExtendToggle(6));
	}

	public void SelectToggle()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		OnClickToggleBack?.Invoke(Node, GetExtendToggle(6));
		GetExtendToggle(6).SetToggleState((EToggleState)1, false, false, false);
	}

	public void SetSelectState(bool isSelect)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(6).SetToggleState((EToggleState)(isSelect ? 1 : 0), false, false, false);
	}
}
