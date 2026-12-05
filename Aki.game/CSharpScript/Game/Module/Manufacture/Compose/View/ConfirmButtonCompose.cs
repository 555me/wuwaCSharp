using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Manufacture.Compose.View;

public class ConfirmButtonCompose : UiPanelBase
{
	private class EConfirmDefine
	{
		public const int ConfirmButton = 0;

		public const int ConfirmText = 1;
	}

	private Action? OnClickFunction;

	public ConfirmButtonCompose(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClick));
		BtnBindInfo = list2;
	}

	public void UpdateText(string text)
	{
		GetText(1).SetText(text, true);
	}

	public void RefreshButton(bool isEnable)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		((UUIInteractionGroup)((AActor)(AUIBaseActor)((UActorComponent)GetButton(0)).GetOwner()).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInteractionGroup.StaticClass()))).SetInteractable(isEnable);
	}

	public void BindClickFunction(Action onClickFunction)
	{
		OnClickFunction = onClickFunction;
	}

	private void OnClick()
	{
		OnClickFunction();
	}
}
