using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.ConsciousnessManifest;

public class ConsciousnessManifestRegistry : Singleton
{
	private readonly Dictionary<string, ConsciousnessRevealEntry> Entries = new Dictionary<string, ConsciousnessRevealEntry>();

	private ConsciousnessRevealEntry[] EntriesSnapshot = Array.Empty<ConsciousnessRevealEntry>();

	private bool EntriesSnapshotDirty;

	private bool IsListeningBarrierState;

	private static ConsciousnessManifestRegistry? _instance;

	public int EntriesVersion { get; private set; }

	public int BarrierStateVersion { get; private set; }

	public static ConsciousnessManifestRegistry Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new ConsciousnessManifestRegistry();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void StartListenBarrierState()
	{
		if (!IsListeningBarrierState)
		{
			IsListeningBarrierState = true;
			BarrierStateVersion++;
			EventSystem.Instance.Add(EEventName.BubbleBarrierStateChanged, (Action)OnBarrierStateChanged);
		}
	}

	public void StopListenBarrierState()
	{
		if (IsListeningBarrierState)
		{
			IsListeningBarrierState = false;
			EventSystem.Instance.Remove(EEventName.BubbleBarrierStateChanged, (Action)OnBarrierStateChanged);
		}
	}

	private void OnBarrierStateChanged()
	{
		BarrierStateVersion++;
	}

	public static string GetEntityTargetKey(int entityId)
	{
		return $"Entity:{entityId}";
	}

	public static string GetActorTargetKey(AActor actor)
	{
		return "Actor:" + UKismetSystemLibrary.GetPathName((UObject)(object)actor);
	}

	public void Register(ConsciousnessRevealEntry entry)
	{
		Entries[entry.TargetKey] = entry;
		EntriesSnapshotDirty = true;
		EntriesVersion++;
	}

	public void Unregister(string targetKey)
	{
		if (Entries.Remove(targetKey))
		{
			EntriesSnapshotDirty = true;
			EntriesVersion++;
		}
		ConsciousnessManifestSessionRegistry.ForgetTarget(targetKey);
	}

	public void UnregisterEntity(int entityId)
	{
		Unregister(GetEntityTargetKey(entityId));
	}

	public ConsciousnessRevealEntry? Get(string targetKey)
	{
		return Entries.GetValueOrDefault(targetKey);
	}

	public ConsciousnessRevealEntry? GetEntity(int entityId)
	{
		return Get(GetEntityTargetKey(entityId));
	}

	public bool IsEntityRevealed(ConsciousnessManifestContext context, int entityId)
	{
		return context.RevealedTargetKeys.Contains(GetEntityTargetKey(entityId));
	}

	public void Visit(Action<ConsciousnessRevealEntry> visitor)
	{
		ConsciousnessRevealEntry[] entries = GetEntries();
		foreach (ConsciousnessRevealEntry obj in entries)
		{
			visitor(obj);
		}
	}

	public ConsciousnessRevealEntry[] GetEntries()
	{
		if (EntriesSnapshotDirty)
		{
			EntriesSnapshot = NoLinq.ToArray<ConsciousnessRevealEntry>((IEnumerable<ConsciousnessRevealEntry>)Entries.Values);
			EntriesSnapshotDirty = false;
		}
		return EntriesSnapshot;
	}

	public void Clear()
	{
		Entries.Clear();
		EntriesSnapshot = Array.Empty<ConsciousnessRevealEntry>();
		EntriesSnapshotDirty = false;
		EntriesVersion++;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		ConsciousnessManifestRegistry? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static ConsciousnessManifestRegistry()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
