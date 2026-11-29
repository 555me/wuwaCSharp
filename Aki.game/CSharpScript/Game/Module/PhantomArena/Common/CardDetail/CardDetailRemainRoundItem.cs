using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Common.CardDetail;

public class CardDetailRemainRoundItem : UiPanelBase
{
	private static class EComponentDefine
	{
		public const int RootItem = 0;

		public const int RemainRoundText = 1;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText))
		};
	}

	public void Refresh(ICardDetailRemainRoundData data)
	{
	}
}
