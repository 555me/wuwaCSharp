using System;

internal class PinballBattleRoleSkillReleaseTipsControllerParam : IPinballBattleRoleSkillReleaseTipsParam, IPinballBattleTipsBaseParam
{
	public int RoleId { get; set; }

	public Action? CloseCallback { get; set; }

	public bool? AddMask { get; set; }

	public int? CloseTime { get; set; }

	public bool? MoveToBehind { get; set; }
}
