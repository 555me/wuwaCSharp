using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Common.CardItem.Component.Bvb;

public class EvolveItem : UiPanelBase
{
	private static class EEffectItem
	{
		public const int EffectItem = 0;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIItem)) };
	}

	protected override void OnStart()
	{
		SetEffectActive(value: false);
	}

	public override void SetActive(bool value)
	{
		SetUiActive(value);
	}

	public void SetEffectActive(bool value)
	{
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(value);
		}
	}
}
