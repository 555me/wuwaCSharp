using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class FightPhotoFocusView : UiViewBase
{
	private enum EComponents
	{
		ItemFocusFrame
	}

	public FightPhotoFocusView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIItem)) };
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnNeedShowFightPhotoFocus, (Delegate)new Action<bool>(OnNeedShowFightPhotoFocus));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnNeedShowFightPhotoFocus, (Delegate)new Action<bool>(OnNeedShowFightPhotoFocus));
	}

	protected override void OnBeforeShow()
	{
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	private void OnNeedShowFightPhotoFocus(bool needShow)
	{
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(needShow);
		}
	}
}
