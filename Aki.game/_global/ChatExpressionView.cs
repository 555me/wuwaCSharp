using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ChatExpressionView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private class EChildType
	{
		public const int SourceExpressionItem = 0;

		public const int SourceExpressionGroupItem = 1;

		public const int ExpressionContentItem = 2;

		public const int ExpressionLoopScrollView = 3;

		public const int ExpressionGroupContentItem = 4;

		public const int MaskButton = 5;
	}

	private LoopScrollView<ChatExpressionItem, ChatExpression>? ExpressionScrollView;

	private readonly Dictionary<int, ChatExpressionGroupItem> ExpressionGroupItemMap = new Dictionary<int, ChatExpressionGroupItem>();

	private ChatExpressionGroupItem? CurrentGroupItem;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (5, new Action(OnClickedMaskButton));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		UUIItem? item = GetItem(1);
		UUIItem? item2 = GetItem(0);
		AActor owner = ((UActorComponent)item2).GetOwner();
		AUIBaseActor gridActor = (AUIBaseActor)(object)((owner is AUIBaseActor) ? owner : null);
		ExpressionScrollView = new LoopScrollView<ChatExpressionItem, ChatExpression>(GetLoopScrollViewComponent(3), gridActor, OnGridProxyCreate);
		item2.SetUIActive(false);
		item.SetUIActive(false);
		Refresh();
	}

	protected override void OnBeforeDestroy()
	{
		ClearExpressionGroupItems();
		ExpressionGroupItemMap.Clear();
		CurrentGroupItem = null;
		ExpressionScrollView = null;
	}

	private void Refresh()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		ClearExpressionGroupItems();
		IReadOnlyList<ChatExpressionGroup> allExpressionGroupConfig = ChatConfig.Instance.GetAllExpressionGroupConfig();
		if (allExpressionGroupConfig == null)
		{
			return;
		}
		foreach (ChatExpressionGroup item in allExpressionGroupConfig)
		{
			NewExpressionGroupItem(item);
		}
		ChatExpressionGroup val = allExpressionGroupConfig[0];
		int id = val.Id;
		SelectExpressionGroup(id);
	}

	private void SelectExpressionGroup(int groupId)
	{
		if (CurrentGroupItem != null)
		{
			CurrentGroupItem.SetState((EToggleState)0);
		}
		ChatExpressionGroupItem expressionGroupItem = GetExpressionGroupItem(groupId);
		expressionGroupItem.SetState((EToggleState)1);
		CurrentGroupItem = expressionGroupItem;
		IReadOnlyList<ChatExpression> allExpressionConfigByGroupId = ChatConfig.Instance.GetAllExpressionConfigByGroupId(groupId);
		ExpressionScrollView.ReloadData(allExpressionConfigByGroupId);
	}

	private void NewExpressionGroupItem(ChatExpressionGroup expressionGroupConfig)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		AActor owner = ((UActorComponent)GetItem(1)).GetOwner();
		ChatExpressionGroupItem chatExpressionGroupItem = new ChatExpressionGroupItem(LguiUtil.Instance.DuplicateActor(owner, (USceneComponent?)(object)GetItem(4)));
		chatExpressionGroupItem.Refresh(expressionGroupConfig);
		chatExpressionGroupItem.SetState((EToggleState)0);
		chatExpressionGroupItem.BindOnClicked(OnClickedExpressionGroupItem);
		chatExpressionGroupItem.SetActive(visibility: true);
		ExpressionGroupItemMap[expressionGroupConfig.Id] = chatExpressionGroupItem;
	}

	private ChatExpressionGroupItem? GetExpressionGroupItem(int expressionGroupId)
	{
		ExpressionGroupItemMap.TryGetValue(expressionGroupId, out ChatExpressionGroupItem value);
		return value;
	}

	private void ClearExpressionGroupItems()
	{
		foreach (ChatExpressionGroupItem value in ExpressionGroupItemMap.Values)
		{
			value.Destroy();
		}
	}

	private ChatExpressionItem OnGridProxyCreate()
	{
		ChatExpressionItem chatExpressionItem = new ChatExpressionItem();
		chatExpressionItem.BindOnClicked(OnClickedExpressionItem);
		return chatExpressionItem;
	}

	private void OnClickedExpressionGroupItem(int expressionGroupId)
	{
		SelectExpressionGroup(expressionGroupId);
	}

	private void OnClickedExpressionItem(int expressionId)
	{
		EventSystem.Instance.Emit(EEventName.OnSelectExpression, expressionId);
		UiManager.Instance.CloseView(EUiViewName.ChatExpressionView);
	}

	private void OnClickedMaskButton()
	{
		UiManager.Instance.CloseView(EUiViewName.ChatExpressionView);
	}
}
