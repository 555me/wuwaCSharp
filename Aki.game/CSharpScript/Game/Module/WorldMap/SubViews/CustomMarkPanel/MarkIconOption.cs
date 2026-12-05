using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.CustomMarkPanel;

public class MarkIconOption : UiPanelBase
{
	public static class EMarkOptionsComponents
	{
		public const int Icon = 0;

		public const int Toggle = 1;
	}

	private UUIItem? ParentMarkUi;

	public Nullable Config { get; set; }

	public void Initialize(UUIItem item, UUIItem parent, CustomMark config)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (GlobalData.World != null)
		{
			ParentMarkUi = parent;
			AActor owner = ((UActorComponent)item).GetOwner();
			item.SetUIActive(true);
			CreateThenShowByActor(owner);
			Config = config;
			CustomMark value = Config.Value;
			SetSpriteByPath(value.MarkPic, GetSprite(0), setSize: false);
			UUIItem? rootItem = RootItem;
			if (rootItem != null)
			{
				rootItem.SetRaycastTarget(true);
			}
		}
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIExtendToggle));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		GetExtendToggle(1).SetToggleGroup(((UActorComponent)ParentMarkUi).GetOwner());
		GetExtendToggle(1).bLockStateOnSelect = true;
	}

	public void SetOnclick(Action<EToggleState> fn)
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(1);
		((FMulticastScriptDelegate)extendToggle.OnStateChange).Clear();
		extendToggle.OnStateChange.Add(fn);
	}

	public void SetToggleChecked()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(1);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)1, true, false, false);
		}
	}

	protected override void OnBeforeDestroy()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(1);
		if (extendToggle != null)
		{
			((FMulticastScriptDelegate)extendToggle.OnStateChange).Clear();
		}
	}
}
