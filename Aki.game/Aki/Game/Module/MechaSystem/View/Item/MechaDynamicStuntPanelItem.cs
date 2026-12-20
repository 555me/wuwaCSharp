using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Game.Module.MechaSystem.Data;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace Aki.Game.Module.MechaSystem.View.Item;

public class MechaDynamicStuntPanelItem(MechaRootViewModel viewModel, MechaDynamicStuntPanelItem.Delegate_OnSelectedDynamicStuntTypeChanged? onSelectedDynamicStuntTypeChanged) : UiPanelBase
{
	private static class EComponents
	{
		public const int UiItem_MechStunt1 = 0;

		public const int UiItem_MechStunt2 = 1;

		public const int UiItem_MechStunt3 = 2;

		public const int UiItem_MechStunt4 = 3;

		public const int UiItem_MechStunt5 = 4;
	}

	public delegate void Delegate_OnSelectedDynamicStuntTypeChanged(int dynamicStuntType);

	private readonly Dictionary<int, MechaDynamicStuntItem> Items = new Dictionary<int, MechaDynamicStuntItem>();

	private int SelectedDynamicStuntTypeInternal;

	private UUIItem UiItem_MechStunt1 => GetItem(0);

	private UUIItem UiItem_MechStunt2 => GetItem(1);

	private UUIItem UiItem_MechStunt3 => GetItem(2);

	private UUIItem UiItem_MechStunt4 => GetItem(3);

	private UUIItem UiItem_MechStunt5 => GetItem(4);

	public int SelectedDynamicStuntType
	{
		get
		{
			return SelectedDynamicStuntTypeInternal;
		}
		private set
		{
			SelectedDynamicStuntTypeInternal = value;
			onSelectedDynamicStuntTypeChanged?.Invoke(value);
		}
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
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
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override UniTask OnBeforeStartAsync()
	{
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		Items[1] = new MechaDynamicStuntItem(1, OnLevelFlightToggleStateChange);
		Items[2] = new MechaDynamicStuntItem(2, OnThrustToggleStateChange);
		Items[3] = new MechaDynamicStuntItem(3, OnClimbToggleStateChange);
		Items[4] = new MechaDynamicStuntItem(4, OnDiveToggleStateChange);
		Items[5] = new MechaDynamicStuntItem(5, OnWaterSkimToggleStateChange);
		return UniTask.WhenAll(new UniTask[5]
		{
			Items[1].CreateThenShowByActorAsync(((UActorComponent)UiItem_MechStunt3).GetOwner()),
			Items[2].CreateThenShowByActorAsync(((UActorComponent)UiItem_MechStunt2).GetOwner()),
			Items[3].CreateThenShowByActorAsync(((UActorComponent)UiItem_MechStunt1).GetOwner()),
			Items[4].CreateThenShowByActorAsync(((UActorComponent)UiItem_MechStunt4).GetOwner()),
			Items[5].CreateThenShowByActorAsync(((UActorComponent)UiItem_MechStunt5).GetOwner())
		});
	}

	protected override void OnStart()
	{
		Refresh();
		Items[3].SetSelected(isSelected: true);
	}

	protected override void OnDestroy()
	{
		if (Items.TryGetValue(1, out MechaDynamicStuntItem value))
		{
			value.Destroy();
			Items.Remove(1);
		}
		if (Items.TryGetValue(2, out value))
		{
			value.Destroy();
			Items.Remove(2);
		}
		if (Items.TryGetValue(3, out value))
		{
			value.Destroy();
			Items.Remove(3);
		}
		if (Items.TryGetValue(4, out value))
		{
			value.Destroy();
			Items.Remove(4);
		}
		if (Items.TryGetValue(5, out value))
		{
			value.Destroy();
			Items.Remove(5);
		}
	}

	public void Refresh()
	{
		int curSelectMechaId = viewModel.GetCurSelectMechaId();
		MechaStuntData stuntData = MechaSystemModel.Instance.GetMechaData(curSelectMechaId).GetStuntData();
		foreach (int key in Items.Keys)
		{
			Items[key].Refresh(stuntData.GetEquippedDynamicStunt(key));
		}
	}

	public UUIItem? GetSelectedStuntRootItem()
	{
		if (!Items.TryGetValue(SelectedDynamicStuntType, out MechaDynamicStuntItem value))
		{
			return null;
		}
		return value.GetRootItem();
	}

	private void DeselectCurrentDynamicStuntType()
	{
		if (Items.TryGetValue(SelectedDynamicStuntType, out MechaDynamicStuntItem value))
		{
			value.SetSelected(isSelected: false);
		}
	}

	private void OnLevelFlightToggleStateChange(EToggleState toggleState)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)toggleState == 1)
		{
			DeselectCurrentDynamicStuntType();
			SelectedDynamicStuntType = 1;
		}
	}

	private void OnThrustToggleStateChange(EToggleState toggleState)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)toggleState == 1)
		{
			DeselectCurrentDynamicStuntType();
			SelectedDynamicStuntType = 2;
		}
	}

	private void OnClimbToggleStateChange(EToggleState toggleState)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)toggleState == 1)
		{
			DeselectCurrentDynamicStuntType();
			SelectedDynamicStuntType = 3;
		}
	}

	private void OnDiveToggleStateChange(EToggleState toggleState)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)toggleState == 1)
		{
			DeselectCurrentDynamicStuntType();
			SelectedDynamicStuntType = 4;
		}
	}

	private void OnWaterSkimToggleStateChange(EToggleState toggleState)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)toggleState == 1)
		{
			DeselectCurrentDynamicStuntType();
			SelectedDynamicStuntType = 5;
		}
	}
}
