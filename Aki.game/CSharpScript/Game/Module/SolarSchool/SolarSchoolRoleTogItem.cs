using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolRoleTogItem : UiPanelBase
{
	private class EComponents
	{
		public const int Toggle = 0;

		public const int RedDot = 1;

		public const int PnlTag = 2;

		public const int TxtTag = 3;
	}

	private const int SortOrderNormal = 0;

	private const int SortOrderAboveMask = 1;

	private SolarSchoolTogItemData? Data;

	private ULGUICanvas? Canvas;

	private bool IsAboveMask;

	public Action<SolarSchoolTogItemData>? ClickCallback { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		AActor? rootActor = GetRootActor();
		UActorComponent obj = ((rootActor != null) ? rootActor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUICanvas.StaticClass())) : null);
		Canvas = (ULGUICanvas?)(object)((obj is ULGUICanvas) ? obj : null);
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.CanExecuteChange.Bind((Func<bool>)(() => !IsAboveMask));
		}
	}

	public void Refresh(SolarSchoolTogItemData? data)
	{
		Data = data;
		SetAboveMask(above: false);
		SetSelected(selected: false);
		SetUiActive(data != null);
		if (data != null)
		{
			UUIItem? item = GetItem(1);
			if (item != null)
			{
				item.SetUIActive(data.ShowRedDot);
			}
			string occupyTagText = SolarSchoolUtils.GetOccupyTagText(data.OccupySlot);
			UUIItem? item2 = GetItem(2);
			if (item2 != null)
			{
				item2.SetUIActive(!string.IsNullOrEmpty(occupyTagText));
			}
			UUIText? text = GetText(3);
			if (text != null)
			{
				text.SetText(occupyTagText, true);
			}
			UUIExtendToggle? extendToggle = GetExtendToggle(0);
			if (extendToggle != null)
			{
				((UUISelectableComponent)extendToggle).SetSelfInteractive(data.CanClick);
			}
		}
	}

	public void SetAboveMask(bool above)
	{
		IsAboveMask = above;
		if (Canvas == null)
		{
			if (above)
			{
				Log.Instance.Warn((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 角色槽位按钮没挂 LGUICanvas，无法抬到二次确认遮罩之上", default(ReadOnlySpan<(string, object)>));
			}
		}
		else
		{
			Canvas.SetSortOrder(above ? 1 : 0, true);
		}
	}

	public UUIItem? GetGuideToggleItem()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle == null)
		{
			return null;
		}
		return ((ULGUIBehaviour)extendToggle).GetRootComponent();
	}

	public void SetSelected(bool selected)
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(selected ? 1 : 0), false, false, false);
		}
	}

	private void OnClickToggle(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1 && Data != null && Data.CanClick)
		{
			ClickCallback?.Invoke(Data);
		}
	}
}
