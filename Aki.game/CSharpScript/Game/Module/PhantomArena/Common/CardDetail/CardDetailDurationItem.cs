using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Common.CardDetail;

public class CardDetailDurationItem : UiPanelBase
{
	private static class EComponentDefine
	{
		public const int TipsText = 0;

		public const int DurationText = 1;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText))
		};
	}

	public void Refresh(ICardDetailDurationData data)
	{
		if (!string.IsNullOrEmpty(data.Tips))
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(0), data.Tips);
		}
		GetText(1).SetText(data.DurationDesc, true);
	}
}
