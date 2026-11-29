using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.Entrance;

public class DropDownTitle : TitleItemBase<GymChallengeData>
{
	public DropDownTitle(UUIItem uiItem)
		: base(uiItem)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIText)) };
	}

	public override void ShowTemp(GymChallengeData data, DropDownItemBase<GymChallengeData> selectedItemObj)
	{
		string textStringId = (data.IsLast ? "PhantomBattle_1115" : "PhantomBattle_1114");
		LguiUtil.Instance.SetLocalTextNew(GetText(0), textStringId);
	}
}
