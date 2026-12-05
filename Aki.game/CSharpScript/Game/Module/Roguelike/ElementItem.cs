using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class ElementItem : GridProxyAbstract<ElementInfo>
{
	private class EElementItemCom
	{
		public const int CommonElementItem = 0;

		public const int CountText = 1;
	}

	private ElementInfo ElementInfo;

	private CommonElementItem CommonElementItem;

	public override void Refresh(ElementInfo data, bool isSelected, int gridIndex)
	{
		Update(data);
	}

	public void Update(ElementInfo elementInfo)
	{
		ElementInfo = elementInfo;
		RefreshPanel();
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	private void RefreshPanel()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		if (!string.IsNullOrEmpty(ElementInfo.Name))
		{
			GetText(1).ShowTextNew(ElementInfo.Name);
		}
		else
		{
			UUIText text = GetText(1);
			bool isPreview = ElementInfo.IsPreview;
			Nullable val = ((UUIItem)text).changeColor;
			((UUIItem)text).SetChangeColor(isPreview, ref val);
			text.SetText(ElementInfo.Count.ToString(), true);
		}
		if (CommonElementItem == null)
		{
			CommonElementItem = new CommonElementItem();
			CommonElementItem.Update(ElementInfo.ElementId);
			UniTaskExtensions.ContinueWith(CommonElementItem.CreateThenShowByActorAsync(((UActorComponent)GetItem(0)).GetOwner()), (Action)(() =>
			{
				CommonElementItem?.RefreshPanel();
			}));
		}
		else
		{
			CommonElementItem.Update(ElementInfo.ElementId);
			CommonElementItem.RefreshPanel();
		}
	}
}
