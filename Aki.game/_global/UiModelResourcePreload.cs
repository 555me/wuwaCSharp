using System;
using System.Collections.Generic;
using UnrealEngine;

public sealed class UiModelResourcePreload
{
	private sealed class Entry
	{
		public string Path = string.Empty;

		public int Handle = -1;

		public bool Completed;

		public UObject? Asset;
	}

	private readonly Dictionary<string, Entry> Entries = new Dictionary<string, Entry>();

	private readonly Queue<Entry> Queue = new Queue<Entry>();

	private readonly int Priority;

	private readonly string MemoryTag;

	private int Generation;

	private int Pending;

	public bool IsComplete
	{
		get
		{
			if (Pending == 0)
			{
				return Queue.Count == 0;
			}
			return false;
		}
	}

	public UiModelResourcePreload(int priority, string memoryTag = "Ui.UiSceneModel")
	{
		Priority = priority;
		MemoryTag = memoryTag;
	}

	public bool TryGetLoadedAsset(string path, out UObject? asset)
	{
		asset = null;
		if (!Entries.TryGetValue(path, out Entry value) || !value.Completed)
		{
			return false;
		}
		asset = value.Asset;
		return true;
	}

	public void Add(IEnumerable<string> paths)
	{
		foreach (string path in paths)
		{
			if (!string.IsNullOrEmpty(path) && !(path == "None") && !Entries.ContainsKey(path))
			{
				Entry entry = new Entry
				{
					Path = path
				};
				Entries.Add(path, entry);
				Queue.Enqueue(entry);
			}
		}
	}

	public void LoadNext()
	{
		if (Pending == 0 && Queue.Count != 0)
		{
			Load(Queue.Dequeue());
		}
	}

	public void LoadAll()
	{
		int generation = Generation;
		while (generation == Generation && Queue.Count > 0)
		{
			Load(Queue.Dequeue());
		}
	}

	private void Load(Entry entry)
	{
		int generation = Generation;
		Pending++;
		int num = ResourceSystem.Instance.LoadAsync<UObject>(entry.Path, (Action<UObject, string>)((UObject? asset, string _) =>
		{
			if (generation == Generation && !entry.Completed)
			{
				entry.Completed = true;
				entry.Handle = -1;
				entry.Asset = asset;
				Pending--;
			}
		}), Priority, MemoryTag);
		if (generation != Generation)
		{
			if (!entry.Completed && num != -1)
			{
				ResourceSystem.Instance.CancelAsyncLoad(num);
			}
		}
		else if (!entry.Completed)
		{
			entry.Handle = num;
		}
	}

	public void Clear()
	{
		Generation++;
		List<int> list = new List<int>();
		foreach (Entry value in Entries.Values)
		{
			if (!value.Completed && value.Handle != -1)
			{
				list.Add(value.Handle);
			}
		}
		Entries.Clear();
		Queue.Clear();
		Pending = 0;
		foreach (int item in list)
		{
			ResourceSystem.Instance.CancelAsyncLoad(item);
		}
	}
}
