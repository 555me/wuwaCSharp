using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.DeadRevive;

public class TowerDefenceReviveItem : UiPanelBase
{
	private class EItemComponent
	{
		public const int ButtonText = 1;
	}

	private const string BUTTON_TEXT_ID = "TowerDefence_end";

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "TowerDefence_end");
	}
}
