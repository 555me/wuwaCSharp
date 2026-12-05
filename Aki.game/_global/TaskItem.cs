using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class TaskItem : GridProxyAbstract<TaskData>
{
	private class EComponents
	{
		public const int JumpBtn = 0;

		public const int GetBtn = 1;

		public const int FinishItem = 2;

		public const int TxtName = 3;

		public const int ProgressText = 4;

		public const int RewardScroll = 5;

		public const int DoingText = 6;
	}

	private TaskData TaskData;

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem> RewardScrollView;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(5, typeof(UUIScrollViewWithScrollbarComponent)),
			(6, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(0, new Action(OnClickJump)),
			(1, new Action(OnClickGetButton))
		};
	}

	protected override void OnStart()
	{
		RewardScrollView = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(GetScrollViewWithScrollbar(5), CreatePropItem);
	}

	private CommonItemSmallItemGrid CreatePropItem()
	{
		return new CommonItemSmallItemGrid();
	}

	private void OnClickJump()
	{
		SkipTaskManager.RunByConfigId(TaskData.JumpId);
	}

	private void OnClickGetButton()
	{
		TaskData.ReceiveDelegate?.Invoke(TaskData.TaskId);
	}

	public override void Refresh(TaskData data, bool isSelected, int gridIndex)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		TaskData = data;
		RewardScrollView.RefreshByData(data.RewardList);
		((ULGUIBehaviour)GetButton(1)).RootUIComp.Get().SetUIActive(data.IsFinished && !data.IsTaken);
		GetItem(2).SetUIActive(data.IsTaken);
		((UUIItem)GetText(6)).SetUIActive(!data.IsTaken && !data.IsFinished && data.JumpId == 0);
		if (!StringUtils.IsEmpty(data.DoingTextId))
		{
			GetText(6).ShowTextNew("Moonfiesta_TargetDone");
		}
		else
		{
			GetText(6).ShowTextNew("Moonfiesta_TargetOn");
		}
		((ULGUIBehaviour)GetButton(0)).RootUIComp.Get().SetUIActive(!data.IsFinished && !data.IsTaken && data.JumpId > 0);
		LguiUtil.Instance.SetLocalTextNew(GetText(3), data.TitleTextId);
		LguiUtil.Instance.SetLocalTextNew(GetText(4), "LongShanStage_Progress", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { data.Current, data.Target }));
	}
}
