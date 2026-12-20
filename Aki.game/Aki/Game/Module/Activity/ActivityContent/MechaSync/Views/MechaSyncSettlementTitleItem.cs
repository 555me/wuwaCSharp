using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.MechaSync.Views;

internal sealed class MechaSyncSettlementTitleItem : UiPanelBase
{
	private enum EComponent
	{
		Title = 2
	}

	private const string TITLE_TEXT_ID = "MechaSync_SettlementTitle";

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public void SetTitle()
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(2), "MechaSync_SettlementTitle");
	}
}
