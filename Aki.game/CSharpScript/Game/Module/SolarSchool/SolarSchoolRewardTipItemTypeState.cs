using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

internal sealed class SolarSchoolRewardTipItemTypeState
{
	public readonly SolarSchoolRewardTipColumnState ColumnState;

	public readonly UUIItem Template;

	public readonly Func<SolarSchoolRewardTipItemBase> CreateItem;

	public readonly List<SolarSchoolRewardTipItemBase> ItemPool = new List<SolarSchoolRewardTipItemBase>();

	public SolarSchoolRewardTipItemTypeState(SolarSchoolRewardTipColumnState columnState, UUIItem template, Func<SolarSchoolRewardTipItemBase> createItem)
	{
		ColumnState = columnState;
		Template = template;
		CreateItem = createItem;
	}
}
