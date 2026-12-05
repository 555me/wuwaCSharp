using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class BeginnerCarnivalTaskItem : GridProxyAbstract<int>
{
	private int TaskId;

	private int SkipId;

	private List<int> HaveDoneConditionGroupList = new List<int>();

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem>? ScrollView;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUIText)),
			(1, typeof(UUIButtonComponent)),
			(6, typeof(UUIScrollViewWithScrollbarComponent)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIButtonComponent)),
			(9, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(1, new Action(OnClickGetBtn)),
			(8, new Action(OnClickCanNotJumpBtn)),
			(0, new Action(OnClickJumpBtn))
		};
	}

	protected override void OnStart()
	{
		ScrollView = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(GetScrollViewWithScrollbar(6), CreatePropItem);
	}

	private CommonItemSmallItemGrid CreatePropItem()
	{
		return new CommonItemSmallItemGrid();
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Invalid comparison between Unknown and I4
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Invalid comparison between Unknown and I4
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Invalid comparison between Unknown and I4
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		TaskId = data;
		BeginnerCarnivalData beginnerCarnivalData = BeginnerCarnivalController.Instance.GetBeginnerCarnivalData();
		ActivityTask taskDataById = beginnerCarnivalData.GetTaskDataById(TaskId);
		Nullable newbieCarnivalTask = BeginnerCarnivalConfig.Instance.GetNewbieCarnivalTask(TaskId);
		NewbieCarnivalTask value = newbieCarnivalTask.Value;
		SkipId = value.JumpId;
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(4);
		value = newbieCarnivalTask.Value;
		instance.SetLocalTextNew(text, value.TaskName);
		GetText(5).SetText(taskDataById.Current + "/" + taskDataById.Target, true);
		RewardConfig instance2 = RewardConfig.Instance;
		value = newbieCarnivalTask.Value;
		List<TItem> dropPackagePreviewItemList = instance2.GetDropPackagePreviewItemList(value.TaskReward);
		ScrollView.RefreshByData(dropPackagePreviewItemList);
		bool uIActive = (int)taskDataById.Status == 2;
		GetItem(3).SetUIActive(uIActive);
		bool uIActive2 = (int)taskDataById.Status == 1;
		((ULGUIBehaviour)GetButton(1)).RootUIComp.Get().SetUIActive(uIActive2);
		GetItem(9).SetUIActive(uIActive2);
		bool flag = (int)taskDataById.Status == 0;
		value = newbieCarnivalTask.Value;
		bool flag2 = value.JumpId > 0;
		if (!beginnerCarnivalData.JumpTaskMap.TryGetValue(TaskId, out List<int> value2) || value2 == null)
		{
			value2 = new List<int>();
		}
		int count = value2.Count;
		value = newbieCarnivalTask.Value;
		bool flag3 = count >= value.JumpConditionGroupsLength;
		HaveDoneConditionGroupList = value2;
		((ULGUIBehaviour)GetButton(0)).RootUIComp.Get().SetUIActive(flag & flag2 & flag3);
		GetItem(7).SetUIActive((flag & flag2) && !flag3);
		((UUIItem)GetText(2)).SetUIActive(flag && !flag2);
	}

	private void OnClickGetBtn()
	{
		BeginnerCarnivalController.Instance.NewbieCarnivalAwardRequest(TaskId);
	}

	private void OnClickCanNotJumpBtn()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		List<IActivityConditionData> list = new List<IActivityConditionData>();
		NewbieCarnivalTask value = BeginnerCarnivalConfig.Instance.GetNewbieCarnivalTask(TaskId).Value;
		for (int i = 0; i < value.JumpConditionGroupsLength; i++)
		{
			int conditionGroupId = value.JumpConditionGroups(i);
			int[] groupConditionIds = ConditionConfig.Instance.GetGroupConditionIds(conditionGroupId);
			foreach (int num in groupConditionIds)
			{
				Condition value2 = ConditionConfig.Instance.GetConditionConfig(num).Value;
				int accessType = -1;
				if (value2.AccessId != 0)
				{
					AccessPath value3 = GetWayConfig.Instance.GetConfigById(value2.AccessId).Value;
					accessType = value3.SkipName;
				}
				ActivityConditionData item = new ActivityConditionData
				{
					ConditionId = num,
					ConditionTextId = value2.Description,
					IsFinished = IsConditionFinished(num),
					AccessId = value2.AccessId,
					AccessType = accessType
				};
				list.Add(item);
			}
		}
		ConditionGroupData param = new ConditionGroupData(value.JumpConditionGroup, list);
		UiManager.Instance.OpenView(EUiViewName.CommonConditionView, param);
	}

	private bool IsConditionFinished(int conditionGroupId)
	{
		return HaveDoneConditionGroupList.Contains(conditionGroupId);
	}

	private void OnClickJumpBtn()
	{
		if (SkipId > 0)
		{
			SkipTaskManager.RunByConfigId(SkipId);
		}
	}
}
