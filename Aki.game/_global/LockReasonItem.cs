using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class LockReasonItem : UiPanelBase
{
	private class EChildComponent
	{
		public const int QuestNameText = 0;

		public const int OccupationSourceText = 1;

		public const int GoToTaskBtn = 2;
	}

	private readonly string QuestName = string.Empty;

	private readonly string ResourceName = string.Empty;

	private readonly string OccupationType = string.Empty;

	private readonly long TreeIncId;

	public LockReasonItem(IOccupationInfo occupationInfo)
	{
		QuestName = GeneralLogicTreeModel.Instance.GetBehaviorTreeName(occupationInfo.TreeIncId);
		ResourceName = QuestNewConfig.Instance.GetOccupationResourceName(occupationInfo.ResourceName);
		OccupationType = QuestNewConfig.Instance.GetOccupationType(occupationInfo.ResourceName);
		TreeIncId = occupationInfo.TreeIncId;
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnClickBtn));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		UpdateItem();
	}

	public void UpdateItem()
	{
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.SetText(QuestName, true);
		}
		string empty = string.Empty;
		empty = ((!(OccupationType == "Area")) ? (ConfigMultiTextLang.GetLocalTextNew("Text_OccupiedRole", (string)null) ?? string.Empty) : (ConfigMultiTextLang.GetLocalTextNew("Text_OccupiedArea", (string)null) ?? string.Empty));
		string text2 = empty + ":" + ResourceName;
		UUIText? text3 = GetText(1);
		if (text3 != null)
		{
			text3.SetText(text2, true);
		}
	}

	private void OnClickBtn()
	{
		BaseBehaviorTree behaviorTree = GeneralLogicTreeModel.Instance.GetBehaviorTree(TreeIncId);
		if (behaviorTree != null)
		{
			if (QuestTreeModel.Instance.ViewModelChapter.OverrideLockReasonGoto)
			{
				QuestTreeModel.Instance.ViewModelChapter.SetOverrideLockReasonGoto(value: false);
				QuestTreeController.Instance.JumpToQuest(behaviorTree.TreeConfigId);
				UiManager.Instance.CloseView(EUiViewName.QuestLockPreview);
			}
			else
			{
				EventSystem.Instance.Emit(EEventName.OnNavigationQuest, behaviorTree.TreeConfigId);
				UiManager.Instance.CloseView(EUiViewName.QuestLockPreview);
			}
		}
	}
}
