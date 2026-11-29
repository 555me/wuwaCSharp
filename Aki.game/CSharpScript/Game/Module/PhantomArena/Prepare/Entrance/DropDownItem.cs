using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.Entrance;

public class DropDownItem : DropDownItemBase<GymChallengeData>
{
	private class EDropDownItemComponent
	{
		public const int Toggle = 0;

		public const int Content = 1;
	}

	private GymChallengeData? Data;

	public DropDownItem(UUIItem uiItem)
		: base(uiItem)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText))
		};
	}

	protected override UUIExtendToggle? GetDropDownToggle()
	{
		return GetExtendToggle(0);
	}

	protected override void OnShowDropDownItemBase(GymChallengeData data)
	{
		Data = data;
		string textStringId = (Data.IsLast ? "PhantomBattle_1115" : "PhantomBattle_1114");
		LguiUtil.Instance.SetLocalTextNew(GetText(1), textStringId);
		if (data.State == EChallengeState.Lock)
		{
			GetDropDownToggle().OnUndeterminedClicked.Add((Action)OnClickedLock);
			GetDropDownToggle().SetToggleStateForce((EToggleState)2, false, false, false);
		}
	}

	private void OnClickedLock()
	{
		GymChallengeData? data = Data;
		if (data != null && data.State == EChallengeState.Lock)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("PhantomBattle_1112");
		}
	}
}
