using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class QuestTreeNodeTargetItem : GridProxyAbstract<IQuestTreeNodeTarget>
{
	private class EComponentDefine
	{
		public const int ToggleSelf = 0;

		public const int ItemLeftIcon = 1;

		public const int TextDesc = 2;

		public const int ItemFinished = 3;

		public const int ItemHelp = 4;

		public const int ItemGoto = 5;

		public const int ItemLock = 6;
	}

	private IQuestTreeNodeTarget Data;

	private QuestTreeNodeData? Node;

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
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnSelfClick));
		BtnBindInfo = list2;
	}

	public void SetNode(QuestTreeNodeData node)
	{
		Node = node;
	}

	public override void Refresh(IQuestTreeNodeTarget data, bool isSelected, int gridIndex)
	{
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		GetItem(1).SetUIActive(data.Type == EQuestTreeNodeTargetType.Step);
		GetItem(3).SetUIActive(data.IsFinished == true);
		UUIItem? item = GetItem(4);
		int? helpId;
		bool uIActive;
		if (data != null)
		{
			helpId = data.HelpId;
			if (helpId.HasValue && helpId.GetValueOrDefault() != 0 && !(data.IsFinished ?? false))
			{
				uIActive = true;
				goto IL_0078;
			}
		}
		uIActive = false;
		goto IL_0078;
		IL_0078:
		item.SetUIActive(uIActive);
		UUIItem? item2 = GetItem(5);
		helpId = data.GotoId;
		uIActive = (helpId.HasValue && helpId.GetValueOrDefault() != 0) || data.OnGoto != null;
		if (uIActive)
		{
			bool flag = (((!data.IsFinished) ?? true) ? true : false);
			uIActive = flag;
		}
		item2.SetUIActive(uIActive);
		GetItem(6).SetUIActive(data.IsFinished != true && data.Type == EQuestTreeNodeTargetType.UnlockCondition && (!data.HelpId.HasValue || data.HelpId == 0) && data.OnGoto == null);
		if (!string.IsNullOrEmpty(data.Text))
		{
			GetText(2).SetText(data.Text, true);
		}
		else if (!string.IsNullOrEmpty(data.TextKey))
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(2), data.TextKey, data.TextParam?.ToArray() ?? Array.Empty<object>());
		}
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (data.IsFinished == true || data.Type == EQuestTreeNodeTargetType.Step)
		{
			extendToggle.SetToggleStateForce((EToggleState)2, false, true, true);
		}
		else
		{
			extendToggle.SetToggleState((EToggleState)0, false, false, false);
		}
	}

	private void OnSelfClick(EToggleState _)
	{
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		if (Data.OnGoto != null && Data.IsFinished != true)
		{
			Data.OnGoto();
		}
		if (Data.HelpId.HasValue && Data.HelpId > 0)
		{
			HelpController.Instance.OpenHelpById(Data.HelpId.Value);
		}
		if (Node != null)
		{
			QuestTreeController.Instance.ReportJump(Node, EQuestTreeLogReportJumpMotion.PreQuest);
		}
		GetExtendToggle(0).SetToggleState((EToggleState)0, false, false, false);
	}
}
