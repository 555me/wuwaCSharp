using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ChatExpressionGroupItem : UiPanelBase
{
	private class EChildType
	{
		public const int ExpressionGroupTexture = 0;

		public const int ExpressionGroupButton = 1;
	}

	private int ExpressionGroupId;

	private Action<int>? OnClicked;

	public ChatExpressionGroupItem(AActor rootActor)
	{
		CreateThenShowByActor(rootActor);
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIExtendToggle));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action<EToggleState>(OnClickedExpressionGroupExtendToggle));
		BtnBindInfo = list2;
	}

	private void OnClickedExpressionGroupExtendToggle(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			OnClicked?.Invoke(ExpressionGroupId);
		}
	}

	public void Refresh(ChatExpressionGroup expressionGroupConfig)
	{
		ExpressionGroupId = expressionGroupConfig.Id;
		string groupTexturePath = expressionGroupConfig.GroupTexturePath;
		UUITexture expressionGroupTexture = GetTexture(0);
		((UUIItem)expressionGroupTexture).SetUIActive(false);
		SetTextureByPath(groupTexturePath, expressionGroupTexture, null, (bool _) =>
		{
			((UUIItem)expressionGroupTexture).SetUIActive(true);
		});
	}

	public void SetState(EToggleState state, bool bFireEvent = false)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(1).SetToggleState(state, bFireEvent, false, false);
	}

	public void BindOnClicked(Action<int> onClicked)
	{
		OnClicked = onClicked;
	}
}
