using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class QuestTreeNodeDetailTipsItem(QuestTreeNodeData Data) : UiPanelBase
{
	private class EComponentDefine
	{
		public const int SpriteLock = 0;

		public const int TextContent = 1;

		public const int BtnTips = 2;
	}

	private QuestTreeNodeData Data = Data;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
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
		span2[num] = (2, new Action(OnBtnClick));
		BtnBindInfo = list2;
	}

	public void SetLocalText(string textId)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), textId);
	}

	public void SetBtnActive(bool active)
	{
		((ULGUIBehaviour)GetButton(2)).GetRootComponent().SetUIActive(active);
	}

	public void UpdateData(QuestTreeNodeData data)
	{
		Data = data;
	}

	private void OnBtnClick()
	{
		Quest quest = QuestNewModel.Instance.GetQuest(Data.QuestId);
		if (quest != null && quest.IsSuspend())
		{
			IReadOnlyList<IOccupationInfo> occupations = quest.GetOccupations();
			QuestTreeModel.Instance.ViewModelChapter.SetOverrideLockReasonGoto(value: true);
			UiManager.Instance.OpenView(EUiViewName.QuestLockPreview, occupations);
		}
	}
}
