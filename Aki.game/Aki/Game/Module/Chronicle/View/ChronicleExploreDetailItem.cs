using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.VillageInfr;
using UnrealEngine;

namespace Aki.Game.Module.Chronicle.View;

public class ChronicleExploreDetailItem : GridProxyAbstract<ExploreAreaItemData>
{
	private enum EChildType
	{
		RootToggle,
		LockIcon,
		Icon,
		Percent,
		Name,
		PanelVillageInfrTag,
		TextInfrTag
	}

	private ExploreAreaItemData? AreaItemData;

	public Action<int, ExploreAreaItemData>? OnDetailItemClicked;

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
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickToggleRoot));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).OnPointUpCallBackWithEventData.Bind((Action<EToggleState, ULGUIPointerEventData>)OnReportClick);
	}

	protected override void OnBeforeDestroy()
	{
		((FScriptDelegate)GetExtendToggle(0).OnPointUpCallBackWithEventData).Unbind();
	}

	public override void Refresh(ExploreAreaItemData data, bool isSelected, int gridIndex)
	{
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		AreaItemData = data;
		bool flag = data.IsUnlocked();
		UUIText text = GetText(4);
		UUIText text2 = GetText(3);
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(!flag);
		}
		UUISprite? sprite = GetSprite(2);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(flag);
		}
		((UUIItem)text2).SetUIActive(flag);
		if (flag)
		{
			SetSpriteByPath(data.Icon, GetSprite(2), setSize: false);
			text.ShowTextNew(data.GetNameId());
			if (data.IsPercent())
			{
				text2.SetText($"{data.GetProgress()}%", true);
			}
			else
			{
				text2.SetText($"{data.GetCurrentCount()}/{data.GetTotalCount()}", true);
			}
			bool flag2 = data.IsCompleted();
			bool flag3 = flag2;
			Nullable val = ((UUIItem)text).changeColor;
			((UUIItem)text).SetChangeColor(flag3, ref val);
			bool flag4 = flag2;
			val = ((UUIItem)text2).changeColor;
			((UUIItem)text2).SetChangeColor(flag4, ref val);
		}
		else
		{
			text.ShowTextNew(data.LockDescId);
			Nullable val = ((UUIItem)text).changeColor;
			((UUIItem)text).SetChangeColor(false, ref val);
		}
		EToggleState val2 = (EToggleState)(isSelected ? 1 : 0);
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState(val2, false, false, false);
		}
		RefreshVillageInfrTag();
	}

	private void RefreshVillageInfrTag()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Invalid comparison between Unknown and I4
		GetItem(5).SetUIActive(false);
		if (AreaItemData == null)
		{
			return;
		}
		Nullable exploreProgressConfigById = ExploreProgressConfig.Instance.GetExploreProgressConfigById(AreaItemData.ConfigId);
		if (!exploreProgressConfigById.HasValue)
		{
			return;
		}
		ExploreProgress value = exploreProgressConfigById.Value;
		if (value.TagType != 1)
		{
			return;
		}
		Nullable treeConfigByAreaId = VillageInfrConfig.Instance.GetTreeConfigByAreaId(AreaItemData.AreaId);
		if (treeConfigByAreaId.HasValue)
		{
			VillageInfrModel instance = VillageInfrModel.Instance;
			InfrV2TreeBuild value2 = treeConfigByAreaId.Value;
			IVillageInfrTreeData? treeData = instance.GetTreeData(value2.Id);
			if (treeData == null || (int)treeData.Status != 2)
			{
				GetItem(5).SetUIActive(true);
				GetText(6).ShowTextNew("VillageInfr_Tag");
			}
		}
	}

	private void OnReportClick(EToggleState _, ULGUIPointerEventData? eventData)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Invalid comparison between Unknown and I4
		if (AreaItemData == null || eventData == null)
		{
			return;
		}
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (((UUISelectableComponent)extendToggle).IsInteractable() && ((UUISelectableComponent)extendToggle).GetSelfInteractive())
		{
			USceneComponent dragComponent = eventData.dragComponent;
			if ((dragComponent == null || !((UnrealObject)dragComponent).IsValid()) && ((int)eventData.inputType != 0 || (int)eventData.mouseButtonType != 2))
			{
				LogReportController.Instance.LogReport(new ChronicleExploreClickLogEvent
				{
					i_area_id = AreaItemData.AreaId,
					i_explore_type = (int)AreaItemData.ExploreType
				});
			}
		}
	}

	private void OnClickToggleRoot(EToggleState toggleState)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)toggleState == 1 && AreaItemData != null)
		{
			OnDetailItemClicked?.Invoke(GridIndex, AreaItemData);
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)1, false, false, false);
		}
	}

	public override void OnDeselected(bool fireEvent)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)0, false, false, false);
		}
	}

	public UUIItem GetBtnRootItem()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)GetExtendToggle(0)).RootUIComp);
	}
}
