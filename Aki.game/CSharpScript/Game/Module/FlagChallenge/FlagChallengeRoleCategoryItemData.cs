using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.FlagChallenge;

public class FlagChallengeRoleCategoryItemData
{
	public EFlagChallengeRoleCategoryType CategoryType;

	public string TitleKey = "";

	public List<RoleDataBase>? RoleList;

	public Func<int, EToggleState, bool>? CanSelectRole;

	public Action<int, EToggleState>? OnSelectRole;
}
