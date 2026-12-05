using System;
using System.Collections.Generic;
using CSharpScript.Core.Common;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip.View;

public class RhythmShipSetItemBtn : SyncGridProxyAbstract<RhythmShipSetData>
{
	private Action? OnClickBtnCallBack;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIText))
		};
		if (!Info.Instance.IsInTouch())
		{
			ComponentRegisterInfos.Add((7, typeof(UUIItem)));
		}
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action(OnClickBtn)) };
	}

	public override void Refresh(RhythmShipSetData data)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), data.Text);
		LguiUtil.Instance.SetLocalTextNew(GetText(2), "RhythmShipSetItem_Btn");
		OnClickBtnCallBack = data.BtnCallBack;
	}

	private void OnClickBtn()
	{
		OnClickBtnCallBack?.Invoke();
	}

	public UUIItem GetBtnItem()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return ((ULGUIBehaviour)GetButton(1)).RootUIComp.Get();
	}

	public UUIItem? GetNavigationItem()
	{
		if (!Info.Instance.IsInTouch())
		{
			return GetItem(7);
		}
		return null;
	}
}
