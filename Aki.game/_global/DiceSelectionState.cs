using System.Collections.Generic;

internal sealed class DiceSelectionState
{
	private readonly HashSet<int> _selectedIncIds = new HashSet<int>();

	public int Count => _selectedIncIds.Count;

	public bool Toggle(int diceEntityIncId)
	{
		if (_selectedIncIds.Contains(diceEntityIncId))
		{
			_selectedIncIds.Remove(diceEntityIncId);
			return false;
		}
		_selectedIncIds.Add(diceEntityIncId);
		return true;
	}

	public void Remove(int diceEntityIncId)
	{
		_selectedIncIds.Remove(diceEntityIncId);
	}

	public void Clear()
	{
		_selectedIncIds.Clear();
	}

	public void ReplaceWith(IEnumerable<int>? diceEntityIncIds)
	{
		_selectedIncIds.Clear();
		if (diceEntityIncIds == null)
		{
			return;
		}
		foreach (int diceEntityIncId in diceEntityIncIds)
		{
			_selectedIncIds.Add(diceEntityIncId);
		}
	}

	public IReadOnlyList<int> Snapshot()
	{
		List<int> list = new List<int>(_selectedIncIds);
		list.Sort();
		return list;
	}
}
