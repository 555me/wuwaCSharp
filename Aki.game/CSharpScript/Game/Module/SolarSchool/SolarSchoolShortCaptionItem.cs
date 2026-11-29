using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolShortCaptionItem : UiPanelBase
{
	private class EComponents
	{
		public const int SprTitleIcon = 0;

		public const int TxtTitle = 1;

		public const int BtnHome = 2;

		public const int BtnHelpInfo = 3;

		public const int BtnSolarSchoolBack = 4;
	}

	private Action? HomeCallback;

	private Action? CloseCallback;

	public void SetNavCallbacks(Action? onHome, Action? onClose)
	{
		HomeCallback = onHome;
		CloseCallback = onClose;
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnBtnHomeClick));
		num++;
		span2[num] = (4, new Action(OnBtnCloseClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
	}

	protected override void OnBeforeDestroy()
	{
		HomeCallback = null;
		CloseCallback = null;
	}

	public void SetTitle(string title)
	{
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText(title, true);
		}
	}

	public void SetTitleIconVisible(bool visible)
	{
		UUISprite? sprite = GetSprite(0);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(visible);
		}
	}

	public void SetHomeVisible(bool visible)
	{
		SetButtonVisible(2, visible);
	}

	public void SetCloseVisible(bool visible)
	{
		SetButtonVisible(4, visible);
	}

	public void SetHelpGroupId(int helpGroupId)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(3);
		bool flag = helpGroupId != 0;
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		if (flag)
		{
			object obj;
			if (item == null)
			{
				obj = null;
			}
			else
			{
				AActor owner = ((UActorComponent)item).GetOwner();
				obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIExtendButtonComponent.StaticClass())) : null);
			}
			UUIExtendButtonComponent val = (UUIExtendButtonComponent)((obj is UUIExtendButtonComponent) ? obj : null);
			if (val != null)
			{
				val.HelpGroupId = helpGroupId;
			}
		}
	}

	private void SetButtonVisible(int component, bool visible)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(component);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(visible);
			}
		}
	}

	private void OnBtnHomeClick()
	{
		HomeCallback?.Invoke();
	}

	private void OnBtnCloseClick()
	{
		CloseCallback?.Invoke();
	}
}
