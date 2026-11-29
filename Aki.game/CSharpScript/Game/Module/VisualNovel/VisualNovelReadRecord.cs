using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.VisualNovel;

public sealed class VisualNovelReadRecord
{
	private readonly HashSet<int> KeyIds = new HashSet<int>();

	private readonly HashSet<int> PendingKeyIds = new HashSet<int>();

	public bool Record(int plotId)
	{
		return !KeyIds.Contains(plotId) && PendingKeyIds.Add(plotId);
	}

	public bool Contains(int plotId)
	{
		if (!KeyIds.Contains(plotId))
		{
			return PendingKeyIds.Contains(plotId);
		}
		return true;
	}

	public bool IsRead(int plotId)
	{
		return KeyIds.Contains(plotId);
	}

	public void Commit(Action<int>? syncReadRecord)
	{
		foreach (int pendingKeyId in PendingKeyIds)
		{
			syncReadRecord?.Invoke(pendingKeyId);
		}
		KeyIds.UnionWith(PendingKeyIds);
		PendingKeyIds.Clear();
	}

	public void DiscardPending()
	{
		PendingKeyIds.Clear();
	}

	public void Load(IEnumerable<int> plotIds)
	{
		KeyIds.Clear();
		PendingKeyIds.Clear();
		KeyIds.UnionWith(plotIds);
	}

	public void Clear()
	{
		KeyIds.Clear();
		PendingKeyIds.Clear();
	}
}
