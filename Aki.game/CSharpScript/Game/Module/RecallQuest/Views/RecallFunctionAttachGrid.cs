using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.AutoAttach;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.RecallQuest.Views;

public class RecallFunctionAttachGrid : AutoAttachItem<List<int>>
{
	private class ECompDefine
	{
		public const int LayoutItem = 0;

		public const int GridItem = 1;
	}

	public GenericLayout<RecallFunctionItem, int> RecallLayout;

	private bool NeedAnim;

	public RecallFunctionAttachGrid(AActor? uiItem = null)
		: base(uiItem)
	{
	}

	protected override void OnRefreshItem(List<int> data)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (data != null)
		{
			RecallLayout?.RefreshByDataAsync(data, NeedAnim);
			NeedAnim = false;
		}
	}

	public override void OnSelect()
	{
		EventSystem.Instance.Emit(EEventName.FunctionGridSelected, GetCurrentShowItemIndex());
	}

	protected override void OnUnSelect()
	{
	}

	protected override void OnMoveItem()
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIGridLayout));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUIGridLayout? gridLayout = GetGridLayout(0);
		Func<RecallFunctionItem> gridProxyCreateFunction = () => new RecallFunctionItem();
		AActor owner = ((UActorComponent)GetItem(1)).GetOwner();
		RecallLayout = new GenericLayout<RecallFunctionItem, int>((UUILayoutBase)(object)gridLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	public void SetNeedAnim(bool value)
	{
		NeedAnim = value;
	}
}
