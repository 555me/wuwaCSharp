using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.Roguelike;

public class EventResult
{
	public List<RogueGainEntry>? RogueGainEntryArray;

	public Action<bool?>? Callback;

	public EventResult(List<RogueGainEntry>? rogueGainEntryArray, Action<bool?>? callback = null)
	{
		RogueGainEntryArray = rogueGainEntryArray;
		Callback = callback;
	}
}
