using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.DreamLink;

public class DreamLinkBossInstanceItem : GridProxyAbstract<DreamLinkBossInstanceData>
{
	private class EComponents
	{
		public const int Toggle = 0;

		public const int TxtTitleB = 1;

		public const int TxtScoreB = 2;

		public const int PanelDoneB = 3;

		public const int PanelLockB = 4;

		public const int RedDotB = 5;

		public const int TxtTitleA = 6;

		public const int PanelDoneA = 7;

		public const int PanelLockA = 8;

		public const int RedDotA = 9;
	}

	protected DreamLinkBossInstanceData? InstData;

	protected DreamLinkData? ActivityDataBase;

	public Action<DreamLinkBossInstanceData, int>? ToggleFunction;

	protected override void OnRegisterComponent()
	{
		int num = 10;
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
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(ToggleFunctionInternal));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		GetItem(3).SetUIActive(false);
		GetItem(7).SetUIActive(false);
		ActivityDataBase = DreamLinkController.Instance.GetCurrentActivityData();
	}

	protected override void OnBeforeDestroy()
	{
	}

	public override void Refresh(DreamLinkBossInstanceData data, bool isSelected, int gridIndex)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		InstData = data;
		Nullable rogueBossInstanceConfig = DreamLinkConfig.Instance.GetRogueBossInstanceConfig(data.TypeId);
		RogueBossInstance value = rogueBossInstanceConfig.Value;
		if (!StringUtils.IsEmpty(value.InstTitle))
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(1);
			value = rogueBossInstanceConfig.Value;
			instance.SetLocalTextNew(text, value.InstTitle);
		}
		UUIText? text2 = GetText(6);
		value = rogueBossInstanceConfig.Value;
		text2.SetText(value.InstNumber, true);
		if (data.IsUnlock)
		{
			if (data.Score > 0)
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(2), "DaMaoScore_Normal", new _003C_003Ez__ReadOnlySingleElementList<object>(data.Score));
			}
			else
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(2), "DaMaoScore_Unfinish");
			}
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(2), "DaMaoFushua_Level_Unlock");
		}
		GetItem(4).SetUIActive(!data.IsUnlock);
		GetItem(8).SetUIActive(!data.IsUnlock);
		RefreshRedDot();
	}

	public override void OnSelected(bool fireEvent)
	{
		SetToggleSelected(bOn: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetToggleSelected(bOn: false);
	}

	private void RefreshRedDot()
	{
		bool bossInstRedDotState = ActivityDataBase.GetBossInstRedDotState(InstData.InstId);
		GetItem(5).SetUIActive(bossInstRedDotState);
		GetItem(9).SetUIActive(bossInstRedDotState);
	}

	private void SetToggleSelected(bool bOn)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)(bOn ? 1 : 0), true, false, false);
	}

	private void ToggleFunctionInternal(EToggleState toggleState)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)toggleState == 1)
		{
			ActivityDataBase.SaveBossInstRedDotState(InstData.InstId);
			RefreshRedDot();
			ToggleFunction?.Invoke(InstData, GridIndex);
		}
	}

	public override object GetKey(DreamLinkBossInstanceData data, int displayIndex)
	{
		return InstData.InstId;
	}
}
