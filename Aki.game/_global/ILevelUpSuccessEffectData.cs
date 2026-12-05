using System;
using System.Collections.Generic;

public interface ILevelUpSuccessEffectData
{
	string? Title { get; set; }

	string? AudioId { get; set; }

	List<SingleText>? TextList { get; set; }

	string? ClickText { get; set; }

	Action? ClickFunction { get; set; }
}
