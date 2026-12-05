using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.Module.Dialogue;

public sealed class DialogueItem
{
	public int Index { get; }

	public ITalkItem Config { get; }

	public int Id => Config.Id;

	public DialogueJump? Jump { get; }

	public IReadOnlyList<DialogueOption> Options { get; }

	public DialogueItem(int index, ITalkItem config)
	{
		Index = index;
		Config = config;
		Jump = DialogueJump.From(config.Actions);
		Options = CreateOptions(config.Options);
	}

	private static IReadOnlyList<DialogueOption> CreateOptions(IReadOnlyList<ITalkOption>? configs)
	{
		if (configs == null || configs.Count == 0)
		{
			return Array.Empty<DialogueOption>();
		}
		List<DialogueOption> list = new List<DialogueOption>(configs.Count);
		for (int i = 0; i < configs.Count; i++)
		{
			ITalkOption val = configs[i];
			if (val != null)
			{
				list.Add(new DialogueOption(i, val));
			}
		}
		return list;
	}
}
