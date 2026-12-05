using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Activity.ActivityContent.Pinball;

public interface IPinballRoleSelectViewOpenData
{
	PinballActivityData ActivityData { get; set; }

	int SelectedRoleId { get; set; }

	List<PinballRoleDataBase> RoleDataList { get; set; }

	int[]? FormationRoleIds { get; set; }

	Action<int> OnSelectConfirm { get; set; }
}
