using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class QuestTreeAvailableNodeItem : GridProxyAbstract<QuestTreeNodeData>
{
	private class EComponentDefine
	{
		public const int SpriteBlueBg = 0;

		public const int SpriteGreenBg = 1;

		public const int TextName = 2;

		public const int BtnGoto = 3;

		public const int BtnGoto2 = 4;

		public const int SpriteFinish = 5;

		public const int TextInProgress = 6;

		public const int SpriteTypeIcon = 7;

		public const int ItemNew = 8;
	}

	private QuestTreeNodeData Data;

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnClickGoto));
		BtnBindInfo = list2;
	}

	public override void Refresh(QuestTreeNodeData data, bool isSelected, int gridIndex)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Invalid comparison between Unknown and I4
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Invalid comparison between Unknown and I4
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Invalid comparison between Unknown and I4
		Data = data;
		SetSpriteByPath(data.TypeIconPath, GetSprite(7), setSize: false);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(2);
		QuestTreeNode config = data.Config;
		instance.SetLocalTextNew(text, config.Name);
		((UUIItem)GetSprite(0)).SetUIActive((int)data.Type.GetValueOrDefault() == 2);
		((UUIItem)GetSprite(1)).SetUIActive((int)data.Type.GetValueOrDefault() == 9 || (int)data.Type.GetValueOrDefault() == 17);
		GetItem(8).SetUIActive(data.HasNewTag());
		((UUIItem)GetSprite(5)).SetUIActive(false);
		((UUIItem)GetText(6)).SetUIActive(false);
		((ULGUIBehaviour)GetButton(3)).GetRootComponent().SetUIActive(true);
		data.RemoveNewTag();
	}

	private void OnClickGoto()
	{
		if (UiManager.Instance.IsViewOpen(EUiViewName.QuestTreeChapterView))
		{
			QuestTreeModel.Instance.ViewModelChapter.SelectData(Data);
		}
		else
		{
			QuestTreeController.Instance.OpenChapterView(Data.ChapterId, Data.Id);
		}
		QuestTreeController.Instance.OpenNodeDetailView(Data);
		UiManager.Instance.CloseView(EUiViewName.QuestTreeAvailableListView);
	}
}
