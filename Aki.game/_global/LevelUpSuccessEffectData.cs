using System;
using System.Collections.Generic;

public class LevelUpSuccessEffectData : ILevelUpSuccessEffectData
{
	public string? Title { get; set; }

	public string? AudioId { get; set; }

	public List<SingleText>? TextList { get; set; }

	public string? ClickText { get; set; }

	public Action? ClickFunction { get; set; }
}
