using System;
using System.Collections.Generic;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.ConsciousnessManifest;

public class ConsciousnessManifestRegistry : Singleton
{
	private readonly Dictionary<string, ConsciousnessRevealEntry> _entries = new Dictionary<string, ConsciousnessRevealEntry>();

	private static ConsciousnessManifestRegistry? _instance;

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
		_entries[entry.TargetKey] = entry;
	}

	public void Unregister(string targetKey)
	{
		_entries.Remove(targetKey);
		ConsciousnessManifestSessionRegistry.ForgetTarget(targetKey);
	}

	public void UnregisterEntity(int entityId)
	{
		Unregister(GetEntityTargetKey(entityId));
	}

	public ConsciousnessRevealEntry? Get(string targetKey)
	{
		return _entries.GetValueOrDefault(targetKey);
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
		ConsciousnessRevealEntry[] array = NoLinq.ToArray<ConsciousnessRevealEntry>((IEnumerable<ConsciousnessRevealEntry>)_entries.Values);
		foreach (ConsciousnessRevealEntry obj in array)
		{
			visitor(obj);
		}
	}

	public void Clear()
	{
		_entries.Clear();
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
