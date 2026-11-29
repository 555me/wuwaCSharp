using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.AdventureGuide;
using UnrealEngine;

public class NewSoundDetectPreOpenTitleItem : SyncGridProxyAbstract<NewSoundDetectTabItemData>
{
	private enum ENewSoundDetectPreOpenTitleItem
	{
		Toggle
	}

	private int Area;

	private bool IsVisible;

	public Action<int, bool>? OnClickCallBack;

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIExtendToggle));
		ComponentRegisterInfos = list;
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnToggleStateChange)) };
	}

	public override void Refresh(NewSoundDetectTabItemData data)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		Area = data.Area;
		IsVisible = data.IsVisible;
		EToggleState val = (EToggleState)(data.IsVisible ? 1 : 0);
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState(val, false, false, false);
		}
	}

	private void OnToggleStateChange(EToggleState state)
	{
		if (OnClickCallBack != null)
		{
			OnClickCallBack(Area, !IsVisible);
		}
	}
}
