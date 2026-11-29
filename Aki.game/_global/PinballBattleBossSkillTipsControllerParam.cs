using System;

internal class PinballBattleBossSkillTipsControllerParam : IPinballBattleBossSkillTipsParam, IPinballBattleTipsBaseParam
{
	public string TextId { get; set; } = "";

	public Action? CloseCallback { get; set; }

	public bool? AddMask { get; set; }

	public int? CloseTime { get; set; }

	public bool? MoveToBehind { get; set; }
}
