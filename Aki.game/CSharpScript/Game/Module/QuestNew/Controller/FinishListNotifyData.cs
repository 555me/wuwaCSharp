using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.QuestNew.Controller;

public class FinishListNotifyData
{
	public List<int> QuestIds { get; set; } = new List<int>();

	public EEventName EmitEventName { get; set; }

	public Action? TryChangeTrackedQuest { get; set; }
}
