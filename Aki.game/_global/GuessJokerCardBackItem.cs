using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class GuessJokerCardBackItem : UiPanelBase
{
	private class EComponentDefine
	{
		public const int ChooseCardItem = 0;

		public const int SelectCardItem = 1;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		GetItem(0).SetUIActive(false);
		GetItem(1).SetUIActive(false);
	}

	protected override void OnBeforeDestroy()
	{
		GetItem(0).SetUIActive(false);
		GetItem(1).SetUIActive(false);
	}
}
