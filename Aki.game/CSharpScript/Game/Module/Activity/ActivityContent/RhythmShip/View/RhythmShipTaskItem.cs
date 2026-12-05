using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip.View;

public class RhythmShipTaskItem : GridProxyAbstract<int>
{
	private int TaskId;

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem>? RewardScrollView;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIScrollViewWithScrollbarComponent)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (6, new Action(OnClickGetBtn)) };
	}

	protected override void OnStart()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(5)).RootUIComp.Get().SetUIActive(false);
		RewardScrollView = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(GetScrollViewWithScrollbar(3), () => new CommonItemSmallItemGrid());
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Invalid comparison between Unknown and I4
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Invalid comparison between Unknown and I4
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Invalid comparison between Unknown and I4
		Nullable rhythmShipTaskById = RhythmShipConfig.Instance.GetRhythmShipTaskById(data);
		if (!rhythmShipTaskById.HasValue)
		{
			return;
		}
		RhythmShipData activityData = RhythmShipModel.Instance.ActivityData;
		if (activityData != null)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(1);
			RhythmTask value = rhythmShipTaskById.Value;
			instance.SetLocalTextNew(text, value.TaskName);
			RewardConfig instance2 = RewardConfig.Instance;
			value = rhythmShipTaskById.Value;
			List<TItem> dropPackagePreviewItemList = instance2.GetDropPackagePreviewItemList(value.DropId);
			RewardScrollView?.RefreshByData(dropPackagePreviewItemList);
			value = rhythmShipTaskById.Value;
			ConditionTask value2;
			if (value.TaskType == 0)
			{
				activityData.TaskInfoMap.TryGetValue(data, out value2);
			}
			else
			{
				activityData.LimitTaskInfoMap.TryGetValue(data, out value2);
			}
			if (value2 != null)
			{
				TaskId = data;
				GetText(2).SetText(value2.Current + "/" + value2.Target, true);
				ConditionTaskState status = value2.Status;
				((ULGUIBehaviour)GetButton(6)).RootUIComp.Get().SetUIActive((int)status == 1);
				GetItem(7).SetUIActive((int)status == 0);
				GetItem(8).SetUIActive((int)status == 2);
			}
		}
	}

	private void OnClickGetBtn()
	{
		RhythmShipController.Instance.RhythmTaskOneKeyRewardRequest(TaskId);
	}
}
