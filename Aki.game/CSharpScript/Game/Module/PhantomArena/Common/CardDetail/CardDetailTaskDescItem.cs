using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Common.CardDetail;

public class CardDetailTaskDescItem : UiPanelBase
{
	private static class EDescItemComponents
	{
		public const int DescText = 0;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIText)) };
	}

	public void Refresh(ICardDetailTaskData data)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), data.Desc, new _003C_003Ez__ReadOnlySingleElementList<object>(data.CurrentProgress));
	}
}
