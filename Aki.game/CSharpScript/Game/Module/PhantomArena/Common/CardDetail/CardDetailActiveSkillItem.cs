using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Common.CardDetail;

public class CardDetailActiveSkillItem : UiPanelBase
{
	private static class EComponentDefine
	{
		public const int DescText = 0;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIText)) };
	}

	public void Refresh(ICardDetailActiveSkillData data)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), data.Desc, data.Params.ToArray());
	}
}
