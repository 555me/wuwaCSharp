using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.Module.Plot;

internal class OptionReadGraph
{
	private readonly ShowTalk? ShowTalk;

	private readonly List<OptionReadGroup> Groups = new List<OptionReadGroup>();

	private readonly List<OptionReadNode> Options = new List<OptionReadNode>();

	private readonly Dictionary<int, int> GroupIndexByTalkItemId = new Dictionary<int, int>();

	private readonly Dictionary<int, Dictionary<int, int>> OptionNodeIndexByTalkItemId = new Dictionary<int, Dictionary<int, int>>();

	private readonly Dictionary<int, int> TalkItemIndexById = new Dictionary<int, int>();

	private readonly HashSet<int> BuiltGroupIndices = new HashSet<int>();

	public OptionReadGraph(ShowTalk? config)
	{
		ShowTalk = config;
	}

	public void Init()
	{
		InitNodes();
		BuildGraph();
	}

	public bool IsOptionEntryFullyRead(int talkId, int optionIndex, Dictionary<int, HashSet<int>> grayOptionMap, Func<ITalkOption, int, ITalkItem, bool> checkOptionCondition)
	{
		int? optionNodeIndex = GetOptionNodeIndex(talkId, optionIndex);
		if (!optionNodeIndex.HasValue)
		{
			return false;
		}
		return IsOptionNodeFullyRead(optionNodeIndex.Value, grayOptionMap, checkOptionCondition, new HashSet<int>());
	}

	private void InitNodes()
	{
		ShowTalk showTalk = ShowTalk;
		if (((showTalk != null) ? showTalk.TalkItems : null) == null)
		{
			return;
		}
		for (int i = 0; i < showTalk.TalkItems.Count; i++)
		{
			ITalkItem val = showTalk.TalkItems[i];
			TalkItemIndexById[val.Id] = i;
			if (val.Options != null && val.Options.Count != 0)
			{
				int count = Groups.Count;
				OptionReadGroup optionReadGroup = new OptionReadGroup(val, i);
				Groups.Add(optionReadGroup);
				GroupIndexByTalkItemId[val.Id] = count;
				Dictionary<int, int> dictionary = new Dictionary<int, int>();
				OptionNodeIndexByTalkItemId[val.Id] = dictionary;
				for (int j = 0; j < val.Options.Count; j++)
				{
					OptionReadNode item = new OptionReadNode(val.Id, j);
					int count2 = Options.Count;
					Options.Add(item);
					optionReadGroup.OptionNodeIndices.Add(count2);
					dictionary[j] = count2;
				}
			}
		}
	}

	private void BuildGraph()
	{
		ShowTalk? showTalk = ShowTalk;
		if (((showTalk != null) ? showTalk.TalkItems : null) == null || ShowTalk.TalkItems.Count == 0)
		{
			return;
		}
		foreach (int nextOptionGroupIndex in GetNextOptionGroupIndices(new List<int> { 0 }, new HashSet<int>()))
		{
			BuildGroup(nextOptionGroupIndex, new HashSet<int>());
		}
		for (int i = 0; i < Groups.Count; i++)
		{
			BuildGroup(i, new HashSet<int>());
		}
	}

	private void BuildGroup(int groupIndex, HashSet<int> groupStack)
	{
		if (groupStack.Contains(groupIndex) || BuiltGroupIndices.Contains(groupIndex) || groupIndex < 0 || groupIndex >= Groups.Count)
		{
			return;
		}
		OptionReadGroup optionReadGroup = Groups[groupIndex];
		groupStack.Add(groupIndex);
		foreach (int optionNodeIndex in optionReadGroup.OptionNodeIndices)
		{
			BuildOptionNode(optionNodeIndex, optionReadGroup, groupStack);
		}
		groupStack.Remove(groupIndex);
		BuiltGroupIndices.Add(groupIndex);
	}

	private void BuildOptionNode(int optionNodeIndex, OptionReadGroup group, HashSet<int> groupStack)
	{
		if (optionNodeIndex < 0 || optionNodeIndex >= Options.Count)
		{
			return;
		}
		OptionReadNode optionReadNode = Options[optionNodeIndex];
		List<ITalkOption> options = group.TalkItem.Options;
		ITalkOption val = null;
		if (options != null && optionReadNode.OptionIndex >= 0 && optionReadNode.OptionIndex < options.Count)
		{
			val = options[optionReadNode.OptionIndex];
		}
		if (val == null)
		{
			return;
		}
		List<int> nextTalkIndicesAfterSubActions = GetNextTalkIndicesAfterSubActions(group.TalkItemIndex, val.Actions);
		foreach (int nextOptionGroupIndex in GetNextOptionGroupIndices(nextTalkIndicesAfterSubActions, groupStack))
		{
			if (!optionReadNode.DependencyGroupIndices.Contains(nextOptionGroupIndex))
			{
				optionReadNode.DependencyGroupIndices.Add(nextOptionGroupIndex);
			}
			BuildGroup(nextOptionGroupIndex, groupStack);
		}
	}

	private List<int> GetNextOptionGroupIndices(List<int> startTalkItemIndices, HashSet<int> groupStack)
	{
		List<int> list = new List<int>();
		HashSet<int> hashSet = new HashSet<int>();
		Queue<int> queue = new Queue<int>(startTalkItemIndices);
		while (queue.Count > 0)
		{
			int num = queue.Dequeue();
			if (ShowTalk == null || num < 0 || num >= ShowTalk.TalkItems.Count || hashSet.Contains(num))
			{
				continue;
			}
			hashSet.Add(num);
			ITalkItem val = ShowTalk.TalkItems[num];
			if (GroupIndexByTalkItemId.TryGetValue(val.Id, out var value))
			{
				if (!groupStack.Contains(value) && !list.Contains(value))
				{
					list.Add(value);
				}
				continue;
			}
			List<int> talkIndicesByBreakAction = GetTalkIndicesByBreakAction(val.Actions);
			if (talkIndicesByBreakAction != null)
			{
				foreach (int item in talkIndicesByBreakAction)
				{
					queue.Enqueue(item);
				}
				continue;
			}
			foreach (int nextSequentialTalkIndex in GetNextSequentialTalkIndices(num))
			{
				queue.Enqueue(nextSequentialTalkIndex);
			}
		}
		return list;
	}

	private List<int> GetNextTalkIndicesAfterSubActions(int talkItemIndex, List<ActionInfo>? actions)
	{
		return GetTalkIndicesByBreakAction(actions) ?? GetNextSequentialTalkIndices(talkItemIndex);
	}

	private List<int>? GetTalkIndicesByBreakAction(List<ActionInfo>? actions)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Invalid comparison between Unknown and I4
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Invalid comparison between Unknown and I4
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Invalid comparison between Unknown and I4
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (actions == null)
		{
			return null;
		}
		foreach (ActionInfo action in actions)
		{
			if (action.Disabled != true && action.EdLocalDisabled != true)
			{
				EAction name = action.Name;
				if ((int)name == 20 || name - 32 <= 1)
				{
					return new List<int>();
				}
				if ((int)name == 39)
				{
					int talkId = ((JumpTalk)action.Params).TalkId;
					int value;
					return TalkItemIndexById.TryGetValue(talkId, out value) ? new List<int> { value } : new List<int>();
				}
			}
		}
		return null;
	}

	private List<int> GetNextSequentialTalkIndices(int talkItemIndex)
	{
		if (ShowTalk == null)
		{
			return new List<int>();
		}
		int num = talkItemIndex + 1;
		if (num >= ShowTalk.TalkItems.Count)
		{
			return new List<int>();
		}
		return new List<int> { num };
	}

	private bool IsOptionNodeFullyRead(int optionNodeIndex, Dictionary<int, HashSet<int>> grayOptionMap, Func<ITalkOption, int, ITalkItem, bool> checkOptionCondition, HashSet<int> checkingOptionNodeIndices)
	{
		if (checkingOptionNodeIndices.Contains(optionNodeIndex))
		{
			return true;
		}
		if (optionNodeIndex < 0 || optionNodeIndex >= Options.Count)
		{
			return false;
		}
		OptionReadNode optionReadNode = Options[optionNodeIndex];
		checkingOptionNodeIndices.Add(optionNodeIndex);
		foreach (int dependencyGroupIndex in optionReadNode.DependencyGroupIndices)
		{
			if (!IsOptionGroupFullyRead(dependencyGroupIndex, grayOptionMap, checkOptionCondition, checkingOptionNodeIndices))
			{
				checkingOptionNodeIndices.Remove(optionNodeIndex);
				return false;
			}
		}
		checkingOptionNodeIndices.Remove(optionNodeIndex);
		return true;
	}

	private bool IsOptionGroupFullyRead(int groupIndex, Dictionary<int, HashSet<int>> grayOptionMap, Func<ITalkOption, int, ITalkItem, bool> checkOptionCondition, HashSet<int> checkingOptionNodeIndices)
	{
		if (groupIndex < 0 || groupIndex >= Groups.Count)
		{
			return true;
		}
		OptionReadGroup optionReadGroup = Groups[groupIndex];
		foreach (int optionNodeIndex in optionReadGroup.OptionNodeIndices)
		{
			if (optionNodeIndex < 0 || optionNodeIndex >= Options.Count)
			{
				continue;
			}
			OptionReadNode optionReadNode = Options[optionNodeIndex];
			List<ITalkOption> options = optionReadGroup.TalkItem.Options;
			ITalkOption option = null;
			if (options != null && optionReadNode.OptionIndex >= 0 && optionReadNode.OptionIndex < options.Count)
			{
				option = options[optionReadNode.OptionIndex];
			}
			if (IsOptionVisibleForReadCheck(option, optionReadNode.OptionIndex, optionReadGroup.TalkItem, checkOptionCondition))
			{
				if (!grayOptionMap.TryGetValue(optionReadNode.TalkItemId, out HashSet<int> value) || !value.Contains(optionReadNode.OptionIndex))
				{
					return false;
				}
				if (!IsOptionNodeFullyRead(optionNodeIndex, grayOptionMap, checkOptionCondition, checkingOptionNodeIndices))
				{
					return false;
				}
			}
		}
		return true;
	}

	private bool IsOptionVisibleForReadCheck(ITalkOption? option, int index, ITalkItem talkItem, Func<ITalkOption, int, ITalkItem, bool> checkOptionCondition)
	{
		if (option == null || option.HiddenOption == true)
		{
			return false;
		}
		if (!checkOptionCondition(option, index, talkItem))
		{
			return option.OptionLockTip != null;
		}
		return true;
	}

	private int? GetOptionNodeIndex(int talkId, int optionIndex)
	{
		if (!OptionNodeIndexByTalkItemId.TryGetValue(talkId, out Dictionary<int, int> value))
		{
			return null;
		}
		if (!value.TryGetValue(optionIndex, out var value2))
		{
			return null;
		}
		return value2;
	}
}
