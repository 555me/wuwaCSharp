using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class AccessPathButton : UiPanelBase
{
	private enum EChildComponentType
	{
		Text1,
		Text2,
		Text3,
		Text4,
		Text5,
		Text6,
		Button
	}

	private Action<int>? OnAccessPathButtonClickedCallback;

	private readonly int GetWayId;

	public AccessPathButton(AActor rootActor, int getWayId)
	{
		GetWayId = getWayId;
		CreateThenShowByActor(rootActor);
	}

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIToggleComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (6, new Action(OnGetWayButtonClicked));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		Nullable accessPathConfig = InventoryConfig.Instance.GetAccessPathConfig(GetWayId);
		if (accessPathConfig.HasValue)
		{
			UUIText text = GetText(0);
			UUIText text2 = GetText(1);
			UUIText text3 = GetText(2);
			UUIText text4 = GetText(3);
			UUIText text5 = GetText(4);
			UUIText text6 = GetText(5);
			if (text != null && text2 != null && text3 != null && text4 != null && text5 != null && text6 != null)
			{
				AccessPath value = accessPathConfig.Value;
				string description = value.Description;
				text.ShowTextNew(description);
				text2.ShowTextNew(description);
				text3.ShowTextNew(description);
				text4.ShowTextNew(description);
				text5.ShowTextNew(description);
				text6.ShowTextNew(description);
			}
		}
	}

	protected override void OnBeforeDestroy()
	{
		OnAccessPathButtonClickedCallback = null;
	}

	public void BindOnGetWayButtonClickedCallback(Action<int> onAccessPathButtonClickedCallback)
	{
		OnAccessPathButtonClickedCallback = onAccessPathButtonClickedCallback;
	}

	private void OnGetWayButtonClicked()
	{
		if (OnAccessPathButtonClickedCallback != null)
		{
			OnAccessPathButtonClickedCallback(GetWayId);
		}
	}
}
