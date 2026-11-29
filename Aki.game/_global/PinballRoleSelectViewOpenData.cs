using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Activity.ActivityContent.Pinball;

public class PinballRoleSelectViewOpenData : IPinballRoleSelectViewOpenData
{
	public PinballActivityData ActivityData { get; set; }

	public int SelectedRoleId { get; set; }

	public List<PinballRoleDataBase> RoleDataList { get; set; }

	public int[]? FormationRoleIds { get; set; }

	public Action<int> OnSelectConfirm { get; set; }
}
