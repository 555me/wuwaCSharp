using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class AccessPathPcButton : UiPanelBase
{
	private enum EChildComponentType
	{
		AccessPathText
	}

	private readonly int AccessPathId;

	public AccessPathPcButton(UUIItem parentItem, int accessPathId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		AccessPathId = accessPathId;
		UniTaskExtensions.Forget(CreateThenShowByResourceIdAsync("UiItem_PcAccessPathButton_Prefab", parentItem));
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
	}

	protected override void OnStart()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		Nullable accessPathConfig = InventoryConfig.Instance.GetAccessPathConfig(AccessPathId);
		if (accessPathConfig.HasValue)
		{
			UUIText? text = GetText(0);
			AccessPath value = accessPathConfig.Value;
			string description = value.Description;
			text.ShowTextNew(description);
		}
	}
}
