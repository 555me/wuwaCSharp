using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class SurvivorsRewardTaskItem : GridProxyAbstract<ActivityTaskData>
{
	private ActivityTaskData? TaskData;

	public Action OnGetBtnClick = () =>
	{
	};

	private GenericLayout<CommonItemSmallItemGrid, TItem>? RewardScroll;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIHorizontalLayout)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIText)),
			(6, typeof(UUISprite)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(4, new Action(OnGetBtnClickInternal)),
			(8, new Action(OnJumpBtnClick))
		};
	}

	protected override void OnStart()
	{
		RewardScroll = new GenericLayout<CommonItemSmallItemGrid, TItem>((UUILayoutBase)(object)GetHorizontalLayout(2), CreateRewardItem);
	}

	private CommonItemSmallItemGrid CreateRewardItem()
	{
		return new CommonItemSmallItemGrid();
	}

	public override void Refresh(ActivityTaskData taskData, bool isSelected, int gridIndex)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		TaskData = taskData;
		Nullable survivorsTask = SurvivorsRogueConfig.Instance.GetSurvivorsTask(taskData.Id);
		if (!survivorsTask.HasValue)
		{
			return;
		}
		RewardConfig instance = RewardConfig.Instance;
		SurvivorsTask value = survivorsTask.Value;
		List<TItem> dropPackagePreviewItemList = instance.GetDropPackagePreviewItemList(value.DropId);
		RewardScroll.RefreshByData(dropPackagePreviewItemList);
		bool uIActive = taskData.Status == EActivityTaskState.FinishedAndClaimed;
		bool uIActive2 = taskData.Status == EActivityTaskState.FinishedAndUnclaimed;
		bool flag = taskData.Status == EActivityTaskState.Active;
		((ULGUIBehaviour)GetButton(4)).RootUIComp.Get().SetUIActive(uIActive2);
		GetItem(7).SetUIActive(uIActive2);
		((UUIItem)GetSprite(6)).SetUIActive(uIActive);
		UUIText? text = GetText(5);
		int uIActive3;
		if (flag)
		{
			value = survivorsTask.Value;
			uIActive3 = ((value.JumpId == 0) ? 1 : 0);
		}
		else
		{
			uIActive3 = 0;
		}
		((UUIItem)text).SetUIActive((byte)uIActive3 != 0);
		UUIButtonComponent button = GetButton(8);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			int uIActive4;
			if (flag)
			{
				value = survivorsTask.Value;
				uIActive4 = ((value.JumpId > 0) ? 1 : 0);
			}
			else
			{
				uIActive4 = 0;
			}
			val.SetUIActive((byte)uIActive4 != 0);
		}
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text2 = GetText(0);
		value = survivorsTask.Value;
		instance2.SetLocalTextNew(text2, value.TaskName);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "SurvivorsNowProgress", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
		{
			taskData.Current.ToString(),
			taskData.Target.ToString()
		}));
	}

	private void OnGetBtnClickInternal()
	{
		OnGetBtnClick();
	}

	private void OnJumpBtnClick()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (TaskData != null)
		{
			Nullable survivorsTask = SurvivorsRogueConfig.Instance.GetSurvivorsTask(TaskData.Id);
			if (survivorsTask.HasValue)
			{
				SurvivorsTask value = survivorsTask.Value;
				SkipTaskManager.RunByConfigId(value.JumpId);
			}
		}
	}

	public override object GetKey(ActivityTaskData data, int displayIndex)
	{
		return data.Id;
	}
}
