using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class ChatExpressionItem : GridProxyAbstract<ChatExpression>
{
	private class EChildType
	{
		public const int ExpressionButton = 0;

		public const int ExpressionNameText = 1;

		public const int ExpressionTexture = 2;
	}

	private int ExpressionId;

	private Action<int>? OnClicked;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickedExpressionButton));
		BtnBindInfo = list2;
	}

	private void OnClickedExpressionButton()
	{
		OnClicked?.Invoke(ExpressionId);
	}

	public override void Refresh(ChatExpression expressionConfig, bool isSelected, int gridIndex)
	{
		ExpressionId = expressionConfig.Id;
		string expressionTexturePath = expressionConfig.ExpressionTexturePath;
		UUITexture expressionTexture = GetTexture(2);
		((UUIItem)expressionTexture).SetUIActive(false);
		SetTextureByPath(expressionTexturePath, expressionTexture, null, (bool _) =>
		{
			((UUIItem)expressionTexture).SetUIActive(true);
		});
		string name = expressionConfig.Name;
		GetText(1).ShowTextNew(name);
	}

	public void BindOnClicked(Action<int> onClicked)
	{
		OnClicked = onClicked;
	}
}
