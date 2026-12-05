using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.Plot.Flow;

namespace CSharpScript.Game.Module.Dialogue;

public sealed class DialogueScript
{
	private readonly List<DialogueItem> ItemList = new List<DialogueItem>();

	private readonly Dictionary<ShowTalk, List<DialogueItem>> ItemsByShowTalk = new Dictionary<ShowTalk, List<DialogueItem>>();

	private readonly Dictionary<int, DialogueItem> ItemById = new Dictionary<int, DialogueItem>();

	private readonly Dictionary<int, DialogueItem?> NextItemById = new Dictionary<int, DialogueItem>();

	private readonly List<DialogueChoice> ChoiceHistoryList = new List<DialogueChoice>();

	private readonly List<DialogueItem> DialogueHistoryList = new List<DialogueItem>();

	private readonly List<ActionInfo> PlaybackActionList = new List<ActionInfo>();

	private readonly SetPlotMode? PlotMode;

	private DialogueItem? CurrentItem;

	public static DialogueScript Load(string flowListName, int flowId, int stateId)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Invalid comparison between Unknown and I4
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Invalid comparison between Unknown and I4
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Invalid comparison between Unknown and I4
		SetPlotMode val = null;
		List<ActionInfo> list = new List<ActionInfo>();
		List<ActionInfo> flowStateActions = FlowConfig.Instance.GetFlowStateActions(flowListName, flowId, stateId);
		if (flowStateActions != null)
		{
			foreach (ActionInfo item in flowStateActions)
			{
				if (val == null && (int)item.Name == 79)
				{
					ActionParams val2 = item.Params;
					val = (SetPlotMode)(object)((val2 is SetPlotMode) ? val2 : null);
				}
				if ((int)item.Name == 85 && item.Params is ShowTalk)
				{
					list.Add(item);
				}
				if ((int)item.Name == 56 && item.Params is PlayMovie)
				{
					list.Add(item);
				}
			}
		}
		return new DialogueScript(val, list);
	}

	private DialogueScript(SetPlotMode? plotMode, IReadOnlyList<ActionInfo> playbackActions)
	{
		PlotMode = plotMode;
		PlaybackActionList.AddRange(playbackActions);
		foreach (ActionInfo playbackAction in playbackActions)
		{
			ActionParams val = playbackAction.Params;
			ShowTalk val2 = (ShowTalk)(object)((val is ShowTalk) ? val : null);
			if (val2 == null || val2.TalkItems == null)
			{
				continue;
			}
			List<DialogueItem> list = new List<DialogueItem>();
			foreach (ITalkItem talkItem in val2.TalkItems)
			{
				if (talkItem != null)
				{
					DialogueItem item = new DialogueItem(ItemList.Count, talkItem);
					ItemList.Add(item);
					list.Add(item);
				}
			}
			ItemsByShowTalk[val2] = list;
		}
	}

	public int GetCount()
	{
		return ItemList.Count;
	}

	public IReadOnlyList<DialogueItem> GetItems()
	{
		return ItemList;
	}

	public IReadOnlyList<DialogueChoice> GetChoiceHistory()
	{
		return ChoiceHistoryList;
	}

	public IReadOnlyList<DialogueItem> GetDialogueHistory()
	{
		return DialogueHistoryList;
	}

	public IReadOnlyList<ActionInfo> GetPlaybackActions()
	{
		return PlaybackActionList;
	}

	public SetPlotMode? GetPlotMode()
	{
		return PlotMode;
	}

	public DialogueItem? GetCurrentItem()
	{
		return CurrentItem;
	}

	public DialogueJump? GetCurrentJump()
	{
		return CurrentItem?.Jump;
	}

	public IReadOnlyList<DialogueItem> GetItems(ShowTalk showTalk)
	{
		if (!ItemsByShowTalk.TryGetValue(showTalk, out List<DialogueItem> value))
		{
			return Array.Empty<DialogueItem>();
		}
		return value;
	}

	public DialogueItem? Select(ShowTalk showTalk)
	{
		ItemById.Clear();
		NextItemById.Clear();
		CurrentItem = null;
		if (!ItemsByShowTalk.TryGetValue(showTalk, out List<DialogueItem> value) || value.Count == 0)
		{
			return null;
		}
		for (int i = 0; i < value.Count; i++)
		{
			DialogueItem dialogueItem = value[i];
			ItemById.TryAdd(dialogueItem.Id, dialogueItem);
			NextItemById[dialogueItem.Id] = ((i + 1 < value.Count) ? value[i + 1] : null);
		}
		CurrentItem = value[0];
		return CurrentItem;
	}

	public bool TryGetItem(int id, out DialogueItem item)
	{
		return ItemById.TryGetValue(id, out item);
	}

	public DialogueItem? GetNextItem(int id)
	{
		if (!NextItemById.TryGetValue(id, out DialogueItem value))
		{
			return null;
		}
		return value;
	}

	public bool Select(int itemId)
	{
		if (!ItemById.TryGetValue(itemId, out DialogueItem value))
		{
			return false;
		}
		CurrentItem = value;
		return true;
	}

	public DialogueOption? SelectOption(int itemId, int optionIndex)
	{
		if (!ItemById.TryGetValue(itemId, out DialogueItem value))
		{
			return null;
		}
		foreach (DialogueOption option in value.Options)
		{
			if (option.Index == optionIndex)
			{
				ChoiceHistoryList.Add(new DialogueChoice(value, option));
				return option;
			}
		}
		return null;
	}

	public DialogueOption? SelectOption(int optionIndex)
	{
		if (CurrentItem != null)
		{
			return SelectOption(CurrentItem.Id, optionIndex);
		}
		return null;
	}

	public DialogueItem? Jump(DialogueJump? jump)
	{
		if (!jump.HasValue)
		{
			return MoveNext();
		}
		if (jump.Value.EndsDialogue)
		{
			CurrentItem = null;
			return null;
		}
		if (!Select(jump.Value.TargetId))
		{
			return null;
		}
		return CurrentItem;
	}

	public DialogueItem? MoveNext()
	{
		if (CurrentItem == null)
		{
			return null;
		}
		CurrentItem = (NextItemById.TryGetValue(CurrentItem.Id, out DialogueItem value) ? value : null);
		return CurrentItem;
	}

	public void RecordDialogue(int itemId)
	{
		if (ItemById.TryGetValue(itemId, out DialogueItem value))
		{
			DialogueHistoryList.Add(value);
		}
	}
}
