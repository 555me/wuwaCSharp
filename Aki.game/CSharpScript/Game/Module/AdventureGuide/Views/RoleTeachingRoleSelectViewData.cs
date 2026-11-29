using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.AdventureGuide.Views;

public class RoleTeachingRoleSelectViewData
{
	public int SelectedRoleId;

	public required IReadOnlyList<RoleTeachingData> RoleDataList;

	public required Action<int> OnConfirm;
}
