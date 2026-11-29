using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RewardExploreDescription : UiPanelBase
{
	private class EChildType
	{
		public const int DescriptionText = 0;
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIText));
		ComponentRegisterInfos = list;
		BtnBindInfo = new List<(int, Delegate)>();
	}

	public void Refresh(string descriptionTextId)
	{
		UUIText text = GetText(0);
		LguiUtil.Instance.SetLocalTextNew(text, descriptionTextId);
	}
}
